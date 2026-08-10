using System.Text.Json;
using CrewTraining.Domain.Entities;
using CrewTraining.Domain.Enums;
using CrewTraining.Infrastructure.AI;
using CrewTraining.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingController : ControllerBase
{
    private readonly DeepSeekClient _deepSeekClient;
    private readonly RAGService _ragService;
    private readonly AppDbContext _dbContext;
    private const int MaxSteps = 5; // максимум шагов диалога

    public TrainingController(
        DeepSeekClient deepSeekClient,
        RAGService ragService,
        AppDbContext dbContext)
    {
        _deepSeekClient = deepSeekClient;
        _ragService = ragService;
        _dbContext = dbContext;
    }

    private async Task<string> GetRulesContext(string topic)
    {
        var rules = await _ragService.FindRelevantRulesAsync(topic, topK: 3);
        if (rules.Count == 0) return string.Empty;

        return "\n\nПРАВИЛА АВИАКОМПАНИИ:\n" + _ragService.BuildRulesContext(rules);
    }

    private static string CleanJson(string response)
    {
        return response
            .Replace("```json", "")
            .Replace("```", "")
            .Trim();
    }

    [HttpPost("generate-scenario")]
    public async Task<IActionResult> GenerateScenario([FromBody] GenerateScenarioRequest request)
    {
        var topicPrompt = request.Topic ?? "общение с пассажирами";
        if (request.TopicId.HasValue)
        {
            var topic = await _dbContext.TrainingTopics.FindAsync(request.TopicId.Value);
            if (topic?.Prompt != null)
                topicPrompt = topic.Prompt;
        }

        var relevantChunks = await _ragService.FindRelevantChunksAsync(topicPrompt, topK: 10);
        var speechContext = _ragService.BuildContextFromChunks(relevantChunks);
        var rulesContext = await GetRulesContext(topicPrompt);

        var systemPrompt = @"Ты - генератор тренировочных сценариев для отработки коммуникативных навыков бортпроводников.

" + rulesContext + @"

" + speechContext + @"

Правила генерации:
1. Создай уникальную ситуацию с пассажиром
2. Используй стиль общения из речевых модулей компании
3. Ситуация должна быть реалистичной
4. Укажи настроение пассажира и контекст
5. УЧТИ ПРАВИЛА АВИАКОМПАНИИ (если они указаны выше) при создании ситуации

Формат ответа (JSON):
{
    ""title"": ""Краткое название ситуации"",
    ""passenger_name"": ""Имя пассажира"",
    ""passenger_type"": ""Тип (nervous/angry/confused/VIP)"",
    ""passenger_mood"": ""Настроение"",
    ""situation_description"": ""Описание ситуации"",
    ""passenger_first_phrase"": ""Первая фраза пассажира"",
    ""context"": {
        ""flight_phase"": ""Фаза полета"",
        ""location"": ""Место действия"",
        ""complication"": ""Осложняющий фактор""
    }
}";

        var userMessage = string.Format("Создай сценарий. Контекст: {0}. Сложность: {1}/5.",
            topicPrompt,
            request.Difficulty ?? 3);

        try
        {
            var response = await _deepSeekClient.ChatAsync(
                systemPrompt, userMessage, temperature: 1.2, maxTokens: 1000);

            var cleanedResponse = CleanJson(response);
            var scenario = JsonSerializer.Deserialize<JsonElement>(cleanedResponse);

            var session = new TrainingSession
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                GeneratedSituation = cleanedResponse,
                Status = SessionStatus.Active,
                CurrentStep = 1,
                TotalSteps = MaxSteps,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            session.TopicId = request.TopicId;

            _dbContext.TrainingSessions.Add(session);

            var firstMessage = new SessionMessage
            {
                Id = Guid.NewGuid(),
                SessionId = session.Id,
                Role = MessageRole.AiPassenger,
                Content = scenario.GetProperty("passenger_first_phrase").GetString()!,
                StepNumber = 1,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.SessionMessages.Add(firstMessage);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                sessionId = session.Id,
                scenario,
                passengerFirstPhrase = firstMessage.Content
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.GetType().Name,
                message = ex.Message,
                innerError = ex.InnerException?.Message
            });
        }
    }

    [HttpPost("submit-response")]
    public async Task<IActionResult> SubmitResponse([FromBody] SubmitResponseRequest request)
    {
        var connection = _dbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        Guid sessionId;
        string generatedSituation;
        int currentStep;

        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT id, generated_situation, current_step FROM training_sessions WHERE id = @id";
            cmd.Parameters.Add(new NpgsqlParameter("@id", request.SessionId));

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                sessionId = reader.GetGuid(0);
                generatedSituation = reader.GetString(1);
                currentStep = reader.GetInt32(2);
            }
            else
            {
                await connection.CloseAsync();
                return NotFound("Сессия не найдена");
            }
        }

        await connection.CloseAsync();

        var messages = await _dbContext.SessionMessages
            .Where(m => m.SessionId == request.SessionId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        var relevantChunks = await _ragService.FindRelevantChunksAsync(
            request.UserResponse, topK: 10);
        var speechContext = _ragService.BuildContextFromChunks(relevantChunks);
        var rulesContext = await GetRulesContext(generatedSituation);

        // Проверяем, последний ли это шаг
        var isLastStep = currentStep >= MaxSteps;

        var systemPrompt = @"Ты - эксперт по оценке коммуникативных навыков бортпроводников.

" + rulesContext + @"

" + speechContext + @"

Оцени ответ сотрудника по критериям:
1. Эмпатия (1-10)
2. Решение проблемы (1-10)  
3. Соответствие стандартам компании (1-10)
4. Соответствие ПРАВИЛАМ АВИАКОМПАНИИ (1-10)
5. Ясность коммуникации (1-10)

Также укажи:
- Нарушил ли сотрудник какие-либо правила авиакомпании
- Сильные стороны ответа
- Что можно улучшить

" + (isLastStep ? "Это был последний шаг диалога. Дай итоговую оценку и рекомендации. В next_passenger_phrase напиши финальную фразу пассажира." : "") + @"

Формат ответа строго JSON:
{
    ""total_score"": 85,
    ""criteria"": {
        ""empathy"": 8,
        ""problem_solving"": 9,
        ""compliance"": 9,
        ""rules_compliance"": 10,
        ""clarity"": 8
    },
    ""rules_violated"": [],
    ""strengths"": [""проявлена эмпатия""],
    ""improvements"": [""можно было быстрее отреагировать""],
    ""next_passenger_phrase"": ""Фраза пассажира"",
    ""final_recommendations"": ""Рекомендации по улучшению""
}

ВАЖНО: next_passenger_phrase — это ТОЛЬКО реплика ПАССАЖИРА. Пиши от первого лица (""Я..."", ""Мне..."", ""А как же...""). НЕ ПИШИ ответ бортпроводника в этом поле.
Если пассажир доволен (оценка 75+), напиши в next_passenger_phrase фразу вроде ""Спасибо, вы мне очень помогли!"" и в поле is_satisfied поставь true.";

        var userMessage = "Ситуация: " + generatedSituation + "\n" +
            "Диалог: " + JsonSerializer.Serialize(messages.Select(m => new { role = m.Role.ToString(), content = m.Content })) + "\n" +
            "Ответ сотрудника: " + request.UserResponse + "\n" +
            "(шаг " + currentStep + " из " + MaxSteps + ")\n\n" +
            "Оцени ответ и напиши следующую реплику ПАССАЖИРА (не бортпроводника!).";

        try
        {
            var response = await _deepSeekClient.ChatAsync(
                systemPrompt, userMessage, temperature: 0.7, maxTokens: 800);

            var cleanedResponse = CleanJson(response);
            var evaluation = JsonSerializer.Deserialize<JsonElement>(cleanedResponse);

            var userMessageEntity = new SessionMessage
            {
                Id = Guid.NewGuid(),
                SessionId = sessionId,
                Role = MessageRole.UserCrew,
                Content = request.UserResponse,
                StepNumber = currentStep,
                AiAnalysis = cleanedResponse,
                ResponseTimeMs = request.ResponseTimeMs,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.SessionMessages.Add(userMessageEntity);

            var nextPhrase = evaluation.TryGetProperty("next_passenger_phrase", out var phraseProp)
                ? phraseProp.GetString()
                : null;

            if (!string.IsNullOrEmpty(nextPhrase))
            {
                var passengerMessage = new SessionMessage
                {
                    Id = Guid.NewGuid(),
                    SessionId = sessionId,
                    Role = MessageRole.AiPassenger,
                    Content = nextPhrase,
                    StepNumber = currentStep + 1,
                    CreatedAt = DateTime.UtcNow
                };
                _dbContext.SessionMessages.Add(passengerMessage);
            }

            // Проверяем завершение
            var totalScore = evaluation.GetProperty("total_score").GetInt32();
            var isSatisfied = evaluation.TryGetProperty("is_satisfied", out var satProp) && satProp.GetBoolean();
            var isCompleted = totalScore >= 75 || isSatisfied || currentStep >= MaxSteps;
            var completedMessage = "";

            if (isCompleted)
            {
                var session = await _dbContext.TrainingSessions.FindAsync(sessionId);
                if (session != null)
                {
                    session.Status = SessionStatus.Completed;
                    session.Score = totalScore;
                    session.CurrentStep = currentStep + 1;
                    session.CompletedAt = DateTime.UtcNow;
                    session.UpdatedAt = DateTime.UtcNow;
                }

                completedMessage = currentStep >= MaxSteps
                    ? "Достигнут лимит шагов (" + MaxSteps + "). Тренировка завершена."
                    : "Пассажир удовлетворен. Тренировка успешно завершена!";

                // Получаем рекомендации если есть
                var recommendations = evaluation.TryGetProperty("final_recommendations", out var recProp)
                    ? recProp.GetString()
                    : "";
                completedMessage += string.IsNullOrEmpty(recommendations) ? "" : "\n\nРекомендации: " + recommendations;
            }
            else
            {
                // Обновляем шаг
                var session = await _dbContext.TrainingSessions.FindAsync(sessionId);
                if (session != null)
                {
                    session.CurrentStep = currentStep + 1;
                    session.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                evaluation,
                nextPassengerPhrase = nextPhrase,
                currentStep = currentStep + 1,
                maxSteps = MaxSteps,
                isCompleted,
                completedMessage
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.GetType().Name,
                message = ex.Message,
                innerError = ex.InnerException?.Message
            });
        }
    }

    [HttpPost("{sessionId}/complete")]
    public async Task<IActionResult> CompleteSession(Guid sessionId)
    {
        var session = await _dbContext.TrainingSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            return NotFound("Сессия не найдена");

        var evaluations = await _dbContext.SessionMessages
            .Where(m => m.SessionId == sessionId && m.AiAnalysis != null)
            .ToListAsync();

        var scores = evaluations
            .Select(m => JsonSerializer.Deserialize<JsonElement>(m.AiAnalysis!))
            .Where(e => e.TryGetProperty("total_score", out _))
            .Select(e => e.GetProperty("total_score").GetInt32())
            .ToList();

        session.Score = scores.Any() ? (int)scores.Average() : 0;
        session.Status = SessionStatus.Completed;
        session.CompletedAt = DateTime.UtcNow;
        session.UpdatedAt = DateTime.UtcNow;

        // Обновляем дату последней тренировки у пользователя
        var user = await _dbContext.Users.FindAsync(session.UserId);
        if (user != null)
        {
            user.LastTrainingDate = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            sessionId = session.Id,
            finalScore = session.Score,
            maxScore = session.MaxScore,
            totalSteps = session.CurrentStep,
            isPassed = session.Score >= 70
        });
    }

    [HttpGet("history/{userId}")]
    public async Task<IActionResult> GetHistory(Guid userId)
    {
        var sessions = await _dbContext.TrainingSessions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .Take(50)
            .Select(s => new
            {
                s.Id,
                Status = s.Status.ToString(),
                s.Score,
                s.MaxScore,
                s.CurrentStep,
                s.TotalSteps,
                s.CreatedAt,
                s.CompletedAt,
                TopicTitle = s.Topic != null ? s.Topic.Title : null,
                Messages = _dbContext.SessionMessages
                    .Where(m => m.SessionId == s.Id)
                    .OrderBy(m => m.CreatedAt)
                    .Select(m => new
                    {
                        Role = m.Role.ToString(),
                        m.Content,
                        m.AiAnalysis
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(sessions);
    }

    [HttpGet("active-session/{userId}")]
    public async Task<IActionResult> GetActiveSession(Guid userId)
    {
        var session = await _dbContext.TrainingSessions
            .Where(s => s.UserId == userId && s.Status == SessionStatus.Active)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new
            {
                s.Id,
                s.GeneratedSituation,
                s.CurrentStep,
                s.TotalSteps,
                Messages = _dbContext.SessionMessages
                    .Where(m => m.SessionId == s.Id)
                    .OrderBy(m => m.CreatedAt)
                    .Select(m => new { Role = m.Role.ToString(), m.Content, m.AiAnalysis })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (session == null)
            return Ok(new { hasActive = false });

        return Ok(new
        {
            hasActive = true,
            session.Id,
            session.CurrentStep,
            session.TotalSteps,
            session.Messages
        });
    }
}

public class GenerateScenarioRequest
{
    public Guid UserId { get; set; }
    public string? Topic { get; set; }
    public Guid? TopicId { get; set; }
    public int? Difficulty { get; set; }
}

public class SubmitResponseRequest
{
    public Guid SessionId { get; set; }
    public string UserResponse { get; set; } = string.Empty;
    public int? ResponseTimeMs { get; set; }
}