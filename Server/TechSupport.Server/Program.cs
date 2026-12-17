using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TechSupport.Server.Data;
using TechSupport.Server.Services;
using TechSupport.Server.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Настройка JWT для локальной разработки
if (builder.Environment.IsDevelopment())
{
    builder.Configuration["Jwt:Key"] ??=
        "TechSupport_Development_Only_Key_2026";

    builder.Configuration["Jwt:Issuer"] ??= "TechSupport";
    builder.Configuration["Jwt:Audience"] ??= "TechSupport.Client";
    builder.Configuration["Jwt:ExpiresMinutes"] ??= "120";
}

// Подключение к базе данных
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

// Подключение контроллеров
builder.Services.AddControllers();

// Подключение к внешней системе учёта оборудования
builder.Services.AddHttpClient("Equipment")
    .ConfigurePrimaryHttpMessageHandler(() =>
        new HttpClientHandler
        {
            AllowAutoRedirect = false
        });

// Подключение сервиса JWT
builder.Services.AddScoped<JwtService>();

// Подключение сервиса GigaChat
builder.Services.AddScoped<GigaChatService>();

// Регистрация сервиса учёта оборудования
builder.Services.AddScoped<EquipmentService>();

// Настройка аутентификации
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme
).AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!
                )
            )
        };
});

builder.Services.AddAuthorization();

// Настройка Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Введите JWT-токен"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

var app = builder.Build();

// Логирование запуска сервера
app.Lifetime.ApplicationStarted.Register(() =>
{
    ServerLogger.Info("Сервер TechSupport успешно запущен");
});

// Логирование начала остановки сервера
app.Lifetime.ApplicationStopping.Register(() =>
{
    ServerLogger.Info("Выполняется остановка сервера TechSupport");
});

// Логирование завершения работы сервера
app.Lifetime.ApplicationStopped.Register(() =>
{
    ServerLogger.Info("Сервер TechSupport остановлен");
});

// Подключение логирования HTTP-запросов
app.UseMiddleware<LoggingMiddleware>();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();