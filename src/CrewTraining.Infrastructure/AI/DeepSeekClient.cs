using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace CrewTraining.Infrastructure.AI;

public class DeepSeekClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public DeepSeekClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["DeepSeek:ApiKey"] 
            ?? throw new InvalidOperationException("DeepSeek API key not configured in appsettings.json");
        
        // Устанавливаем API ключ
        _httpClient.DefaultRequestHeaders.Remove("Authorization");
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
    }

    /// <summary>
    /// Создание эмбеддинга для текста
    /// </summary>
    public async Task<float[]> CreateEmbeddingAsync(string text)
    {
        var request = new
        {
            model = "deepseek-chat",
            input = text,
            encoding_format = "float"
        };

        var response = await _httpClient.PostAsJsonAsync("/v1/embeddings", request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        var embedding = result.GetProperty("data")[0].GetProperty("embedding");
        
        return embedding.EnumerateArray()
            .Select(e => e.GetSingle())
            .ToArray();
    }

    /// <summary>
    /// Чат с DeepSeek (для генерации сценариев и оценки ответов)
    /// </summary>
    public async Task<string> ChatAsync(
        string systemPrompt, 
        string userMessage, 
        double temperature = 1.0, 
        int maxTokens = 2000)
    {
        var request = new
        {
            model = "deepseek-chat",
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userMessage }
            },
            temperature,
            max_tokens = maxTokens
        };

        var response = await _httpClient.PostAsJsonAsync("/v1/chat/completions", request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        return result.GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString()!;
    }
}