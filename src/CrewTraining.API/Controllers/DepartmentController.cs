using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrewTraining.Infrastructure.Persistence;
using CrewTraining.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace CrewTraining.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public DepartmentController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [Authorize(Roles = "department_head,department_deputy,methodologist,admin")]
    [HttpGet("stats/{userId}")]
    public async Task<IActionResult> GetDepartmentStats(Guid userId, [FromQuery] Guid? topicId)
    {
        var user = await _dbContext.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.DepartmentId == null)
            return BadRequest(new { message = "Пользователь не привязан к отделению" });

        var deptId = user.DepartmentId.Value;

        var instructorRoleId = await _dbContext.Roles
            .Where(r => r.Name == "instructor")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var crewRoleId = await _dbContext.Roles
            .Where(r => r.Name == "crew_member")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var instructors = await _dbContext.Users
            .Where(u => u.DepartmentId == deptId && u.RoleId == instructorRoleId && u.IsActive)
            .ToListAsync();

        var crewIds = await _dbContext.Users
            .Where(u => u.DepartmentId == deptId && u.RoleId == crewRoleId && u.IsActive)
            .Select(u => u.Id)
            .ToListAsync();

        var allTrainings = await _dbContext.TrainingSessions
            .Where(s => crewIds.Contains(s.UserId))
            .CountAsync();

        var trainingsForScore = _dbContext.TrainingSessions
            .Where(s => crewIds.Contains(s.UserId) && s.Status == SessionStatus.Completed && s.Score != null && s.Score > 0);

        if (topicId.HasValue)
            trainingsForScore = trainingsForScore.Where(s => s.TopicId == topicId);

        var trainings = await trainingsForScore.ToListAsync();
        var averageScore = trainings.Any() ? Math.Round(trainings.Average(s => s.Score!.Value), 2) : 0;

        // Все активные темы (без фильтра Count > 0)
        var topics = await _dbContext.TrainingTopics
            .Where(t => t.IsActive)
            .OrderBy(t => t.SortOrder)
            .Select(t => new
            {
                TopicId = t.Id,
                TopicTitle = t.Title
            })
            .ToListAsync();

        var instructorStats = new List<object>();
        foreach (var instr in instructors)
        {
            var instrCrewIds = await _dbContext.Users
                .Where(u => u.InstructorId == instr.Id && u.IsActive)
                .Select(u => u.Id)
                .ToListAsync();

            var instrTrainingsQuery = _dbContext.TrainingSessions
                .Where(s => instrCrewIds.Contains(s.UserId) && s.Status == SessionStatus.Completed && s.Score != null && s.Score > 0);

            if (topicId.HasValue)
                instrTrainingsQuery = instrTrainingsQuery.Where(s => s.TopicId == topicId);

            var instrTrainings = await instrTrainingsQuery.ToListAsync();

            instructorStats.Add(new
            {
                Id = instr.Id,
                Login = instr.Login,
                FirstName = instr.FirstName,
                LastName = instr.LastName,
                CrewCount = instrCrewIds.Count,
                TotalTrainings = instrTrainings.Count,
                AverageScore = instrTrainings.Any() ? Math.Round(instrTrainings.Average(s => s.Score!.Value), 2) : 0,
                BestScore = instrTrainings.Any() ? instrTrainings.Max(s => s.Score!.Value) : 0,
                WorstScore = instrTrainings.Any() ? instrTrainings.Min(s => s.Score!.Value) : 0
            });
        }

        return Ok(new
        {
            TotalCrew = crewIds.Count,
            TotalInstructors = instructors.Count,
            TotalTrainings = allTrainings,
            AverageScore = averageScore,
            Topics = topics,
            Instructors = instructorStats
        });
    }

    [Authorize(Roles = "department_head,department_deputy,methodologist,admin")]
    [HttpGet("crew/{instructorId}")]
    public async Task<IActionResult> GetCrewByInstructor(Guid instructorId, [FromQuery] Guid? topicId)
    {
        var crew = await _dbContext.Users
            .Where(u => u.InstructorId == instructorId && u.IsActive)
            .ToListAsync();

        var result = new List<object>();
        foreach (var c in crew)
        {
            var query = _dbContext.TrainingSessions
                .Where(s => s.UserId == c.Id && s.Status == SessionStatus.Completed && s.Score != null && s.Score > 0);

            if (topicId.HasValue)
                query = query.Where(s => s.TopicId == topicId);

            var trainings = await query.ToListAsync();

            result.Add(new
            {
                Id = c.Id,
                Login = c.Login,
                FirstName = c.FirstName,
                LastName = c.LastName,
                TotalTrainings = trainings.Count,
                AverageScore = trainings.Any() ? Math.Round(trainings.Average(s => s.Score!.Value), 2) : 0
            });
        }

        return Ok(result);
    }
}