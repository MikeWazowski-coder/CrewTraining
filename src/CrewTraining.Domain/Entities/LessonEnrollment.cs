namespace CrewTraining.Domain.Entities;

public class LessonEnrollment
{
    public Guid Id { get; set; }
    public Guid ScheduleId { get; set; }
    public Guid CrewMemberId { get; set; }
    public Guid StatusId { get; set; }
    public short? TestScore { get; set; }
    public short? TestMaxScore { get; set; }
    public bool? TestPassed { get; set; }
    public int TestAttempts { get; set; }
    public DateTime? TestCompletedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public LessonSchedule? Schedule { get; set; }
    public User? CrewMember { get; set; }
    public EnrollmentStatus? Status { get; set; }
    public ICollection<LessonAnswer> Answers { get; set; } = new List<LessonAnswer>();
}
