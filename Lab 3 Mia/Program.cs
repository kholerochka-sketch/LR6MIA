using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Lab_3_Mia.Mapping;
using Lab_3_Mia.Services;
using LR_3.Models;
using LR_3.Repositories;
using LR_3.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Зчитуємо змінні середовища
builder.Configuration.AddEnvironmentVariables();

// 1. ДИНАМІЧНИЙ ПОРТ RAILWAY
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(int.Parse(port));
});

// JSON та конвертери
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));

builder.Services.AddValidatorsFromAssemblyContaining<CarValidator>();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// 2. БЕЗПЕЧНЕ ОТРЕМАЕННЯ ЗМІННИХ МАНГО ТА JWT
var mongoConnectionString = builder.Configuration["MongoConnection:ConnectionString"]
    ?? Environment.GetEnvironmentVariable("MongoConnection__ConnectionString")
    ?? "mongodb+srv://kholerochka_db_user:c1Ucc5YRpia5owGy@cluster0.e5ijkru.mongodb.net/";

var mongoDatabaseName = builder.Configuration["MongoConnection:DatabaseName"]
    ?? Environment.GetEnvironmentVariable("MongoConnection__DatabaseName")
    ?? "Lab3Db";

var secretKey = builder.Configuration["JwtSettings:SecretKey"]
    ?? Environment.GetEnvironmentVariable("JwtSettings__SecretKey")
    ?? "qwertyuiopasdfghjkzxcvbnm123456789";

var issuer = builder.Configuration["JwtSettings:Issuer"]
    ?? Environment.GetEnvironmentVariable("JwtSettings__Issuer")
    ?? "CarRentalApi";

var audience = builder.Configuration["JwtSettings:Audience"]
    ?? Environment.GetEnvironmentVariable("JwtSettings__Audience")
    ?? "CarRentalClient";

// MongoDB
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoConnectionString));
builder.Services.AddScoped<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(mongoDatabaseName));

// Репозиторії та сервіси
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ICarContractRepository, CarContractRepository>();
builder.Services.AddScoped<ICarContractService, CarContractService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<ITokenService, TokenService>();

// JWT конфігурація
builder.Services.Configure<JwtSettings>(options =>
{
    options.SecretKey = secretKey;
    options.Issuer = issuer;
    options.Audience = audience;
    options.AccessTokenExpirationMinutes = 60;
    options.RefreshTokenExpirationDays = 7;
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// Swagger з підтримкою Bearer JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Car Rental API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введіть токен у форматі: Bearer {токен}"
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

// 3. SWAGGER ДЛЯ PRODUCTION
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Car Rental API v1");
    c.RoutePrefix = "swagger";
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }