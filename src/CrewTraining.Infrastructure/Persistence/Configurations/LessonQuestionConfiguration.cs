using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class LessonQuestionConfiguration : IEntityTypeConfiguration<LessonQuestion>
{
    public void Configure(EntityTypeBuilder<LessonQuestion> builder)
    {
        builder.ToTable("lesson_questions");
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
        builder.Property(q => q.LessonId).HasColumnName("lesson_id").IsRequired();
        builder.Property(q => q.Question).HasColumnName("question").IsRequired();
        builder.Property(q => q.QuestionType).HasColumnName("question_type").IsRequired().HasMaxLength(20);
        builder.Property(q => q.OrderIndex).HasColumnName("order_index");
        builder.Property(q => q.Points).HasColumnName("points");
        builder.Property(q => q.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasOne(q => q.Lesson)
            .WithMany(l => l.Questions)
            .HasForeignKey(q => q.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(q => q.LessonId).HasDatabaseName("idx_questions_lesson");
    }
}
