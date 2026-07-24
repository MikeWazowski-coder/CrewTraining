using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class SessionMessageConfiguration : IEntityTypeConfiguration<SessionMessage>
{
    public void Configure(EntityTypeBuilder<SessionMessage> builder)
    {
        builder.ToTable("session_messages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Role)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("role");

        builder.Property(m => m.Content)
            .IsRequired()
            .HasColumnName("content");

        builder.Property(m => m.AudioUrl)
            .HasColumnName("audio_url");

        builder.Property(m => m.StepNumber)
            .HasColumnName("step_number");

        builder.Property(m => m.AiAnalysis)
            .HasColumnType("jsonb")
            .HasColumnName("ai_analysis");

        builder.Property(m => m.ResponseTimeMs)
            .HasColumnName("response_time_ms");

        builder.Property(m => m.CreatedAt)
            .HasColumnName("created_at");

        // Связь с сессией
        builder.HasOne(m => m.Session)
            .WithMany(s => s.Messages)
            .HasForeignKey(m => m.SessionId);
    }
}