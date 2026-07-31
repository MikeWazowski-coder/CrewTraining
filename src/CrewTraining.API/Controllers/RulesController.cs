using CrewTraining.Domain.Entities;
using CrewTraining.Infrastructure.AI;
using CrewTraining.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RulesController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly EmbeddingService _embeddingService;

    public RulesController(AppDbContext dbContext, EmbeddingService embeddingService)
    {
        _dbContext = dbContext;
        _embeddingService = embeddingService;
    }

    /// <summary>
    /// Добавить правило как текст
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddRule([FromBody] AddRuleRequest request)
    {
        var rule = new TrainingRule
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Content = request.Content,
            Category = request.Category ?? "general",
            Priority = request.Priority,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.TrainingRules.Add(rule);
        await _dbContext.SaveChangesAsync();

        return Ok(new { rule.Id, rule.Title, contentLength = rule.Content.Length });
    }

    /// <summary>
    /// Получить все правила
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetRules([FromQuery] string? category)
    {
        var query = _dbContext.TrainingRules.Where(r => r.IsActive);
        if (!string.IsNullOrEmpty(category))
            query = query.Where(r => r.Category == category);

        var rules = await query.OrderByDescending(r => r.Priority)
            .Select(r => new { r.Id, r.Title, r.Category, r.Priority })
            .ToListAsync();

        return Ok(rules);
    }

    /// <summary>
    /// Получить правило по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRule(Guid id)
    {
        var rule = await _dbContext.TrainingRules.FirstOrDefaultAsync(r => r.Id == id);
        if (rule == null)
            return NotFound("Правило не найдено");
        return Ok(rule);
    }
}

public class AddRuleRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int Priority { get; set; }
}