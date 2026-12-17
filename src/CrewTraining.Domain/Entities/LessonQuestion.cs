namespace CrewTraining.Domain.Entities;

public class LessonQuestion
{
    public Guid Id { get; set; }
    public Guid LessonId { get; set; }
    public string Question { get; set; } = string.Empty;
    public string QuestionType { get; set; } = "single";
    public int OrderIndex { get; set; }
    public short Points { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public TechnicalLesson? Lesson { get; set; }
    public ICollection<LessonQuestionOption> Options { get; set; } = new List<LessonQuestionOption>();
}
