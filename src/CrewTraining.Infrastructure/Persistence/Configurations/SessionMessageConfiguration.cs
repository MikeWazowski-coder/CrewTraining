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
        builder.Property(m => m.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(m => m.SessionId).HasColumnName("session_id");
        builder.Property(m => m.Role).HasColumnName("role").HasMaxLength(20).HasConversion<string>();
        builder.Property(m => m.Content).HasColumnName("content").IsRequired();
        builder.Property(m => m.AudioUrl).HasColumnName("audio_url");
        builder.Property(m => m.StepNumber).HasColumnName("step_number");
        builder.Property(m => m.AiAnalysis).HasColumnName("ai_analysis").HasColumnType("jsonb");
        builder.Property(m => m.ResponseTimeMs).HasColumnName("response_time_ms");
        builder.Property(m => m.CreatedAt).HasColumnName("created_at");

        builder.HasOne(m => m.Session)
            .WithMany(s => s.Messages)
            .HasForeignKey(m => m.SessionId);
    }
}