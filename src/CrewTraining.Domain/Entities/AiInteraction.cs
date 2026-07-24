namespace CrewTraining.Domain.Entities;

public class AiInteraction
{
    public Guid Id { get; set; }
    public Guid? SessionId { get; set; }
    public Guid? MessageId { get; set; }
    public string? PromptType { get; set; }
    public string SystemPrompt { get; set; } = string.Empty;
    public string? UserPrompt { get; set; }
    public string AiResponse { get; set; } = "{}"; // JSONB
    public int? TokensUsed { get; set; }
    public decimal? CostEstimate { get; set; }
    public int? LatencyMs { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public TrainingSession? Session { get; set; }
    public SessionMessage? Message { get; set; }
}