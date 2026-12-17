using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
{
    public void Configure(EntityTypeBuilder<TrainingSession> builder)
    {
        builder.ToTable("training_sessions");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(s => s.UserId).HasColumnName("user_id");
        builder.Property(s => s.ScenarioTemplateId).HasColumnName("scenario_template_id");
        builder.Property(s => s.TopicId).HasColumnName("topic_id");
        builder.Property(s => s.GeneratedSituation).HasColumnName("generated_situation").IsRequired().HasColumnType("jsonb");
        builder.Property(s => s.Status).HasColumnName("status").HasMaxLength(20).HasConversion<string>();
        builder.Property(s => s.CurrentStep).HasColumnName("current_step");
        builder.Property(s => s.TotalSteps).HasColumnName("total_steps");
        builder.Property(s => s.Score).HasColumnName("score").HasConversion<short?>();
        builder.Property(s => s.MaxScore).HasColumnName("max_score").HasConversion<short>();
        builder.Property(s => s.CompletedAt).HasColumnName("completed_at");
        builder.Property(s => s.AiModelUsed).HasColumnName("ai_model_used").HasMaxLength(50);
        builder.Property(s => s.AiTokensUsed).HasColumnName("ai_tokens_used");
        builder.Property(s => s.CreatedAt).HasColumnName("created_at");
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");

        builder.HasOne(s => s.User)
            .WithMany(u => u.TrainingSessions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.ScenarioTemplate)
            .WithMany(t => t.TrainingSessions)
            .HasForeignKey(s => s.ScenarioTemplateId);

        builder.HasOne(s => s.Topic)
            .WithMany()
            .HasForeignKey(s => s.TopicId);
    }
}