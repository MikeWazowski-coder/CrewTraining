using CrewTraining.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrewTraining.Infrastructure.AI;

public class RAGService
{
    private readonly AppDbContext _dbContext;

    public RAGService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Находит релевантные речевые модули через полнотекстовый поиск
    /// </summary>
    public async Task<List<RelevantChunk>> FindRelevantChunksAsync(string query, int topK = 5)
    {
        var chunks = await _dbContext.Database
            .SqlQueryRaw<RelevantChunk>(@"
                SELECT 
                    smc.id,
                    smc.content,
                    smc.content_en AS ContentEn,
                    sm.title AS ModuleTitle,
                    ts_rank(smc.search_vector, plainto_tsquery('russian', {0})) AS similarity
                FROM speech_module_chunks smc
                JOIN speech_modules sm ON smc.module_id = sm.id
                WHERE smc.search_vector @@ plainto_tsquery('russian', {0})
                ORDER BY similarity DESC
                LIMIT {1}",
                query, topK)
            .ToListAsync();

        return chunks;
    }

    public string BuildContextFromChunks(List<RelevantChunk> chunks)
    {
        if (chunks.Count == 0)
            return string.Empty;

        var context = "РЕЛЕВАНТНЫЕ РЕЧЕВЫЕ МОДУЛИ КОМПАНИИ:\n\n";
        
        foreach (var chunk in chunks)
        {
            context += $"Модуль: {chunk.ModuleTitle}\n";
            context += $"RU: {chunk.Content}\n";
            if (!string.IsNullOrEmpty(chunk.ContentEn))
                context += $"EN: {chunk.ContentEn}\n";
            context += "\n";
        }

        return context;
    }
}

public class RelevantChunk
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? ContentEn { get; set; }
    public string ModuleTitle { get; set; } = string.Empty;
    public double Similarity { get; set; }
}