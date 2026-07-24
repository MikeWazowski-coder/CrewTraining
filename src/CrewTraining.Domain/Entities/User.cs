using CrewTraining.Domain.Enums;

namespace CrewTraining.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Student;
    public string? CrewPosition { get; set; }
    public string? BaseAirport { get; set; }
    public int? YearsOfExperience { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastTrainingDate { get; set; }
    public string? Metadata { get; set; } // JSONB
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
    public ICollection<SpeechModule> CreatedModules { get; set; } = new List<SpeechModule>();
}