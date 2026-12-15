using backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Регистрация контроллеров
builder.Services.AddControllers();

// Регистрация Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация сервисов приложения через DI
builder.Services.AddScoped<ITicketService, TicketService>();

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
    Version = "Лабораторная работа 7"
}));

// Проверка работы сервиса через DI
app.MapGet("/service-status", (ITicketService ticketService) =>
    Results.Ok(ticketService.GetServiceStatus()));

app.UseAuthorization();

app.MapControllers();

app.Run();
