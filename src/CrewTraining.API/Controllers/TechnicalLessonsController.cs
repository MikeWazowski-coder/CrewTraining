using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrewTraining.Domain.Entities;
using CrewTraining.Infrastructure.Persistence;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TechnicalLessonsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TechnicalLessonsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET: api/technicallessons
    [Authorize(Roles = "methodologist,admin,instructor,department_head,department_deputy")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool? onlyActive = null)
    {
        var query = _dbContext.TechnicalLessons
            .Include(l => l.Periods)
            .Include(l => l.Questions)
                .ThenInclude(q => q.Options)
            .AsQueryable();

        if (onlyActive == true)
            query = query.Where(l => l.IsActive);

        var lessons = await query
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new
            {
                l.Id,
                l.Title,
                l.Description,
                l.DurationMinutes,
                l.PassingScore,
                l.MaxAttempts,
                l.TargetDepartmentIds,
                l.IsActive,
                l.CreatedAt,
                l.UpdatedAt,
                Periods = l.Periods.OrderBy(p => p.PeriodStart).Select(p => new
                {
                    p.Id,
                    p.PeriodStart,
                    p.PeriodEnd,
                    p.IsActive
                }),
                QuestionsCount = l.Questions.Count,
                Questions = l.Questions.OrderBy(q => q.OrderIndex).Select(q => new
                {
                    q.Id,
                    q.Question,
                    q.QuestionType,
                    q.OrderIndex,
                    q.Points,
                    Options = q.Options.OrderBy(o => o.OrderIndex).Select(o => new
                    {
                        o.Id,
                        o.OptionText,
                        o.IsCorrect,
                        o.OrderIndex
                    })
                })
            })
            .ToListAsync();

        return Ok(lessons);
    }

    // GET: api/technicallessons/{id}
    [Authorize(Roles = "methodologist,admin,instructor,department_head,department_deputy")]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var lesson = await _dbContext.TechnicalLessons
            .Include(l => l.Periods)
            .Include(l => l.Questions)
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        return Ok(new
        {
            lesson.Id,
            lesson.Title,
            lesson.Description,
            lesson.Content,
            lesson.DurationMinutes,
            lesson.PassingScore,
            lesson.MaxAttempts,
            lesson.TargetDepartmentIds,
            lesson.IsActive,
            lesson.CreatedAt,
            lesson.UpdatedAt,
            Periods = lesson.Periods.OrderBy(p => p.PeriodStart).Select(p => new
            {
                p.Id,
                p.PeriodStart,
                p.PeriodEnd,
                p.IsActive
            }),
            Questions = lesson.Questions.OrderBy(q => q.OrderIndex).Select(q => new
            {
                q.Id,
                q.Question,
                q.QuestionType,
                q.OrderIndex,
                q.Points,
                Options = q.Options.OrderBy(o => o.OrderIndex).Select(o => new
                {
                    o.Id,
                    o.OptionText,
                    o.IsCorrect,
                    o.OrderIndex
                })
            })
        });
    }

    // POST: api/technicallessons
    [Authorize(Roles = "methodologist,admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTechnicalLessonRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { message = "Название обязательно" });

        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var lesson = new TechnicalLesson
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Content = request.Content,
            DurationMinutes = request.DurationMinutes,
            PassingScore = request.PassingScore ?? 70,
            MaxAttempts = request.MaxAttempts ?? 3,
            TargetDepartmentIds = request.TargetDepartmentIds ?? Array.Empty<Guid>(),
            CreatedBy = userId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        if (request.Periods != null)
        {
            foreach (var p in request.Periods)
            {
                lesson.Periods.Add(new LessonPeriod
                {
                    Id = Guid.NewGuid(),
                    LessonId = lesson.Id,
                    PeriodStart = p.PeriodStart,
                    PeriodEnd = p.PeriodEnd,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        if (request.Questions != null)
        {
            var order = 0;
            foreach (var q in request.Questions)
            {
                var question = new LessonQuestion
                {
                    Id = Guid.NewGuid(),
                    LessonId = lesson.Id,
                    Question = q.Question,
                    QuestionType = q.QuestionType ?? "single",
                    OrderIndex = q.OrderIndex ?? order,
                    Points = q.Points ?? 1,
                    CreatedAt = DateTime.UtcNow
                };

                var optOrder = 0;
                foreach (var o in q.Options ?? new List<QuestionOptionRequest>())
                {
                    question.Options.Add(new LessonQuestionOption
                    {
                        Id = Guid.NewGuid(),
                        QuestionId = question.Id,
                        OptionText = o.OptionText,
                        IsCorrect = o.IsCorrect,
                        OrderIndex = o.OrderIndex ?? optOrder
                    });
                    optOrder++;
                }

                lesson.Questions.Add(question);
                order++;
            }
        }

        _dbContext.TechnicalLessons.Add(lesson);
        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Занятие создано",
            id = lesson.Id
        });
    }

    // PUT: api/technicallessons/{id}
    [Authorize(Roles = "methodologist,admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTechnicalLessonRequest request)
    {
        var lesson = await _dbContext.TechnicalLessons
            .Include(l => l.Periods)
            .Include(l => l.Questions)
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        if (!string.IsNullOrWhiteSpace(request.Title))
            lesson.Title = request.Title;
        if (request.Description != null)
            lesson.Description = request.Description;
        if (request.Content != null)
            lesson.Content = request.Content;
        if (request.DurationMinutes.HasValue)
            lesson.DurationMinutes = request.DurationMinutes;
        if (request.PassingScore.HasValue)
            lesson.PassingScore = request.PassingScore.Value;
        if (request.MaxAttempts.HasValue)
            lesson.MaxAttempts = request.MaxAttempts.Value;
        if (request.TargetDepartmentIds != null)
            lesson.TargetDepartmentIds = request.TargetDepartmentIds;
        if (request.IsActive.HasValue)
            lesson.IsActive = request.IsActive.Value;

        lesson.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Занятие обновлено" });
    }

    // DELETE: api/technicallessons/{id}
    [Authorize(Roles = "methodologist,admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var lesson = await _dbContext.TechnicalLessons
            .Include(l => l.Schedules)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        if (lesson.Schedules.Any())
        {
            lesson.IsActive = false;
            lesson.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return Ok(new { message = "Занятие архивировано (есть расписания)" });
        }

        _dbContext.TechnicalLessons.Remove(lesson);
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Занятие удалено" });
    }

    // ==================== ПЕРИОДЫ ====================

    // POST: api/technicallessons/{id}/periods
    [Authorize(Roles = "methodologist,admin")]
    [HttpPost("{id:guid}/periods")]
    public async Task<IActionResult> AddPeriod(Guid id, [FromBody] PeriodRequest request)
    {
        var lesson = await _dbContext.TechnicalLessons.FindAsync(id);
        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        if (request.PeriodEnd < request.PeriodStart)
            return BadRequest(new { message = "Дата окончания должна быть позже даты начала" });

        var period = new LessonPeriod
        {
            Id = Guid.NewGuid(),
            LessonId = id,
            PeriodStart = request.PeriodStart,
            PeriodEnd = request.PeriodEnd,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.LessonPeriods.Add(period);
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Период добавлен", id = period.Id });
    }

    // PUT: api/technicallessons/{id}/periods/{periodId}
    [Authorize(Roles = "methodologist,admin")]
    [HttpPut("{id:guid}/periods/{periodId:guid}")]
    public async Task<IActionResult> UpdatePeriod(Guid id, Guid periodId, [FromBody] PeriodRequest request)
    {
        var period = await _dbContext.LessonPeriods
            .FirstOrDefaultAsync(p => p.Id == periodId && p.LessonId == id);

        if (period == null)
            return NotFound(new { message = "Период не найден" });

        if (request.PeriodEnd < request.PeriodStart)
            return BadRequest(new { message = "Дата окончания должна быть позже даты начала" });

        period.PeriodStart = request.PeriodStart;
        period.PeriodEnd = request.PeriodEnd;
        if (request.IsActive.HasValue)
            period.IsActive = request.IsActive.Value;

        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Период обновлён" });
    }

    // DELETE: api/technicallessons/{id}/periods/{periodId}
    [Authorize(Roles = "methodologist,admin")]
    [HttpDelete("{id:guid}/periods/{periodId:guid}")]
    public async Task<IActionResult> DeletePeriod(Guid id, Guid periodId)
    {
        var period = await _dbContext.LessonPeriods
            .FirstOrDefaultAsync(p => p.Id == periodId && p.LessonId == id);

        if (period == null)
            return NotFound(new { message = "Период не найден" });

        _dbContext.LessonPeriods.Remove(period);
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Период удалён" });
    }

    // ==================== ВОПРОСЫ ====================

    // POST: api/technicallessons/{id}/questions
    [Authorize(Roles = "methodologist,admin")]
    [HttpPost("{id:guid}/questions")]
    public async Task<IActionResult> AddQuestion(Guid id, [FromBody] QuestionRequest request)
    {
        var lesson = await _dbContext.TechnicalLessons.FindAsync(id);
        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest(new { message = "Текст вопроса обязателен" });

        if (request.Options == null || request.Options.Count < 2)
            return BadRequest(new { message = "Нужно минимум 2 варианта ответа" });

        if (!request.Options.Any(o => o.IsCorrect))
            return BadRequest(new { message = "Должен быть минимум один правильный вариант" });

        var question = new LessonQuestion
        {
            Id = Guid.NewGuid(),
            LessonId = id,
            Question = request.Question,
            QuestionType = request.QuestionType ?? "single",
            OrderIndex = request.OrderIndex ?? 0,
            Points = request.Points ?? 1,
            CreatedAt = DateTime.UtcNow
        };

        var optOrder = 0;
        foreach (var o in request.Options)
        {
            question.Options.Add(new LessonQuestionOption
            {
                Id = Guid.NewGuid(),
                QuestionId = question.Id,
                OptionText = o.OptionText,
                IsCorrect = o.IsCorrect,
                OrderIndex = o.OrderIndex ?? optOrder
            });
            optOrder++;
        }

        _dbContext.LessonQuestions.Add(question);
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Вопрос добавлен", id = question.Id });
    }

    // PUT: api/technicallessons/{id}/questions/{questionId}
    [Authorize(Roles = "methodologist,admin")]
    [HttpPut("{id:guid}/questions/{questionId:guid}")]
    public async Task<IActionResult> UpdateQuestion(Guid id, Guid questionId, [FromBody] QuestionRequest request)
    {
        var question = await _dbContext.LessonQuestions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == questionId && q.LessonId == id);

        if (question == null)
            return NotFound(new { message = "Вопрос не найден" });

        if (!string.IsNullOrWhiteSpace(request.Question))
            question.Question = request.Question;
        if (request.QuestionType != null)
            question.QuestionType = request.QuestionType;
        if (request.OrderIndex.HasValue)
            question.OrderIndex = request.OrderIndex.Value;
        if (request.Points.HasValue)
            question.Points = request.Points.Value;

        if (request.Options != null && request.Options.Count >= 2)
        {
            if (!request.Options.Any(o => o.IsCorrect))
                return BadRequest(new { message = "Должен быть минимум один правильный вариант" });

            var incomingIds = request.Options
                .Where(o => o.Id.HasValue)
                .Select(o => o.Id!.Value)
                .ToHashSet();

            // Удаляем отсутствующие — явно через RemoveRange
            var toRemove = question.Options
                .Where(o => !incomingIds.Contains(o.Id))
                .ToList();

            if (toRemove.Any())
                _dbContext.LessonQuestionOptions.RemoveRange(toRemove);

            // Обновляем существующие / добавляем новые — через DbSet
            var optOrder = 0;
            foreach (var o in request.Options)
            {
                if (o.Id.HasValue)
                {
                    var existing = question.Options.FirstOrDefault(x => x.Id == o.Id.Value);
                    if (existing != null)
                    {
                        existing.OptionText = o.OptionText;
                        existing.IsCorrect = o.IsCorrect;
                        existing.OrderIndex = o.OrderIndex ?? optOrder;
                        optOrder++;
                        continue;
                    }
                }

                _dbContext.LessonQuestionOptions.Add(new LessonQuestionOption
                {
                    Id = Guid.NewGuid(),
                    QuestionId = question.Id,
                    OptionText = o.OptionText,
                    IsCorrect = o.IsCorrect,
                    OrderIndex = o.OrderIndex ?? optOrder
                });
                optOrder++;
            }
        }

        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Вопрос обновлён" });
    }

    // DELETE: api/technicallessons/{id}/questions/{questionId}
    [Authorize(Roles = "methodologist,admin")]
    [HttpDelete("{id:guid}/questions/{questionId:guid}")]
    public async Task<IActionResult> DeleteQuestion(Guid id, Guid questionId)
    {
        var question = await _dbContext.LessonQuestions
            .FirstOrDefaultAsync(q => q.Id == questionId && q.LessonId == id);

        if (question == null)
            return NotFound(new { message = "Вопрос не найден" });

        _dbContext.LessonQuestions.Remove(question);
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Вопрос удалён" });
    }
}

// ==================== DTO ====================

public class CreateTechnicalLessonRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Content { get; set; }
    public int? DurationMinutes { get; set; }
    public short? PassingScore { get; set; }
    public short? MaxAttempts { get; set; }
    public Guid[]? TargetDepartmentIds { get; set; }
    public List<PeriodRequest>? Periods { get; set; }
    public List<QuestionRequest>? Questions { get; set; }
}

public class UpdateTechnicalLessonRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Content { get; set; }
    public int? DurationMinutes { get; set; }
    public short? PassingScore { get; set; }
    public short? MaxAttempts { get; set; }
    public Guid[]? TargetDepartmentIds { get; set; }
    public bool? IsActive { get; set; }
}

public class PeriodRequest
{
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public bool? IsActive { get; set; }
}

public class QuestionRequest
{
    public string Question { get; set; } = string.Empty;
    public string? QuestionType { get; set; }
    public int? OrderIndex { get; set; }
    public short? Points { get; set; }
    public List<QuestionOptionRequest>? Options { get; set; }
}

public class QuestionOptionRequest
{
    public Guid? Id { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int? OrderIndex { get; set; }
}