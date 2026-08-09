using CrewTraining.Domain.Enums;

namespace CrewTraining.Domain.Entities;

public class TrainingSession
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? ScenarioTemplateId { get; set; }
    public Guid? TopicId { get; set; }
    public string GeneratedSituation { get; set; } = "{}";
    public SessionStatus Status { get; set; } = SessionStatus.Active;
    public int CurrentStep { get; set; } = 1;
    public int? TotalSteps { get; set; }
    public int? Score { get; set; }
    public int MaxScore { get; set; } = 100;
    public DateTime? CompletedAt { get; set; }
    public string AiModelUsed { get; set; } = "deepseek-chat";
    public int AiTokensUsed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public ScenarioTemplate? ScenarioTemplate { get; set; }
    public TrainingTopic? Topic { get; set; }
    public ICollection<SessionMessage> Messages { get; set; } = new List<SessionMessage>();
    public ICollection<AiInteraction> AiInteractions { get; set; } = new List<AiInteraction>();
}