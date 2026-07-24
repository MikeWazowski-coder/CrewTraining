using CrewTraining.Domain.Enums;

namespace CrewTraining.Domain.Entities;

public class SessionMessage
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public MessageRole Role { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? AudioUrl { get; set; }
    public int StepNumber { get; set; }
    public string? AiAnalysis { get; set; } // JSONB
    public int? ResponseTimeMs { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public TrainingSession Session { get; set; } = null!;
    public ICollection<AiInteraction> AiInteractions { get; set; } = new List<AiInteraction>();
}