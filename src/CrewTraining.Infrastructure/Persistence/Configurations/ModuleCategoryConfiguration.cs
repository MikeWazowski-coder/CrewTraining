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
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(c => c.Name).HasColumnName("name").IsRequired().HasMaxLength(100);
        builder.Property(c => c.Description).HasColumnName("description");
        builder.Property(c => c.ParentId).HasColumnName("parent_id");
        builder.Property(c => c.Icon).HasColumnName("icon").HasMaxLength(50);
        builder.Property(c => c.SortOrder).HasColumnName("sort_order");
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");

        builder.HasOne(c => c.Parent)
            .WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId);

        builder.HasMany(c => c.SpeechModules)
            .WithOne(m => m.Category)
            .HasForeignKey(m => m.CategoryId);
    }
}