using backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Регистрация контроллеров
builder.Services.AddControllers();

// Регистрация Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация сервиса заявок.
// Singleton сохраняет список заявок между HTTP-запросами.
builder.Services.AddSingleton<IRepairService, RepairService>();

var app = builder.Build();

// Swagger доступен в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Проверка работоспособности приложения
app.MapGet("/health", () => Results.Ok("Healthy"));

// Информация о приложении
app.MapGet("/info", () => Results.Ok(new
{
    Application = "RepairSystem API",
    Environment = app.Environment.EnvironmentName,
    Version = "Лабораторная работа 8"
}));

app.UseAuthorization();

app.MapControllers();

app.Run();
