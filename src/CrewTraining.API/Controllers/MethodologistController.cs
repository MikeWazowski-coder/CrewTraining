using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrewTraining.Infrastructure.Persistence;
using CrewTraining.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MethodologistController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public MethodologistController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [Authorize(Roles = "methodologist,admin")]
    [HttpGet("stats")]
    public async Task<IActionResult> GetMethodologistStats([FromQuery] Guid? topicId)
    {
        var crewRoleId = await _dbContext.Roles.Where(r => r.Name == "crew_member").Select(r => r.Id).FirstOrDefaultAsync();
        var instructorRoleId = await _dbContext.Roles.Where(r => r.Name == "instructor").Select(r => r.Id).FirstOrDefaultAsync();

        var departments = await _dbContext.Departments
            .Where(d => d.IsActive && d.DepartmentType != null && (d.DepartmentType.Name == "Эконом класс" || d.DepartmentType.Name == "Бизнес класс"))
            .OrderBy(d => d.SortOrder)
            .Select(d => new
            {
                DepartmentId = d.Id,
                DepartmentName = d.Name,
                DepartmentType = d.DepartmentType != null ? d.DepartmentType.Name : "",
                TotalCrew = _dbContext.Users.Count(u => u.DepartmentId == d.Id && u.RoleId == crewRoleId && u.IsActive),
                TotalInstructors = _dbContext.Users.Count(u => u.DepartmentId == d.Id && u.RoleId == instructorRoleId && u.IsActive)
            })
            .ToListAsync();

        var result = new List<object>();
        foreach (var dept in departments)
        {
            var crewIds = await _dbContext.Users
                .Where(u => u.DepartmentId == dept.DepartmentId && u.RoleId == crewRoleId && u.IsActive)
                .Select(u => u.Id)
                .ToListAsync();

            var trainingsQuery = _dbContext.TrainingSessions
                .Where(s => crewIds.Contains(s.UserId) && s.Status == SessionStatus.Completed && s.Score != null && s.Score > 0);

            if (topicId.HasValue)
                trainingsQuery = trainingsQuery.Where(s => s.TopicId == topicId);

            var trainings = await trainingsQuery.ToListAsync();

            result.Add(new
            {
                dept.DepartmentId,
                dept.DepartmentName,
                dept.DepartmentType,
                dept.TotalCrew,
                dept.TotalInstructors,
                TotalTrainings = trainings.Count,
                AverageScore = trainings.Any() ? Math.Round(trainings.Average(s => s.Score!.Value), 2) : 0,
                BestScore = trainings.Any() ? trainings.Max(s => s.Score!.Value) : 0,
                WorstScore = trainings.Any() ? trainings.Min(s => s.Score!.Value) : 0
            });
        }

        // Все темы
        var topics = await _dbContext.TrainingTopics
            .Where(t => t.IsActive)
            .OrderBy(t => t.SortOrder)
            .Select(t => new { TopicId = t.Id, TopicTitle = t.Title })
            .ToListAsync();

        // Статистика по темам для графика
        var topicStats = new List<object>();
        foreach (var topic in topics)
        {
            var allCrewIds = await _dbContext.Users
                .Where(u => u.RoleId == crewRoleId && u.IsActive)
                .Select(u => u.Id)
                .ToListAsync();

            var topicQuery = _dbContext.TrainingSessions
                .Where(s => allCrewIds.Contains(s.UserId) && s.TopicId == topic.TopicId && s.Status == SessionStatus.Completed && s.Score != null && s.Score > 0);

            var topicTrainings = await topicQuery.ToListAsync();

            topicStats.Add(new
            {
                topic.TopicId,
                topic.TopicTitle,
                Count = topicTrainings.Count,
                AverageScore = topicTrainings.Any() ? Math.Round(topicTrainings.Average(s => s.Score!.Value), 2) : 0
            });
        }

        return Ok(new
        {
            Summary = new
            {
                TotalDepartments = departments.Count,
                TotalCrew = await _dbContext.Users.CountAsync(u => u.RoleId == crewRoleId && u.IsActive),
                TotalInstructors = await _dbContext.Users.CountAsync(u => u.RoleId == instructorRoleId && u.IsActive),
                TotalTrainings = await _dbContext.TrainingSessions.CountAsync(s => s.Status == SessionStatus.Completed && s.Score != null && s.Score > 0),
                AverageScore = await _dbContext.TrainingSessions
                    .Where(s => s.Status == SessionStatus.Completed && s.Score != null && s.Score > 0)
                    .AverageAsync(s => s.Score!.Value) is double avg ? Math.Round(avg, 2) : 0
            },
            Topics = topics,
            Departments = result,
            TopicStats = topicStats
        });
    }
}
