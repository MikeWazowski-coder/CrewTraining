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
        builder.Property(i => i.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(i => i.SessionId).HasColumnName("session_id");
        builder.Property(i => i.MessageId).HasColumnName("message_id");
        builder.Property(i => i.PromptType).HasColumnName("prompt_type").HasMaxLength(50);
        builder.Property(i => i.SystemPrompt).HasColumnName("system_prompt").IsRequired();
        builder.Property(i => i.UserPrompt).HasColumnName("user_prompt");
        builder.Property(i => i.AiResponse).HasColumnName("ai_response").IsRequired().HasColumnType("jsonb");
        builder.Property(i => i.TokensUsed).HasColumnName("tokens_used");
        builder.Property(i => i.CostEstimate).HasColumnName("cost_estimate").HasColumnType("decimal(10,6)");
        builder.Property(i => i.LatencyMs).HasColumnName("latency_ms");
        builder.Property(i => i.CreatedAt).HasColumnName("created_at");

        builder.HasOne(i => i.Session)
            .WithMany(s => s.AiInteractions)
            .HasForeignKey(i => i.SessionId);

        builder.HasOne(i => i.Message)
            .WithMany(m => m.AiInteractions)
            .HasForeignKey(i => i.MessageId);
    }
}