using Microsoft.EntityFrameworkCore;
using CrewTraining.Infrastructure.Persistence;
using Pgvector;

namespace CrewTraining.Infrastructure.AI;

public class RAGService
{
    private readonly DeepSeekClient _deepSeekClient;
    private readonly AppDbContext _dbContext;

    public RAGService(DeepSeekClient deepSeekClient, AppDbContext dbContext)
    {
        _deepSeekClient = deepSeekClient;
        _dbContext = dbContext;
    }

    /// <summary>
    /// Находит релевантные речевые модули по запросу
    /// </summary>
    public async Task<List<RelevantChunk>> FindRelevantChunksAsync(string query, int topK = 5)
    {
        // Создаем эмбеддинг запроса
        var queryEmbedding = await _deepSeekClient.CreateEmbeddingAsync(query);

        // Поиск через pgvector (косинусное сходство)
        var chunks = await _dbContext.Database
            .SqlQueryRaw<RelevantChunk>(@"
                SELECT 
                    smc.id,
                    smc.content,
                    smc.content_en AS ContentEn,
                    sm.title AS ModuleTitle,
                    1 - (smc.embedding <=> @queryEmbedding::vector) AS similarity
                FROM speech_module_chunks smc
                JOIN speech_modules sm ON smc.module_id = sm.id
                WHERE smc.embedding IS NOT NULL
                ORDER BY smc.embedding <=> @queryEmbedding::vector
                LIMIT @topK",
                new Npgsql.NpgsqlParameter("@queryEmbedding", 
                    new Vector(queryEmbedding)),
                new Npgsql.NpgsqlParameter("@topK", topK))
            .ToListAsync();

        return chunks;
    }

    /// <summary>
    /// Формирует контекст для отправки в DeepSeek
    /// </summary>
    public string BuildContextFromChunks(List<RelevantChunk> chunks)
    {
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