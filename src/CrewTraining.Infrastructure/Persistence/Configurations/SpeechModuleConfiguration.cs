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
        builder.Property(m => m.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(m => m.CategoryId).HasColumnName("category_id");
        builder.Property(m => m.Title).HasColumnName("title").IsRequired().HasMaxLength(255);
        builder.Property(m => m.SituationDescription).HasColumnName("situation_description").IsRequired();
        builder.Property(m => m.PassengerType).HasColumnName("passenger_type").HasMaxLength(50);
        builder.Property(m => m.ExampleDialogue).HasColumnName("example_dialogue").IsRequired().HasColumnType("jsonb");
        builder.Property(m => m.CommunicationTechniques).HasColumnName("communication_techniques").HasColumnType("jsonb");
        builder.Property(m => m.ProhibitedPhrases).HasColumnName("prohibited_phrases").HasColumnType("jsonb");
        builder.Property(m => m.MandatoryElements).HasColumnName("mandatory_elements").HasColumnType("jsonb");
        builder.Property(m => m.DifficultyLevel).HasColumnName("difficulty_level").HasConversion<short>();
        builder.Property(m => m.DurationMinutes).HasColumnName("duration_minutes");
        builder.Property(m => m.Language).HasColumnName("language").HasMaxLength(10);
        builder.Property(m => m.Tags).HasColumnName("tags");
        builder.Property(m => m.IsActive).HasColumnName("is_active");
        builder.Property(m => m.Version).HasColumnName("version");
        builder.Property(m => m.CreatedById).HasColumnName("created_by");
        builder.Property(m => m.CreatedAt).HasColumnName("created_at");
        builder.Property(m => m.UpdatedAt).HasColumnName("updated_at");

        builder.HasOne(m => m.Category)
            .WithMany(c => c.SpeechModules)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}