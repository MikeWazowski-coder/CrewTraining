using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class ModuleCategoryConfiguration : IEntityTypeConfiguration<ModuleCategory>
{
    public void Configure(EntityTypeBuilder<ModuleCategory> builder)
    {
        builder.ToTable("module_categories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.Property(c => c.Description)
            .HasColumnName("description");

        builder.Property(c => c.ParentId)
            .HasColumnName("parent_id");

        builder.Property(c => c.Icon)
            .HasMaxLength(50)
            .HasColumnName("icon");

        builder.Property(c => c.SortOrder)
            .HasColumnName("sort_order");

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at");

        // Иерархическая связь
        builder.HasOne(c => c.Parent)
            .WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId);

        // Связь с SpeechModules
        builder.HasMany(c => c.SpeechModules)
            .WithOne(m => m.Category)
            .HasForeignKey(m => m.CategoryId);
    }
}