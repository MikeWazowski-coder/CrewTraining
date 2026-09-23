using CrewTraining.Domain.Entities;
using CrewTraining.Infrastructure.AI;
using CrewTraining.Infrastructure.DocumentProcessing;
using CrewTraining.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CrewTraining.API.Controllers;

[Authorize(Roles = "admin,methodologist")]
[ApiController]
[Route("api/[controller]")]
public class ModulesController : ControllerBase
{
    private readonly PdfParserService _pdfParser;
    private readonly EmbeddingService _embeddingService;
    private readonly AppDbContext _dbContext;

    public ModulesController(
        PdfParserService pdfParser,
        EmbeddingService embeddingService,
        AppDbContext dbContext)
    {
        _pdfParser = pdfParser;
        _embeddingService = embeddingService;
        _dbContext = dbContext;
    }

    /// <summary>
    /// Загрузить PDF с речевыми модулями
    /// </summary>
    [HttpPost("upload-pdf")]
    public async Task<IActionResult> UploadPdf(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Файл не выбран");

        if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Поддерживаются только PDF файлы");

        try
        {
            // Сохраняем файл во временную папку
            var tempPath = Path.GetTempFileName();
            await using (var stream = System.IO.File.Create(tempPath))
            {
                await file.CopyToAsync(stream);
            }

            // Парсим PDF
            var modules = _pdfParser.ParsePdf(tempPath);

            // Удаляем временный файл
            System.IO.File.Delete(tempPath);

            // Находим или создаем категорию по умолчанию
            var defaultCategory = await _dbContext.ModuleCategories
                .FirstOrDefaultAsync(c => c.Name == "Общие модули");

            if (defaultCategory == null)
            {
                defaultCategory = new ModuleCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Общие модули",
                    SortOrder = 99,
                    CreatedAt = DateTime.UtcNow
                };
                _dbContext.ModuleCategories.Add(defaultCategory);
                await _dbContext.SaveChangesAsync();
            }

            // Сохраняем модули в БД
            var createdModules = new List<SpeechModule>();

            foreach (var moduleData in modules)
            {
                if (moduleData.Phrases.Count == 0)
                    continue;

                // Создаем модуль
                var module = new SpeechModule
                {
                    Id = Guid.NewGuid(),
                    CategoryId = defaultCategory.Id,
                    Title = moduleData.Title,
                    SituationDescription = moduleData.Title,
                    PassengerType = "general",
                    ExampleDialogue = System.Text.Json.JsonSerializer.Serialize(
                        moduleData.Phrases.Select(p => new
                        {
                            ru = p.Russian,
                            en = p.English,
                            context = p.Context
                        })),
                    DifficultyLevel = Domain.Enums.DifficultyLevel.Medium,
                    Language = "ru",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _dbContext.SpeechModules.Add(module);
                await _dbContext.SaveChangesAsync();

                // Создаем эмбеддинги для каждой фразы
                // Временно отключено — нужно проверить URL эмбеддингов
                // foreach (var phrase in moduleData.Phrases)
                // {
                //     await _embeddingService.CreateChunkAsync(
                //         module.Id,
                //         phrase.Russian,
                //         phrase.English,
                //         "phrase_pair");
                // }

                createdModules.Add(module);
            }

            return Ok(new
            {
                message = $"Загружено {createdModules.Count} модулей",
                modules = createdModules.Select(m => new
                {
                    m.Id,
                    m.Title,
                    phrasesCount = modules
                        .First(d => d.Title == m.Title)
                        .Phrases.Count
                })
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.GetType().Name,
                message = ex.Message,
                stackTrace = ex.StackTrace,
                innerError = ex.InnerException?.Message,
                fullDetails = ex.ToString()
            });
        }
    }

    /// <summary>
    /// Получить список всех речевых модулей
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetModules()
    {
        var modules = await _dbContext.SpeechModules
            .Where(m => m.IsActive)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new
            {
                m.Id,
                m.Title,
                m.DifficultyLevel,
                m.CreatedAt
            })
            .ToListAsync();

        return Ok(modules);
    }

    /// <summary>
    /// Получить модуль по ID с фразами
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetModule(Guid id)
    {
        var module = await _dbContext.SpeechModules
            .FirstOrDefaultAsync(m => m.Id == id);

        if (module == null)
            return NotFound("Модуль не найден");

        return Ok(module);
    }

    [HttpPost("generate-embeddings")]
    public async Task<IActionResult> GenerateEmbeddings()
    {
        var existingChunkModuleIds = await _dbContext.Database
            .SqlQueryRaw<Guid>("SELECT DISTINCT module_id FROM speech_module_chunks")
            .ToListAsync();

        var modules = await _dbContext.SpeechModules
            .Where(m => !existingChunkModuleIds.Contains(m.Id))
            .Take(10)
            .ToListAsync();

        var count = 0;
        foreach (var module in modules)
        {
            await _embeddingService.CreateChunkAsync(
                module.Id,
                module.SituationDescription,
                chunkType: "title");
            count++;
        }

        return Ok(new { created = count });
    }
}