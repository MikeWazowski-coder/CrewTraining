using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CrewTraining.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Npgsql;
using Pgvector;

namespace CrewTraining.Infrastructure.AI;

public class EmbeddingService : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly InferenceSession _session;
    private const int MaxTokens = 256;
    private const int EmbeddingDim = 384; // для all-MiniLM-L6-v2

    public EmbeddingService(AppDbContext dbContext)
    {
        _dbContext = dbContext;

        // Ищем модель в нескольких путях
        var modelPath = FindModelPath();
        if (!File.Exists(modelPath))
            throw new FileNotFoundException($"Модель не найдена: {modelPath}. Скачай её из Hugging Face.");

        _session = new InferenceSession(modelPath);
    }

    private static string FindModelPath()
    {
        var searchPaths = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), "models", "all-MiniLM-L6-v2.onnx"),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "models", "all-MiniLM-L6-v2.onnx"),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", "models", "all-MiniLM-L6-v2.onnx"),
        };

        return searchPaths.FirstOrDefault(File.Exists) ?? searchPaths[0];
    }

    public float[] CreateEmbedding(string text)
    {
        var words = text.ToLower()
            .Split(new[] { ' ', '\n', '\r', '\t', '.', ',', '!', '?', ';', ':', '-', '(', ')', '[', ']' })
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Take(MaxTokens)
            .ToArray();

        var inputIds = new long[MaxTokens];
        var attentionMask = new long[MaxTokens];
        var tokenTypeIds = new long[MaxTokens]; // ← добавили

        for (int i = 0; i < MaxTokens; i++)
        {
            if (i < words.Length)
            {
                inputIds[i] = Math.Abs(words[i].GetHashCode() % 30522);
                attentionMask[i] = 1;
                tokenTypeIds[i] = 0; // ← добавили
            }
            else
            {
                inputIds[i] = 0;
                attentionMask[i] = 0;
                tokenTypeIds[i] = 0; // ← добавили
            }
        }

        var inputs = new List<NamedOnnxValue>
    {
        NamedOnnxValue.CreateFromTensor("input_ids", new DenseTensor<long>(inputIds, new[] { 1, MaxTokens })),
        NamedOnnxValue.CreateFromTensor("attention_mask", new DenseTensor<long>(attentionMask, new[] { 1, MaxTokens })),
        NamedOnnxValue.CreateFromTensor("token_type_ids", new DenseTensor<long>(tokenTypeIds, new[] { 1, MaxTokens })) // ← добавили
    };

        using var results = _session.Run(inputs);
        var outputTensor = results.First().AsTensor<float>();

        var embedding = new float[EmbeddingDim];
        for (int i = 0; i < EmbeddingDim; i++)
            embedding[i] = outputTensor[0, 0, i];

        var norm = Math.Sqrt(embedding.Sum(x => x * x));
        if (norm > 0)
            for (int i = 0; i < embedding.Length; i++)
                embedding[i] /= (float)norm;

        return embedding;
    }

    public async Task CreateChunkAsync(
    Guid moduleId,
    string content,
    string? contentEn = null,
    string chunkType = "phrase_pair")
    {
        var embedding = CreateEmbedding(content);
        var vector = new Vector(embedding);

        await _dbContext.Database.ExecuteSqlRawAsync(
            @"INSERT INTO speech_module_chunks 
          (id, module_id, chunk_type, content, content_en, embedding, created_at)
          VALUES (uuid_generate_v4(), @moduleId, @chunkType, @content, @contentEn, @embedding, NOW())",
            new NpgsqlParameter("@moduleId", moduleId),
            new NpgsqlParameter("@chunkType", chunkType),
            new NpgsqlParameter("@content", content),
            new NpgsqlParameter("@contentEn", contentEn ?? (object)DBNull.Value),
            new NpgsqlParameter("@embedding", vector)
        );
    }

    public void Dispose() => _session?.Dispose();
}