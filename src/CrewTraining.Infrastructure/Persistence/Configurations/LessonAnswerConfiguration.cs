using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class LessonAnswerConfiguration : IEntityTypeConfiguration<LessonAnswer>
{
    public void Configure(EntityTypeBuilder<LessonAnswer> builder)
    {
        builder.ToTable("lesson_answers");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
        builder.Property(a => a.EnrollmentId).HasColumnName("enrollment_id").IsRequired();
        builder.Property(a => a.QuestionId).HasColumnName("question_id").IsRequired();
        builder.Property(a => a.SelectedOptionIds).HasColumnName("selected_option_ids").HasColumnType("uuid[]");
        builder.Property(a => a.IsCorrect).HasColumnName("is_correct");
        builder.Property(a => a.PointsAwarded).HasColumnName("points_awarded");
        builder.Property(a => a.AnsweredAt).HasColumnName("answered_at").HasDefaultValueSql("now()");

        builder.HasOne(a => a.Enrollment)
            .WithMany(e => e.Answers)
            .HasForeignKey(a => a.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Question)
            .WithMany()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.EnrollmentId).HasDatabaseName("idx_answers_enrollment");
        builder.HasIndex(a => new { a.EnrollmentId, a.QuestionId }).IsUnique();
    }
}
