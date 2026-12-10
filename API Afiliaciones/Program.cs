using API_Afiliaciones.Application.Concrete;
using API_Afiliaciones.Application.Interface;
using API_Afiliaciones.Data.Core;
using API_Afiliaciones.Data.Repository.Concrete;
using API_Afiliaciones.Data.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<PMP_AfiliadosDB>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PMP_Afiliados")));

// Repositorios
builder.Services.AddScoped<IAfiliadoRepository, AfiliadoRepository>();

// Aplicación
builder.Services.AddScoped<IAfiliadoApplication, AfiliadoApplication>();
builder.Services.AddScoped<IAgenteApplication, AgenteApplication>();

// Agente de IA: modelo local con Ollama. Para cambiar de proveedor
// (otro modelo, Claude, etc.) solo hay que reemplazar el IChatClient de acá.
builder.Services
    .AddChatClient(new OllamaApiClient(
        new Uri(builder.Configuration["Ollama:Url"]!),
        builder.Configuration["Ollama:Modelo"]!))
    .UseFunctionInvocation(configure: f => f.MaximumIterationsPerRequest = 6);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "API Afiliaciones v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
