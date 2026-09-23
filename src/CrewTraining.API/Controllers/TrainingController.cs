using System.Text.Json;
using CrewTraining.Domain.Entities;
using CrewTraining.Domain.Enums;
using CrewTraining.Infrastructure.AI;
using CrewTraining.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Microsoft.AspNetCore.Authorization;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingController : ControllerBase
{
    private readonly DeepSeekClient _deepSeekClient;
    private readonly RAGService _ragService;
    private readonly AppDbContext _dbContext;
    private readonly PromptService _promptService;
    private const int MaxSteps = 5;

    public TrainingController(
        DeepSeekClient deepSeekClient,
        RAGService ragService,
        AppDbContext dbContext,
        PromptService promptService)
    {
        _deepSeekClient = deepSeekClient;
        _ragService = ragService;
        _dbContext = dbContext;
        _promptService = promptService;
    }

    private async Task<string> GetRulesContext(string topic)
    {
        var rules = await _ragService.FindRelevantRulesAsync(topic, topK: 3);
        if (rules.Count == 0) return string.Empty;
        return "\n\nПРАВИЛА АВИАКОМПАНИИ:\n" + _ragService.BuildRulesContext(rules);
    }

    private static string CleanJson(string response)
    {
        return response.Replace("```json", "").Replace("```", "").Trim();
    }

    [Authorize]
    [HttpPost("generate-scenario")]
    public async Task<IActionResult> GenerateScenario([FromBody] GenerateScenarioRequest request)
    {
        var topicPrompt = request.Topic ?? "общение с пассажирами";
        if (request.TopicId.HasValue)
        {
            var topic = await _dbContext.TrainingTopics.FindAsync(request.TopicId.Value);
            if (topic?.Prompt != null) topicPrompt = topic.Prompt;
        }

        var relevantChunks = await _ragService.FindRelevantChunksAsync(topicPrompt, topK: 10);
        var speechContext = _ragService.BuildContextFromChunks(relevantChunks);
        var rulesContext = await GetRulesContext(topicPrompt);

        var systemPrompt = await _promptService.GetPromptAsync("generate_scenario", new Dictionary<string, string>
        {
            ["rules_context"] = rulesContext,
            ["speech_context"] = speechContext
        });

        var userMessage = string.Format("Создай сценарий. Контекст: {0}. Сложность: {1}/5.", topicPrompt, request.Difficulty ?? 3);

        try
        {
            var response = await _deepSeekClient.ChatAsync(systemPrompt, userMessage, temperature: 1.2, maxTokens: 1000);
            var cleanedResponse = CleanJson(response);
            var scenario = JsonSerializer.Deserialize<JsonElement>(cleanedResponse);

            var session = new TrainingSession
            {
                Id = Guid.NewGuid(),
                UserId = Guid.Parse(request.UserId),
                GeneratedSituation = cleanedResponse,
                Status = SessionStatus.Active,
                CurrentStep = 1,
                TotalSteps = MaxSteps,
                TopicId = request.TopicId,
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

            // Логируем AI запрос
            _dbContext.AiInteractions.Add(new AiInteraction
            {
                Id = Guid.NewGuid(),
                SessionId = session.Id,
                PromptType = "generate_scenario",
                SystemPrompt = systemPrompt,
                UserPrompt = userMessage,
                AiResponse = cleanedResponse,
                CreatedAt = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync();

            return Ok(new { sessionId = session.Id, scenario, passengerFirstPhrase = firstMessage.Content });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [Authorize]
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

        var sessionInfo = await _dbContext.TrainingSessions
            .Include(s => s.Topic)
            .FirstOrDefaultAsync(s => s.Id == sessionId);
        var topicTitle = sessionInfo?.Topic?.Title ?? "";

        var messages = await _dbContext.SessionMessages
            .Where(m => m.SessionId == request.SessionId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        var relevantChunks = await _ragService.FindRelevantChunksAsync(request.UserResponse, topK: 10);
        var speechContext = _ragService.BuildContextFromChunks(relevantChunks);
        var rulesContext = await GetRulesContext(topicTitle.Length > 0 ? topicTitle : generatedSituation);
        var isLastStep = currentStep >= MaxSteps;

        var systemPrompt = await _promptService.GetPromptAsync("evaluate_response", new Dictionary<string, string>
        {
            ["rules_context"] = rulesContext,
            ["speech_context"] = speechContext
        });

        // Формируем полную историю диалога
        var dialogHistory = string.Join("\n", messages.Select(m =>
            (m.Role == MessageRole.AiPassenger ? "ПАССАЖИР: " : "БОРТПРОВОДНИК: ") + m.Content));

        var userMessage = "ТЕМА: " + topicTitle + "\n" +
            "Ситуация: " + generatedSituation + "\n\n" +
            "ИСТОРИЯ ДИАЛОГА:\n" + dialogHistory + "\n\n" +
            "Новый ответ сотрудника: " + request.UserResponse + "\n\n" +
            (isLastStep ? "Это последний шаг. Дай итоговую оценку.\n" : "") +
            "Оцени ответ В КОНТЕКСТЕ ВСЕГО ДИАЛОГА. Если предыдущие шаги уже решили часть проблемы, не требуй этого снова.";

        try
        {
            var response = await _deepSeekClient.ChatAsync(systemPrompt, userMessage, temperature: 0.7, maxTokens: 800);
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
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.SessionMessages.Add(userMessageEntity);

            var nextPhrase = evaluation.TryGetProperty("next_passenger_phrase", out var pp) ? pp.GetString() : null;
            if (!string.IsNullOrEmpty(nextPhrase))
            {
                _dbContext.SessionMessages.Add(new SessionMessage
                {
                    Id = Guid.NewGuid(),
                    SessionId = sessionId,
                    Role = MessageRole.AiPassenger,
                    Content = nextPhrase,
                    StepNumber = currentStep + 1,
                    CreatedAt = DateTime.UtcNow
                });
            }

            _dbContext.AiInteractions.Add(new AiInteraction
            {
                Id = Guid.NewGuid(),
                SessionId = sessionId,
                MessageId = userMessageEntity.Id,
                PromptType = "evaluate_response",
                SystemPrompt = systemPrompt,
                UserPrompt = userMessage,
                AiResponse = cleanedResponse,
                CreatedAt = DateTime.UtcNow
            });

            var totalScore = evaluation.GetProperty("total_score").GetInt32();
            var isSatisfied = evaluation.TryGetProperty("is_satisfied", out var sp) && sp.GetBoolean();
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
                    ? "Достигнут лимит шагов. Тренировка завершена."
                    : "Пассажир удовлетворен. Тренировка успешно завершена!";

                var rec = evaluation.TryGetProperty("final_recommendations", out var rp) ? rp.GetString() : "";
                if (!string.IsNullOrEmpty(rec)) completedMessage += "\n\nРекомендации: " + rec;
            }
            else
            {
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
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [Authorize]
    [HttpPost("{sessionId}/complete")]
    public async Task<IActionResult> CompleteSession(Guid sessionId)
    {
        var session = await _dbContext.TrainingSessions.FirstOrDefaultAsync(s => s.Id == sessionId);
        if (session == null) return NotFound("Сессия не найдена");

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

    [Authorize]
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
                TopicId = s.TopicId,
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

    [Authorize]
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

        if (session == null) return Ok(new { hasActive = false });
        return Ok(new { hasActive = true, session.Id, session.CurrentStep, session.TotalSteps, session.Messages });
    }

    [Authorize]
    [HttpGet("instructor-stats/{instructorId}")]
    public async Task<IActionResult> GetInstructorStats(Guid instructorId, [FromQuery] Guid? topicId)
    {
        var crewMembers = await _dbContext.Users
            .Where(u => u.InstructorId == instructorId && u.IsActive)
            .ToListAsync();

        var allTopics = await _dbContext.TrainingTopics
            .Where(t => t.IsActive)
            .OrderBy(t => t.SortOrder)
            .Select(t => new { TopicId = t.Id, TopicTitle = t.Title })
            .ToListAsync();

        var result = new List<object>();
        foreach (var u in crewMembers)
        {
            var completedQuery = _dbContext.TrainingSessions
                .Where(s => s.UserId == u.Id && s.Status == SessionStatus.Completed && s.Score != null && s.Score > 0);

            if (topicId.HasValue)
                completedQuery = completedQuery.Where(s => s.TopicId == topicId);

            var completed = await completedQuery.ToListAsync();
            var avgScore = completed.Any() ? Math.Round(completed.Average(s => s.Score!.Value), 2) : 0;

            var totalQuery = _dbContext.TrainingSessions.Where(s => s.UserId == u.Id);
            if (topicId.HasValue)
                totalQuery = totalQuery.Where(s => s.TopicId == topicId);

            result.Add(new
            {
                u.Id,
                u.Login,
                u.FirstName,
                u.LastName,
                TotalTrainings = await totalQuery.CountAsync(),
                CompletedTrainings = completed.Count,
                AverageScore = avgScore,
                LastTrainingDate = await _dbContext.TrainingSessions
                    .Where(s => s.UserId == u.Id && (topicId == null || s.TopicId == topicId))
                    .OrderByDescending(s => s.CreatedAt)
                    .Select(s => (DateTime?)s.CreatedAt)
                    .FirstOrDefaultAsync()
            });
        }

        return Ok(new { Topics = allTopics, CrewMembers = result });
    }
}

public class GenerateScenarioRequest
{
    public string UserId { get; set; } = string.Empty;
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