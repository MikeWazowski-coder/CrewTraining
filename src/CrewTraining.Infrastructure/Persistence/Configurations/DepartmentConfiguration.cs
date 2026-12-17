using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(d => d.Name).HasColumnName("name").IsRequired().HasMaxLength(100);
        builder.Property(d => d.DepartmentTypeId).HasColumnName("department_type_id");
        builder.Property(d => d.SortOrder).HasColumnName("sort_order");
        builder.Property(d => d.IsActive).HasColumnName("is_active");
        builder.Property(d => d.CreatedAt).HasColumnName("created_at");

        builder.HasOne(d => d.DepartmentType)
            .WithMany(dt => dt.Departments)
            .HasForeignKey(d => d.DepartmentTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}