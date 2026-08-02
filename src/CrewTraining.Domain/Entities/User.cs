namespace CrewTraining.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Login { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? InstructorId { get; set; }
    public string? CrewPosition { get; set; }
    public string? BaseAirport { get; set; }
    public int? YearsOfExperience { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastTrainingDate { get; set; }
    public string? Metadata { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Department? Department { get; set; }
    public User? Instructor { get; set; }
    public ICollection<User> Subordinates { get; set; } = new List<User>();
    public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
}