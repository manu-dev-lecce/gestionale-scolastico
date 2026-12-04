using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProgettoAPI.BL.Services;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.DL.Data;
using ProgettoAPI.DL.Repositories;
using ProgettoAPI.DL.Repositories.IRepositories;
using ProgettoAPI.Infrastructure;
using ProgettoAPI.Models.Configurations;
using System.Reflection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ScuolaContext>(options =>
{
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            "ConnectionStrings:DefaultConnection non è configurata.");
    }

    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

var jwtSection = builder.Configuration.GetSection("JwtConfiguration");
var jwtConfiguration = jwtSection.Get<JwtConfiguration>();
builder.Services.Configure<JwtConfiguration>(jwtSection);
builder.Services.Configure<List<DemoAuthUser>>(builder.Configuration.GetSection("DemoAuthUsers"));

builder.Services
    .AddAuthentication(auth =>
    {
        auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtConfiguration?.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtConfiguration?.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = TryCreateSigningKey(jwtConfiguration?.Key),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

// Services
builder.Services.AddScoped<IAulaService, AulaService>();
builder.Services.AddScoped<IDocenteService, DocenteService>();
builder.Services.AddScoped<IStudenteService, StudenteService>();
builder.Services.AddScoped<ILoginService, LoginService>();

// Repositories
builder.Services.AddScoped<IAulaRepository, AulaRepository>();
builder.Services.AddScoped<IDocenteRepository, DocenteRepository>();
builder.Services.AddScoped<IStudenteRepository, StudenteRepository>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Scuola .NET API",
        Version = "v1",
        Description = "REST API multi-layer per la gestione di Aule, Docenti e Studenti con autenticazione JWT."
    });

    var securitySchema = new OpenApiSecurityScheme
    {
        Description = "Inserisci il token JWT ottenuto da POST /api/Login (senza prefisso 'Bearer ').",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    c.AddSecurityDefinition("Bearer", securitySchema);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securitySchema, Array.Empty<string>() }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

app.UseExceptionHandler();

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

static SecurityKey? TryCreateSigningKey(string? base64Key)
{
    if (string.IsNullOrWhiteSpace(base64Key))
    {
        return null;
    }

    try
    {
        var keyBytes = Convert.FromBase64String(base64Key);
        return keyBytes.Length >= 32 ? new SymmetricSecurityKey(keyBytes) : null;
    }
    catch (FormatException)
    {
        return null;
    }
}

public partial class Program { }
