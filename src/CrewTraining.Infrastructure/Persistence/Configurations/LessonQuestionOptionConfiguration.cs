using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class LessonQuestionOptionConfiguration : IEntityTypeConfiguration<LessonQuestionOption>
{
    public void Configure(EntityTypeBuilder<LessonQuestionOption> builder)
    {
        builder.ToTable("lesson_question_options");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
        builder.Property(o => o.QuestionId).HasColumnName("question_id").IsRequired();
        builder.Property(o => o.OptionText).HasColumnName("option_text").IsRequired();
        builder.Property(o => o.IsCorrect).HasColumnName("is_correct");
        builder.Property(o => o.OrderIndex).HasColumnName("order_index");

        builder.HasOne(o => o.Question)
            .WithMany(q => q.Options)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(o => o.QuestionId).HasDatabaseName("idx_options_question");
    }
}
