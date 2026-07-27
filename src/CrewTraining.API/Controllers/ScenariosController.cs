using CrewTraining.Domain.Entities;
using CrewTraining.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScenariosController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public ScenariosController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Создать шаблон сценария
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateScenarioTemplateRequest request)
    {
        var template = new ScenarioTemplate
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            ScenarioContext = System.Text.Json.JsonSerializer.Serialize(request.Context),
            SystemPrompt = request.SystemPrompt,
            DifficultyLevel = request.DifficultyLevel,
            AiTemperature = request.AiTemperature ?? 1.2,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.ScenarioTemplates.Add(template);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTemplate), new { id = template.Id }, template);
    }

    /// <summary>
    /// Получить все шаблоны
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTemplates()
    {
        var templates = await _dbContext.ScenarioTemplates
            .Where(t => t.IsActive)
            .OrderBy(t => t.CreatedAt)
            .Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                t.DifficultyLevel,
                t.CreatedAt
            })
            .ToListAsync();

        return Ok(templates);
    }

    /// <summary>
    /// Получить шаблон по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTemplate(Guid id)
    {
        var template = await _dbContext.ScenarioTemplates
            .FirstOrDefaultAsync(t => t.Id == id);

        if (template == null)
            return NotFound("Шаблон не найден");

        return Ok(template);
    }
}

public class CreateScenarioTemplateRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Dictionary<string, object>? Context { get; set; }
    public string SystemPrompt { get; set; } = string.Empty;
    public Domain.Enums.DifficultyLevel DifficultyLevel { get; set; }
    public double? AiTemperature { get; set; }
}