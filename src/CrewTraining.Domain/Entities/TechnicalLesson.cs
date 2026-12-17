namespace CrewTraining.Domain.Entities;

public class TechnicalLesson
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Content { get; set; }
    public int? DurationMinutes { get; set; }
    public short PassingScore { get; set; } = 70;
    public short MaxAttempts { get; set; } = 3;
    public Guid[] TargetDepartmentIds { get; set; } = Array.Empty<Guid>();
    public Guid? CreatedBy { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User? Creator { get; set; }
    public ICollection<LessonPeriod> Periods { get; set; } = new List<LessonPeriod>();
    public ICollection<LessonSchedule> Schedules { get; set; } = new List<LessonSchedule>();
    public ICollection<LessonQuestion> Questions { get; set; } = new List<LessonQuestion>();
}
