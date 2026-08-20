using CrewTraining.Infrastructure.AI;
using CrewTraining.Infrastructure.DocumentProcessing;
using CrewTraining.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pgvector.EntityFrameworkCore; 

namespace CrewTraining.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // 1. Регистрируем DbContext
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.UseVector(); // Включаем поддержку pgvector
            }));

        // 2. Регистрируем IAppDbContext (для тестирования)
        services.AddScoped<IAppDbContext>(provider => 
            provider.GetRequiredService<AppDbContext>());

        // 3. Регистрируем HttpClient для DeepSeek API
        services.AddHttpClient<DeepSeekClient>((client) =>
        {
            client.BaseAddress = new Uri(configuration["DeepSeek:BaseUrl"] 
                ?? "https://api.deepseek.com/v1");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.Timeout = TimeSpan.FromSeconds(60);
        });

        // 4. Регистрируем AI сервисы
        services.AddScoped<EmbeddingService>();
        services.AddScoped<RAGService>();

        // 5. Регистрируем сервисы обработки документов
        services.AddScoped<PdfParserService>();

        services.AddScoped<PromptService>();

        return services;
    }
}