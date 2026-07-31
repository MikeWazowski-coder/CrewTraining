namespace CrewTraining.Domain.Entities;

public class Department
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid DepartmentTypeId { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DepartmentType? DepartmentType { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
}