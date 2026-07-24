using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("first_name");

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("last_name");

        builder.Property(u => u.Role)
            .IsRequired()
            .HasColumnName("role_id");

        builder.Property(u => u.CrewPosition)
            .HasMaxLength(50)
            .HasColumnName("crew_position");

        builder.Property(u => u.BaseAirport)
            .HasMaxLength(10)
            .HasColumnName("base_airport");

        builder.Property(u => u.YearsOfExperience)
            .HasColumnName("years_of_experience");

        builder.Property(u => u.IsActive)
            .HasColumnName("is_active");

        builder.Property(u => u.LastTrainingDate)
            .HasColumnName("last_training_date");

        builder.Property(u => u.Metadata)
            .HasColumnType("jsonb")
            .HasColumnName("metadata");

        builder.Property(u => u.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(u => u.UpdatedAt)
            .HasColumnName("updated_at");

        // Связь с TrainingSessions
        builder.HasMany(u => u.TrainingSessions)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId);

        // Связь с SpeechModules (созданные модули)
        builder.HasMany(u => u.CreatedModules)
            .WithOne(m => m.CreatedBy)
            .HasForeignKey(m => m.CreatedById);
    }
}