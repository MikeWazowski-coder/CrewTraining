using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class TrainingRuleConfiguration : IEntityTypeConfiguration<TrainingRule>
{
    public void Configure(EntityTypeBuilder<TrainingRule> builder)
    {
        builder.ToTable("training_rules");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(r => r.Title).HasColumnName("title").IsRequired().HasMaxLength(255);
        builder.Property(r => r.Content).HasColumnName("content").IsRequired();
        builder.Property(r => r.Category).HasColumnName("category").HasMaxLength(100);
        builder.Property(r => r.Priority).HasColumnName("priority");
        builder.Property(r => r.IsActive).HasColumnName("is_active");
        builder.Property(r => r.CreatedAt).HasColumnName("created_at");
        builder.Property(r => r.UpdatedAt).HasColumnName("updated_at");
    }
}