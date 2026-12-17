using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace CrewTraining.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<ModuleCategory> ModuleCategories => Set<ModuleCategory>();
    public DbSet<SpeechModule> SpeechModules => Set<SpeechModule>();
    public DbSet<ScenarioTemplate> ScenarioTemplates => Set<ScenarioTemplate>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<SessionMessage> SessionMessages => Set<SessionMessage>();
    public DbSet<AiInteraction> AiInteractions => Set<AiInteraction>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DepartmentType> DepartmentTypes => Set<DepartmentType>();
    public DbSet<TrainingRule> TrainingRules => Set<TrainingRule>();
    public DbSet<TrainingTopic> TrainingTopics => Set<TrainingTopic>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Prompt> Prompts => Set<Prompt>();
    public DbSet<ScheduleStatus> ScheduleStatuses => Set<ScheduleStatus>();
    public DbSet<EnrollmentStatus> EnrollmentStatuses => Set<EnrollmentStatus>();
    public DbSet<TechnicalLesson> TechnicalLessons => Set<TechnicalLesson>();
    public DbSet<LessonPeriod> LessonPeriods => Set<LessonPeriod>();
    public DbSet<LessonSchedule> LessonSchedules => Set<LessonSchedule>();
    public DbSet<LessonEnrollment> LessonEnrollments => Set<LessonEnrollment>();
    public DbSet<LessonQuestion> LessonQuestions => Set<LessonQuestion>();
    public DbSet<LessonQuestionOption> LessonQuestionOptions => Set<LessonQuestionOption>();
    public DbSet<LessonAnswer> LessonAnswers => Set<LessonAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    private static string ToSnakeCase(string name)
    {
        return Regex.Replace(name, "([a-z0-9])([A-Z])", "$1_$2").ToLower();
    }
}