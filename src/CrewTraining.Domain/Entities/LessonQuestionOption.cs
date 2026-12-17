namespace CrewTraining.Domain.Entities;

public class LessonQuestionOption
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int OrderIndex { get; set; }

    public LessonQuestion? Question { get; set; }
}
