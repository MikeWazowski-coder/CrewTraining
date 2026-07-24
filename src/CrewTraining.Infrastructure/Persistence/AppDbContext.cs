using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrewTraining.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<ModuleCategory> ModuleCategories => Set<ModuleCategory>();
    public DbSet<SpeechModule> SpeechModules => Set<SpeechModule>();
    public DbSet<ScenarioTemplate> ScenarioTemplates => Set<ScenarioTemplate>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<SessionMessage> SessionMessages => Set<SessionMessage>();
    public DbSet<AiInteraction> AiInteractions => Set<AiInteraction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Применяем все конфигурации
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}