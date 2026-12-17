namespace CrewTraining.Domain.Entities;

public class LessonPeriod
{
    public Guid Id { get; set; }
    public Guid LessonId { get; set; }
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public TechnicalLesson? Lesson { get; set; }
}
