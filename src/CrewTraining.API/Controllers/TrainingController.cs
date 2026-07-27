using System.Text.Json;
using CrewTraining.Domain.Entities;
using CrewTraining.Domain.Enums;
using CrewTraining.Infrastructure.AI;
using CrewTraining.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingController : ControllerBase
{
    private readonly DeepSeekClient _deepSeekClient;
    private readonly RAGService _ragService;
    private readonly AppDbContext _dbContext;

    public TrainingController(
        DeepSeekClient deepSeekClient,
        RAGService ragService,
        AppDbContext dbContext)
    {
        _deepSeekClient = deepSeekClient;
        _ragService = ragService;
        _dbContext = dbContext;
    }

    /// <summary>
    /// Сгенерировать тренировочный сценарий
    /// </summary>
    [HttpPost("generate-scenario")]
    public async Task<IActionResult> GenerateScenario([FromBody] GenerateScenarioRequest request)
    {
        // Находим релевантные речевые модули
        var relevantChunks = await _ragService.FindRelevantChunksAsync(
            request.Topic ?? "общение с пассажирами",
            topK: 5);

        var speechContext = _ragService.BuildContextFromChunks(relevantChunks);

        // Формируем промпт
        var systemPrompt = @"Ты - генератор тренировочных сценариев для отработки коммуникативных навыков бортпроводников.

" + speechContext + @"

Правила генерации:
1. Создай уникальную ситуацию с пассажиром
2. Используй стиль общения из речевых модулей компании
3. Ситуация должна быть реалистичной
4. Укажи настроение пассажира и контекст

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
        ""complication"": ""Осложняющий фактор (если есть)""
    }
}";

        var userMessage = string.Format("Создай сценарий на тему: {0}. Сложность: {1}/5.",
    request.Topic ?? "общение с пассажирами",
    request.Difficulty ?? 3);

        try
        {
            var response = await _deepSeekClient.ChatAsync(
                systemPrompt,
                userMessage,
                temperature: 1.2,
                maxTokens: 1000);

            // Парсим JSON из ответа
            var scenario = JsonSerializer.Deserialize<JsonElement>(response);

            // Сохраняем сессию в БД
            var session = new TrainingSession
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                GeneratedSituation = response,
                Status = SessionStatus.Active,
                CurrentStep = 1,
                TotalSteps = 5,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _dbContext.TrainingSessions.Add(session);

            // Сохраняем первое сообщение от пассажира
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
                scenario = scenario,
                passengerFirstPhrase = firstMessage.Content
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Ошибка при генерации сценария: {ex.Message}");
        }
    }

    /// <summary>
    /// Отправить ответ и получить оценку от AI
    /// </summary>
    [HttpPost("submit-response")]
    public async Task<IActionResult> SubmitResponse([FromBody] SubmitResponseRequest request)
    {
        var session = await _dbContext.TrainingSessions
            .Include(s => s.Messages)
            .FirstOrDefaultAsync(s => s.Id == request.SessionId);

        if (session == null)
            return NotFound("Сессия не найдена");

        // Ищем релевантные модули для оценки
        var relevantChunks = await _ragService.FindRelevantChunksAsync(
            request.UserResponse,
            topK: 3);
        var speechContext = _ragService.BuildContextFromChunks(relevantChunks);

        // Формируем промпт для оценки
        var systemPrompt = $@"Ты - эксперт по оценке коммуникативных навыков бортпроводников.

{speechContext}

Оцени ответ сотрудника по критериям:
1. Эмпатия (1-10)
2. Решение проблемы (1-10)  
3. Соответствие стандартам компании (1-10)
4. Ясность коммуникации (1-10)

Также укажи:
- Сильные стороны ответа
- Что можно улучшить
- Какие фразы из речевых модулей были использованы

Формат ответа (JSON):
{{
    ""total_score"": 85,
    ""criteria"": {{
        ""empathy"": 8,
        ""problem_solving"": 9,
        ""compliance"": 9,
        ""clarity"": 8
    }},
    ""strengths"": [""проявлена эмпатия"", ""предложено решение""],
    ""improvements"": [""можно было быстрее отреагировать""],
    ""matching_phrases"": [""использована фраза из модуля №...""],
    ""next_passenger_phrase"": ""Ответ пассажира на реплику сотрудника""
}}";

        var userMessage = $@"Ситуация: {session.GeneratedSituation}
История диалога: {JsonSerializer.Serialize(session.Messages.Select(m => new { m.Role, m.Content }))}
Ответ сотрудника: {request.UserResponse}

Оцени ответ и продолжи диалог.";

        try
        {
            var response = await _deepSeekClient.ChatAsync(
                systemPrompt,
                userMessage,
                temperature: 0.7,
                maxTokens: 800);

            var evaluation = JsonSerializer.Deserialize<JsonElement>(response);

            // Сохраняем ответ пользователя
            var userMessageEntity = new SessionMessage
            {
                Id = Guid.NewGuid(),
                SessionId = session.Id,
                Role = MessageRole.UserCrew,
                Content = request.UserResponse,
                StepNumber = session.CurrentStep,
                AiAnalysis = response,
                ResponseTimeMs = request.ResponseTimeMs,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.SessionMessages.Add(userMessageEntity);

            // Сохраняем ответ пассажира
            var nextPhrase = evaluation.GetProperty("next_passenger_phrase").GetString();
            if (!string.IsNullOrEmpty(nextPhrase))
            {
                var passengerMessage = new SessionMessage
                {
                    Id = Guid.NewGuid(),
                    SessionId = session.Id,
                    Role = MessageRole.AiPassenger,
                    Content = nextPhrase,
                    StepNumber = session.CurrentStep + 1,
                    CreatedAt = DateTime.UtcNow
                };
                _dbContext.SessionMessages.Add(passengerMessage);
            }

            // Обновляем сессию
            session.CurrentStep++;
            session.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                evaluation,
                nextPassengerPhrase = nextPhrase,
                currentStep = session.CurrentStep
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Ошибка при оценке ответа: {ex.Message}");
        }
    }

    /// <summary>
    /// Завершить тренировочную сессию
    /// </summary>
    [HttpPost("{sessionId}/complete")]
    public async Task<IActionResult> CompleteSession(Guid sessionId)
    {
        var session = await _dbContext.TrainingSessions
            .Include(s => s.Messages)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            return NotFound("Сессия не найдена");

        // Подсчитываем итоговый балл
        var evaluations = session.Messages
            .Where(m => m.AiAnalysis != null)
            .Select(m => JsonSerializer.Deserialize<JsonElement>(m.AiAnalysis!));

        var scores = evaluations
            .Where(e => e.TryGetProperty("total_score", out _))
            .Select(e => e.GetProperty("total_score").GetInt32())
            .ToList();

        session.Score = scores.Any() ? (int)scores.Average() : 0;
        session.Status = SessionStatus.Completed;
        session.CompletedAt = DateTime.UtcNow;
        session.UpdatedAt = DateTime.UtcNow;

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
}

// Request DTOs
public class GenerateScenarioRequest
{
    public Guid UserId { get; set; }
    public string? Topic { get; set; }
    public int? Difficulty { get; set; }
}

public class SubmitResponseRequest
{
    public Guid SessionId { get; set; }
    public string UserResponse { get; set; } = string.Empty;
    public int? ResponseTimeMs { get; set; }
}