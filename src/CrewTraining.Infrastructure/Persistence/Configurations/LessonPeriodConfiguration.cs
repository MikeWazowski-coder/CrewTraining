using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class LessonPeriodConfiguration : IEntityTypeConfiguration<LessonPeriod>
{
    public void Configure(EntityTypeBuilder<LessonPeriod> builder)
    {
        builder.ToTable("lesson_periods");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").HasDefaultValueSql("uuid_generate_v4()");
        builder.Property(p => p.LessonId).HasColumnName("lesson_id").IsRequired();
        builder.Property(p => p.PeriodStart).HasColumnName("period_start").IsRequired();
        builder.Property(p => p.PeriodEnd).HasColumnName("period_end").IsRequired();
        builder.Property(p => p.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasOne(p => p.Lesson)
            .WithMany(l => l.Periods)
            .HasForeignKey(p => p.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.LessonId).HasDatabaseName("idx_lesson_periods_lesson");
        builder.HasIndex(p => new { p.PeriodStart, p.PeriodEnd }).HasDatabaseName("idx_lesson_periods_dates");
    }
}
