using CrewTraining.Domain.Enums;

namespace CrewTraining.Domain.Entities;

public class SpeechModule
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string SituationDescription { get; set; } = string.Empty;
    public string? PassengerType { get; set; }
    public string ExampleDialogue { get; set; } = "[]"; // JSONB
    public string CommunicationTechniques { get; set; } = "[]"; // JSONB
    public string ProhibitedPhrases { get; set; } = "[]"; // JSONB
    public string MandatoryElements { get; set; } = "[]"; // JSONB
    public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Medium;
    public int? DurationMinutes { get; set; }
    public string Language { get; set; } = "ru";
    public string[]? Tags { get; set; }
    public bool IsActive { get; set; } = true;
    public int Version { get; set; } = 1;
    public Guid? CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ModuleCategory Category { get; set; } = null!;
    public User? CreatedBy { get; set; }
}