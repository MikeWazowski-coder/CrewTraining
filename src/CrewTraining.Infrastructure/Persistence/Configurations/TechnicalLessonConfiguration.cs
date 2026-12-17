using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class TechnicalLessonConfiguration : IEntityTypeConfiguration<TechnicalLesson>
{
    public void Configure(EntityTypeBuilder<TechnicalLesson> builder)
    {
        builder.ToTable("technical_lessons");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
        builder.Property(l => l.Title).HasColumnName("title").IsRequired().HasMaxLength(255);
        builder.Property(l => l.Description).HasColumnName("description");
        builder.Property(l => l.Content).HasColumnName("content");
        builder.Property(l => l.DurationMinutes).HasColumnName("duration_minutes");
        builder.Property(l => l.PassingScore).HasColumnName("passing_score");
        builder.Property(l => l.MaxAttempts).HasColumnName("max_attempts");
        builder.Property(l => l.TargetDepartmentIds).HasColumnName("target_department_ids").HasColumnType("uuid[]");
        builder.Property(l => l.CreatedBy).HasColumnName("created_by");
        builder.Property(l => l.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(l => l.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(l => l.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        builder.HasOne(l => l.Creator)
            .WithMany()
            .HasForeignKey(l => l.CreatedBy);
    }
}
