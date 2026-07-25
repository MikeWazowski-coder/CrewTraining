using CrewTraining.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace CrewTraining.Infrastructure.AI;

public class EmbeddingService
{
    private readonly DeepSeekClient _deepSeekClient;
    private readonly AppDbContext _dbContext;

    public EmbeddingService(DeepSeekClient deepSeekClient, AppDbContext dbContext)
    {
        _deepSeekClient = deepSeekClient;
        _dbContext = dbContext;
    }

    /// <summary>
    /// Создает эмбеддинг и сохраняет чанк в БД
    /// </summary>
    public async Task<Guid> CreateChunkAsync(
        Guid moduleId, 
        string content, 
        string? contentEn = null,
        string chunkType = "phrase_pair")
    {
        var embedding = await _deepSeekClient.CreateEmbeddingAsync(content);

        // Сохраняем в БД через SQL (т.к. у нас пока нет DbSet для chunks)
        await _dbContext.Database.ExecuteSqlRawAsync(
            @"INSERT INTO speech_module_chunks 
              (module_id, chunk_type, content, content_en, embedding, created_at)
              VALUES (@moduleId, @chunkType, @content, @contentEn, @embedding, NOW())",
            new Npgsql.NpgsqlParameter("@moduleId", moduleId),
            new Npgsql.NpgsqlParameter("@chunkType", chunkType),
            new Npgsql.NpgsqlParameter("@content", content),
            new Npgsql.NpgsqlParameter("@contentEn", contentEn ?? (object)DBNull.Value),
            new Npgsql.NpgsqlParameter("@embedding", new Vector(embedding))
        );

        // Возвращаем ID созданного чанка
        var result = await _dbContext.Database
            .SqlQueryRaw<Guid>(
                "SELECT id FROM speech_module_chunks ORDER BY created_at DESC LIMIT 1")
            .FirstOrDefaultAsync();

        return result;
    }
}