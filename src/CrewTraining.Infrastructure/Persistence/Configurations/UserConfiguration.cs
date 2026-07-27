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
        builder.Property(u => u.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(u => u.Email).HasColumnName("email").IsRequired().HasMaxLength(255);
        builder.Property(u => u.PasswordHash).HasColumnName("password_hash").IsRequired().HasMaxLength(255);
        builder.Property(u => u.FirstName).HasColumnName("first_name").IsRequired().HasMaxLength(100);
        builder.Property(u => u.LastName).HasColumnName("last_name").IsRequired().HasMaxLength(100);
        builder.Property(u => u.Role).HasColumnName("role_id").IsRequired();
        builder.Property(u => u.CrewPosition).HasColumnName("crew_position").HasMaxLength(50);
        builder.Property(u => u.BaseAirport).HasColumnName("base_airport").HasMaxLength(10);
        builder.Property(u => u.YearsOfExperience).HasColumnName("years_of_experience");
        builder.Property(u => u.IsActive).HasColumnName("is_active");
        builder.Property(u => u.LastTrainingDate).HasColumnName("last_training_date");
        builder.Property(u => u.Metadata).HasColumnName("metadata").HasColumnType("jsonb");
        builder.Property(u => u.CreatedAt).HasColumnName("created_at");
        builder.Property(u => u.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(u => u.Email).IsUnique();
        
        builder.HasMany(u => u.TrainingSessions)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId);
    }
}