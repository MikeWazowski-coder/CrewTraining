using CrewTraining.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace CrewTraining.Infrastructure.AI;

public class RAGService
{
    private readonly EmbeddingService _embeddingService;
    private readonly AppDbContext _dbContext;

    public RAGService(EmbeddingService embeddingService, AppDbContext dbContext)
    {
        _embeddingService = embeddingService;
        _dbContext = dbContext;
    }

    /// <summary>
    /// Гибридный поиск: эмбеддинги + полнотекстовый поиск
    /// </summary>
    public async Task<List<RelevantChunk>> FindRelevantChunksAsync(string query, int topK = 10)
    {
        var queryEmbedding = _embeddingService.CreateEmbedding(query);
        var vector = new Vector(queryEmbedding);

        // Простой поиск по эмбеддингам + текстовый как fallback
        var chunks = await _dbContext.Database
            .SqlQueryRaw<RelevantChunk>(@"
            SELECT 
                smc.id,
                smc.content,
                smc.content_en AS ContentEn,
                sm.title AS ModuleTitle,
                1 - (smc.embedding <=> {0}::vector) AS similarity
            FROM speech_module_chunks smc
            JOIN speech_modules sm ON smc.module_id = sm.id
            WHERE smc.embedding IS NOT NULL
            ORDER BY smc.embedding <=> {0}::vector
            LIMIT {1}",
                vector, topK)
            .ToListAsync();

        // Если эмбеддингов мало — добавляем текстовый поиск
        if (chunks.Count < topK)
        {
            var textChunks = await _dbContext.Database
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

            chunks.AddRange(textChunks);
            chunks = chunks.DistinctBy(c => c.Id).Take(topK).ToList();
        }

        return chunks;
    }

    /// <summary>
    /// Поиск релевантных ПРАВИЛ
    /// </summary>
    public async Task<List<RelevantRule>> FindRelevantRulesAsync(string query, int topK = 5)
    {
        // Пробуем полнотекстовый поиск
        try
        {
            var rules = await _dbContext.Database
                .SqlQueryRaw<RelevantRule>(@"
                SELECT 
                    id, title AS Title, content AS Content,
                    category AS Category,
                    COALESCE(ts_rank(search_vector, plainto_tsquery('russian', {0})), 0.0) AS relevance
                FROM training_rules
                WHERE is_active = true
                  AND (search_vector IS NULL OR search_vector @@ plainto_tsquery('russian', {0}))
                ORDER BY relevance DESC, priority DESC
                LIMIT {1}",
                    query, topK)
                .ToListAsync();

            if (rules.Count > 0) return rules;
        }
        catch { }

        // Fallback: все активные правила по приоритету
        return await _dbContext.Database
            .SqlQueryRaw<RelevantRule>(@"
            SELECT 
                id, title AS Title, content AS Content,
                category AS Category, 1.0 AS relevance
            FROM training_rules
            WHERE is_active = true
            ORDER BY priority DESC
            LIMIT {0}",
                topK)
            .ToListAsync();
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

    public string BuildRulesContext(List<RelevantRule> rules)
    {
        if (rules.Count == 0)
            return string.Empty;

        var context = "ПРИМЕНИМЫЕ ПРАВИЛА АВИАКОМПАНИИ:\n\n";

        foreach (var rule in rules)
        {
            context += $"Правило: {rule.Title}\n{rule.Content}\n\n";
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

public class RelevantRule
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Category { get; set; }
    public double Relevance { get; set; }
}