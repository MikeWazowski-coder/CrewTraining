using CrewTraining.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewTraining.Infrastructure.Persistence.Configurations;

public class ScenarioTemplateConfiguration : IEntityTypeConfiguration<ScenarioTemplate>
{
    public void Configure(EntityTypeBuilder<ScenarioTemplate> builder)
    {
        builder.ToTable("scenario_templates");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(t => t.Title).HasColumnName("title").IsRequired().HasMaxLength(255);
        builder.Property(t => t.Description).HasColumnName("description");
        builder.Property(t => t.ScenarioContext).HasColumnName("scenario_context").IsRequired().HasColumnType("jsonb");
        builder.Property(t => t.VariationParameters).HasColumnName("variation_parameters").IsRequired().HasColumnType("jsonb");
        builder.Property(t => t.SystemPrompt).HasColumnName("system_prompt").IsRequired();
        builder.Property(t => t.AiTemperature).HasColumnName("ai_temperature");
        builder.Property(t => t.AiTopP).HasColumnName("ai_top_p");
        builder.Property(t => t.AiFrequencyPenalty).HasColumnName("ai_frequency_penalty");
        builder.Property(t => t.AiPresencePenalty).HasColumnName("ai_presence_penalty");
        builder.Property(t => t.DifficultyLevel).HasColumnName("difficulty_level").HasConversion<short>();
        builder.Property(t => t.EstimatedTime).HasColumnName("estimated_time");
        builder.Property(t => t.PassingScore).HasColumnName("passing_score").HasConversion<short>();
        builder.Property(t => t.RequiredModules).HasColumnName("required_modules").HasColumnType("uuid[]");
        builder.Property(t => t.IsActive).HasColumnName("is_active");
        builder.Property(t => t.CreatedAt).HasColumnName("created_at");
    }
}