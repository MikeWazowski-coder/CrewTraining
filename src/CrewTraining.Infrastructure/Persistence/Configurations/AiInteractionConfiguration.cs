using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class AiInteractionConfiguration : IEntityTypeConfiguration<AiInteraction>
{
    public void Configure(EntityTypeBuilder<AiInteraction> builder)
    {
        builder.ToTable("ai_interactions");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.PromptType)
            .HasMaxLength(50)
            .HasColumnName("prompt_type");

        builder.Property(i => i.SystemPrompt)
            .IsRequired()
            .HasColumnName("system_prompt");

        builder.Property(i => i.UserPrompt)
            .HasColumnName("user_prompt");

        builder.Property(i => i.AiResponse)
            .IsRequired()
            .HasColumnType("jsonb")
            .HasColumnName("ai_response");

        builder.Property(i => i.TokensUsed)
            .HasColumnName("tokens_used");

        builder.Property(i => i.CostEstimate)
            .HasColumnType("decimal(10,6)")
            .HasColumnName("cost_estimate");

        builder.Property(i => i.LatencyMs)
            .HasColumnName("latency_ms");

        builder.Property(i => i.CreatedAt)
            .HasColumnName("created_at");

        // Связи
        builder.HasOne(i => i.Session)
            .WithMany(s => s.AiInteractions)
            .HasForeignKey(i => i.SessionId);

        builder.HasOne(i => i.Message)
            .WithMany(m => m.AiInteractions)
            .HasForeignKey(i => i.MessageId);
    }
}