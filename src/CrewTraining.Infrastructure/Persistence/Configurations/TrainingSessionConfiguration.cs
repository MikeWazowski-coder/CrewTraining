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

        builder.Property(s => s.GeneratedSituation)
            .IsRequired()
            .HasColumnType("jsonb")
            .HasColumnName("generated_situation");

        builder.Property(s => s.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("status");

        builder.Property(s => s.CurrentStep)
            .HasColumnName("current_step");

        builder.Property(s => s.TotalSteps)
            .HasColumnName("total_steps");

        builder.Property(s => s.Score)
            .HasColumnName("score");

        builder.Property(s => s.MaxScore)
            .HasColumnName("max_score");

        builder.Property(s => s.CompletedAt)
            .HasColumnName("completed_at");

        builder.Property(s => s.AiModelUsed)
            .HasMaxLength(50)
            .HasColumnName("ai_model_used");

        builder.Property(s => s.AiTokensUsed)
            .HasColumnName("ai_tokens_used");

        builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(s => s.UpdatedAt)
            .HasColumnName("updated_at");

        // Связи
        builder.HasOne(s => s.User)
            .WithMany(u => u.TrainingSessions)
            .HasForeignKey(s => s.UserId);

        builder.HasOne(s => s.ScenarioTemplate)
            .WithMany(t => t.TrainingSessions)
            .HasForeignKey(s => s.ScenarioTemplateId);

        builder.HasMany(s => s.Messages)
            .WithOne(m => m.Session)
            .HasForeignKey(m => m.SessionId);

        builder.HasMany(s => s.AiInteractions)
            .WithOne(a => a.Session)
            .HasForeignKey(a => a.SessionId);
    }
}