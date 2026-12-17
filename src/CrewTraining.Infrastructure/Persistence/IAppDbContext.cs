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
    DbSet<ScheduleStatus> ScheduleStatuses { get; }
    DbSet<EnrollmentStatus> EnrollmentStatuses { get; }
    DbSet<TechnicalLesson> TechnicalLessons { get; }
    DbSet<LessonPeriod> LessonPeriods { get; }
    DbSet<LessonSchedule> LessonSchedules { get; }
    DbSet<LessonEnrollment> LessonEnrollments { get; }
    DbSet<LessonQuestion> LessonQuestions { get; }
    DbSet<LessonQuestionOption> LessonQuestionOptions { get; }
    DbSet<LessonAnswer> LessonAnswers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}