using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class TrainingTopicConfiguration : IEntityTypeConfiguration<TrainingTopic>
{
    public void Configure(EntityTypeBuilder<TrainingTopic> builder)
    {
        builder.ToTable("training_topics");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(t => t.Title).HasColumnName("title").IsRequired().HasMaxLength(255);
        builder.Property(t => t.Description).HasColumnName("description");
        builder.Property(t => t.DifficultyLevel).HasColumnName("difficulty_level").HasConversion<short>();
        builder.Property(t => t.IsActive).HasColumnName("is_active");
        builder.Property(t => t.SortOrder).HasColumnName("sort_order");
        builder.Property(t => t.Prompt).HasColumnName("prompt");
        builder.Property(t => t.CreatedAt).HasColumnName("created_at");
    }
}