using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrewTraining.Infrastructure.Persistence;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<ModuleCategory> ModuleCategories { get; }
    DbSet<SpeechModule> SpeechModules { get; }
    DbSet<ScenarioTemplate> ScenarioTemplates { get; }
    DbSet<TrainingSession> TrainingSessions { get; }
    DbSet<SessionMessage> SessionMessages { get; }
    DbSet<AiInteraction> AiInteractions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}