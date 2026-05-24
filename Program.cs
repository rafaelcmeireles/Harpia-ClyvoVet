using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ClyvoVetApi.Data;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ===================== SERVICES =====================

// Configuração do Entity Framework Core com Oracle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(
        builder.Configuration.GetConnectionString("OracleConnection"),
        oracleOptions => oracleOptions.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19)
    )
);

// Adiciona os Controllers
builder.Services.AddControllers();

// Configuração do Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ClyvoVet API",
        Version = "v1",
        Description = "API RESTful para o sistema ClyvoVet — plataforma de cuidado contínuo para pets. " +
                      "Desenvolvida como parte do Challenge FIAP 2026 em parceria com a Clyvo Vet.",
        Contact = new OpenApiContact
        {
            Name = "Equipe ClyvoVet - FIAP",
            Email = "contato@clyvovet.com"
        }
    });

    // Habilita XML Comments no Swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// ===================== MIDDLEWARE =====================

// Swagger disponível em todos os ambientes
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "ClyvoVet API v1");
    options.RoutePrefix = string.Empty; // Swagger na raiz (http://localhost:PORTA/)
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();