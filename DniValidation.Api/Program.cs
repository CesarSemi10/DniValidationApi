using DniValidation.Api.Middleware;
using DniValidation.Application.Interfaces;
using DniValidation.Application.Services;
using DniValidation.Infrastructure;
using DniValidation.Infrastructure.Persistence;
using DniValidation.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// HttpClient para la API externa apiperu.dev
builder.Services.AddHttpClient<ExternalDniService>(client =>
{
    var baseUrl = builder.Configuration["ExternalApi:BaseUrl"]!;
    var token = builder.Configuration["ExternalApi:Token"]!;

    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Cache y repositorios
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IDniCacheRepository, DniCacheRepository>();
builder.Services.AddScoped<IDniQueryLogRepository, DniQueryLogRepository>();
builder.Services.AddScoped<ApiClientRepository>();

// Servicios
builder.Services.AddScoped<IDniService>(sp =>
{
    var external = sp.GetRequiredService<ExternalDniService>();
    var cacheRepo = sp.GetRequiredService<IDniCacheRepository>();
    var memoryCache = sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>();
    return new CachedDniService(external, cacheRepo, memoryCache);
});
builder.Services.AddScoped<ILoggingService, LoggingService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DNI Validation API",
        Version = "v1",
        Description = "API para consultar DNI de Perú vía RENIEC"
    });

    options.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Name = "X-API-KEY",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Ingrese su API Key"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ApiKeyMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
