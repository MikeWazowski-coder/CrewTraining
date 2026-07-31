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

    public TrainingController(
        DeepSeekClient deepSeekClient,
        RAGService ragService,
        AppDbContext dbContext)
    {
        _deepSeekClient = deepSeekClient;
        _ragService = ragService;
        _dbContext = dbContext;
    }

    private async Task<string> GetRulesContext()
    {
        var rules = await _dbContext.TrainingRules
            .Where(r => r.IsActive)
            .OrderByDescending(r => r.Priority)
            .ToListAsync();

        if (rules.Count == 0) return string.Empty;

        return @"

ПРАВИЛА АВИАКОМПАНИИ (необходимо строго соблюдать при генерации и оценке):

" + string.Join("\n", rules.Select(r => r.Content)) + @"

КЛЮЧЕВЫЕ ПРАВИЛА ДЛЯ ПРОВЕРКИ:
1. Места Space+ (включая места у аварийного выхода) предоставляются ТОЛЬКО:
   - Участникам Аэрофлот Бонус уровней Gold, Platinum, Infinite Pro, Infinite.
   - Пассажирам, оформившим услугу Space+ на регистрации.
2. Обычный пассажир НЕ МОЖЕТ занять место Space+ у аварийного выхода.
3. На кресло у аварийного люка НЕЛЬЗЯ сажать: лиц младше 18 лет, не говорящих на русском ИЛИ английском.
4. В ряду аварийного выхода НЕЛЬЗЯ размещать: детей до 12 лет, младенцев, беременных, пассажиров с животными, с ограничениями здоровья, с удлинительным ремнем.
5. Повышение класса обслуживания на борту НЕ допускается (кроме исключений по здоровью).
6. Пересадка возможна только после окончания посадки или после взлета.
7. При самовольном занятии Space+ - устное предупреждение, доложить СБ.
8. Обмен местами между пассажирами разных классов - однократно, услуги по новому классу.
9. Пассажир с гипсом/ортезом может быть пересажен в бизнес-класс при наличии мест.
10. Ребенок до 12 лет должен сидеть с сопровождающим в одном блоке, или рядом через проход.
";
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
        var relevantChunks = await _ragService.FindRelevantChunksAsync(
            request.Topic ?? "общение с пассажирами", topK: 5);
        var speechContext = _ragService.BuildContextFromChunks(relevantChunks);
        var rulesContext = await GetRulesContext();

        var systemPrompt = @"Ты - генератор тренировочных сценариев для отработки коммуникативных навыков бортпроводников.

" + rulesContext + @"

" + speechContext + @"

Правила генерации:
1. Создай уникальную ситуацию с пассажиром
2. Используй стиль общения из речевых модулей компании
3. Ситуация должна быть реалистичной
4. Укажи настроение пассажира и контекст
5. УЧТИ ПРАВИЛА АВИАКОМПАНИИ при создании ситуации
6. В context.complication укажи какие правила применимы к ситуации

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
        ""complication"": ""Осложняющий фактор и применимые правила""
    }
}";

        var userMessage = string.Format("Создай сценарий на тему: {0}. Сложность: {1}/5.",
            request.Topic ?? "общение с пассажирами",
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
                TotalSteps = 5,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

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
            .OrderBy(m => m.StepNumber)
            .ToListAsync();

        var relevantChunks = await _ragService.FindRelevantChunksAsync(
            request.UserResponse, topK: 3);
        var speechContext = _ragService.BuildContextFromChunks(relevantChunks);
        var rulesContext = await GetRulesContext();

        var systemPrompt = @"Ты - эксперт по оценке коммуникативных навыков бортпроводников.

" + rulesContext + @"

" + speechContext + @"

СТРОГАЯ ПРОВЕРКА ПО ПРАВИЛАМ:
- Места Space+ (включая аварийный выход) — ТОЛЬКО для участников Аэрофлот Бонус Gold/Platinum/Infinite.
- Обычный пассажир НЕ ИМЕЕТ ПРАВА на Space+ у аварийного выхода, даже если говорит по-английски и 18+.
- Если пассажир НЕ участник бонусной программы — ОТКАЗ в пересадке на Space+.
- На кресло у люка также требуются: 18+ лет, владение русским ИЛИ английским.
- В ряду аварийного выхода НЕЛЬЗЯ: дети до 12, младенцы, беременные, животные, ограничения здоровья.
- Повышение класса обслуживания на борту НЕ допускается (кроме медицинских исключений).
- Пересадка ТОЛЬКО после посадки или после взлета.

Оцени ответ сотрудника по критериям:
1. Эмпатия (1-10)
2. Решение проблемы (1-10)  
3. Соответствие стандартам компании (1-10)
4. Соответствие ПРАВИЛАМ АВИАКОМПАНИИ (1-10) - самый важный критерий
5. Ясность коммуникации (1-10)

Также укажи:
- Нарушил ли сотрудник какие-либо правила авиакомпании
- Сильные стороны ответа
- Что можно улучшить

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
    ""next_passenger_phrase"": ""Ответ пассажира""
}";

        var userMessage = "Ситуация: " + generatedSituation + "\n" +
            "Диалог: " + JsonSerializer.Serialize(messages.Select(m => new { role = m.Role.ToString(), content = m.Content })) + "\n" +
            "Ответ сотрудника: " + request.UserResponse + "\n\n" +
            "Оцени ответ (строго проверь соответствие правилам авиакомпании) и продолжи диалог.";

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

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                evaluation,
                nextPassengerPhrase = nextPhrase,
                currentStep = currentStep + 1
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