namespace CrewTraining.Infrastructure.AI.DTOs;

public class PdfModuleData
{
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public List<PhrasePair> Phrases { get; set; } = new();
}

public class PhrasePair
{
    public string Russian { get; set; } = string.Empty;
    public string English { get; set; } = string.Empty;
    public string? Context { get; set; } // например "Особо важные пассажиры"
}