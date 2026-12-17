using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class LessonEnrollmentConfiguration : IEntityTypeConfiguration<LessonEnrollment>
{
    public void Configure(EntityTypeBuilder<LessonEnrollment> builder)
    {
        builder.ToTable("lesson_enrollments");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
        builder.Property(e => e.ScheduleId).HasColumnName("schedule_id").IsRequired();
        builder.Property(e => e.CrewMemberId).HasColumnName("crew_member_id").IsRequired();
        builder.Property(e => e.StatusId).HasColumnName("status_id").IsRequired();
        builder.Property(e => e.TestScore).HasColumnName("test_score");
        builder.Property(e => e.TestMaxScore).HasColumnName("test_max_score");
        builder.Property(e => e.TestPassed).HasColumnName("test_passed");
        builder.Property(e => e.TestAttempts).HasColumnName("test_attempts");
        builder.Property(e => e.TestCompletedAt).HasColumnName("test_completed_at");
        builder.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        builder.HasOne(e => e.Schedule)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.ScheduleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.CrewMember)
            .WithMany()
            .HasForeignKey(e => e.CrewMemberId);

        builder.HasOne(e => e.Status)
            .WithMany()
            .HasForeignKey(e => e.StatusId);

        builder.HasIndex(e => e.CrewMemberId).HasDatabaseName("idx_enrollments_crew");
        builder.HasIndex(e => e.ScheduleId).HasDatabaseName("idx_enrollments_schedule");
        builder.HasIndex(e => e.StatusId).HasDatabaseName("idx_enrollments_status");
        builder.HasIndex(e => new { e.ScheduleId, e.CrewMemberId }).IsUnique();
    }
}
