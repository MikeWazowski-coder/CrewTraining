using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class DepartmentTypeConfiguration : IEntityTypeConfiguration<DepartmentType>
{
    public void Configure(EntityTypeBuilder<DepartmentType> builder)
    {
        builder.ToTable("department_types");

        builder.HasKey(dt => dt.Id);
        builder.Property(dt => dt.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(dt => dt.Name).HasColumnName("name").IsRequired().HasMaxLength(100);
        builder.Property(dt => dt.Description).HasColumnName("description");
        builder.Property(dt => dt.CreatedAt).HasColumnName("created_at");
    }
}