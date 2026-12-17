namespace CrewTraining.Domain.Entities;

public class LessonAnswer
{
    public Guid Id { get; set; }
    public Guid EnrollmentId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid[] SelectedOptionIds { get; set; } = Array.Empty<Guid>();
    public bool? IsCorrect { get; set; }
    public short PointsAwarded { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

    public LessonEnrollment? Enrollment { get; set; }
    public LessonQuestion? Question { get; set; }
}
