using CrewTraining.Domain.Enums;

namespace CrewTraining.Domain.Entities;

public class ScenarioTemplate
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ScenarioContext { get; set; } = "{}"; // JSONB
    public string VariationParameters { get; set; } = "{}"; // JSONB
    public string SystemPrompt { get; set; } = string.Empty;
    public double AiTemperature { get; set; } = 1.2;
    public double AiTopP { get; set; } = 0.9;
    public double AiFrequencyPenalty { get; set; } = 0.5;
    public double AiPresencePenalty { get; set; } = 0.5;
    public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Medium;
    public int? EstimatedTime { get; set; }
    public int PassingScore { get; set; } = 70;
    public string? RequiredModules { get; set; } // JSONB массив
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
}