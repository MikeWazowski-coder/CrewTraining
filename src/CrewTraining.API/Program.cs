using CrewTraining.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы Infrastructure слоя
builder.Services.AddInfrastructureServices(builder.Configuration);

// Добавляем контроллеры
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Настройка CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWeb", policy =>
    {
        policy.WithOrigins("https://localhost:7213", "https://localhost:7085", "http://localhost:5271")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowWeb");
app.UseAuthorization();
app.MapControllers();

app.Run();
