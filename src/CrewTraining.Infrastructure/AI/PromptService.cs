using CrewTraining.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrewTraining.Infrastructure.AI;

public class PromptService
{
    private readonly AppDbContext _dbContext;

    public PromptService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> GetPromptAsync(string name, Dictionary<string, string>? variables = null)
    {
        var prompt = await _dbContext.Prompts
            .FirstOrDefaultAsync(p => p.Name == name && p.IsActive);

        if (prompt == null)
            return string.Empty;

        var text = prompt.SystemPrompt;

        if (variables != null)
        {
            foreach (var (key, value) in variables)
            {
                text = text.Replace("{" + key + "}", value);
            }
        }

        return text;
    }
}
