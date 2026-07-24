namespace CrewTraining.Domain.Entities;

public class ModuleCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentId { get; set; }
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ModuleCategory? Parent { get; set; }
    public ICollection<ModuleCategory> Children { get; set; } = new List<ModuleCategory>();
    public ICollection<SpeechModule> SpeechModules { get; set; } = new List<SpeechModule>();
}