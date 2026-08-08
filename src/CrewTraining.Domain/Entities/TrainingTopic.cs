namespace CrewTraining.Domain.Entities;

public class TrainingTopic
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DifficultyLevel { get; set; } = 3;
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public string? Prompt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
