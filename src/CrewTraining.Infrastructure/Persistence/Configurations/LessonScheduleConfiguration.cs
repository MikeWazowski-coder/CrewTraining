using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class LessonScheduleConfiguration : IEntityTypeConfiguration<LessonSchedule>
{
    public void Configure(EntityTypeBuilder<LessonSchedule> builder)
    {
        builder.ToTable("lesson_schedules");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
        builder.Property(s => s.LessonId).HasColumnName("lesson_id").IsRequired();
        builder.Property(s => s.InstructorId).HasColumnName("instructor_id").IsRequired();
        builder.Property(s => s.ScheduledAt).HasColumnName("scheduled_at").IsRequired();
        builder.Property(s => s.Location).HasColumnName("location").HasMaxLength(255);
        builder.Property(s => s.MaxParticipants).HasColumnName("max_participants");
        builder.Property(s => s.StatusId).HasColumnName("status_id").IsRequired();
        builder.Property(s => s.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        builder.HasOne(s => s.Lesson)
            .WithMany(l => l.Schedules)
            .HasForeignKey(s => s.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Instructor)
            .WithMany()
            .HasForeignKey(s => s.InstructorId);

        builder.HasOne(s => s.Status)
            .WithMany()
            .HasForeignKey(s => s.StatusId);

        builder.HasIndex(s => s.LessonId).HasDatabaseName("idx_schedules_lesson");
        builder.HasIndex(s => s.InstructorId).HasDatabaseName("idx_schedules_instructor");
        builder.HasIndex(s => s.ScheduledAt).HasDatabaseName("idx_schedules_datetime");
    }
}
