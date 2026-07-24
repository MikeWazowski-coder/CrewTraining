using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class SpeechModuleConfiguration : IEntityTypeConfiguration<SpeechModule>
{
    public void Configure(EntityTypeBuilder<SpeechModule> builder)
    {
        builder.ToTable("speech_modules");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(m => m.SituationDescription)
            .IsRequired()
            .HasColumnName("situation_description");

        builder.Property(m => m.PassengerType)
            .HasMaxLength(50)
            .HasColumnName("passenger_type");

        builder.Property(m => m.ExampleDialogue)
            .IsRequired()
            .HasColumnType("jsonb")
            .HasColumnName("example_dialogue");

        builder.Property(m => m.CommunicationTechniques)
            .HasColumnType("jsonb")
            .HasColumnName("communication_techniques");

        builder.Property(m => m.ProhibitedPhrases)
            .HasColumnType("jsonb")
            .HasColumnName("prohibited_phrases");

        builder.Property(m => m.MandatoryElements)
            .HasColumnType("jsonb")
            .HasColumnName("mandatory_elements");

        builder.Property(m => m.DifficultyLevel)
            .HasColumnName("difficulty_level");

        builder.Property(m => m.DurationMinutes)
            .HasColumnName("duration_minutes");

        builder.Property(m => m.Language)
            .HasMaxLength(10)
            .HasColumnName("language");

        builder.Property(m => m.Tags)
            .HasColumnName("tags");

        builder.Property(m => m.IsActive)
            .HasColumnName("is_active");

        builder.Property(m => m.Version)
            .HasColumnName("version");

        builder.Property(m => m.CreatedById)
            .HasColumnName("created_by");

        builder.Property(m => m.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(m => m.UpdatedAt)
            .HasColumnName("updated_at");

        // Связь с категорией
        builder.HasOne(m => m.Category)
            .WithMany(c => c.SpeechModules)
            .HasForeignKey(m => m.CategoryId);
    }
}