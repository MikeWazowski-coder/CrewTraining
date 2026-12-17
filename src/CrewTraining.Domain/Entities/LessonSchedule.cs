namespace CrewTraining.Domain.Entities;

public class LessonSchedule
{
    public Guid Id { get; set; }
    public Guid LessonId { get; set; }
    public Guid InstructorId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string? Location { get; set; }
    public int? MaxParticipants { get; set; }
    public Guid StatusId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public TechnicalLesson? Lesson { get; set; }
    public User? Instructor { get; set; }
    public ScheduleStatus? Status { get; set; }
    public ICollection<LessonEnrollment> Enrollments { get; set; } = new List<LessonEnrollment>();
}
