using backend.Data;
using backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Подключение PostgreSQL через EF Core
var connectionString = builder.Configuration
    .GetConnectionString("Default");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Регистрация контроллеров
builder.Services.AddControllers();

// Регистрация Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация сервиса заявок
builder.Services.AddScoped<IRepairService, RepairService>();

var app = builder.Build();

// Swagger доступен в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok("Healthy"));

app.MapGet("/info", () => Results.Ok(new
{
    Application = "RepairSystem API",
    Environment = app.Environment.EnvironmentName,
    Version = "Лабораторная работа 10"
}));

app.UseAuthorization();
app.MapControllers();

app.Run();