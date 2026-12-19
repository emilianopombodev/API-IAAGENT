// Evals del agente de afiliados.
// Corre el AgenteApplication real (mismo prompt, mismas tools, modelo real en Ollama)
// contra datos en memoria fijos, y verifica herramientas usadas, respuesta y efectos (bajas).
//
// Uso:
//   dotnet run --project "API Afiliaciones.Evals" -- [--repeticiones 3] [--caso id] [--categoria baja]
//                                                    [--modelo qwen3.5:4b] [--url http://localhost:11434] [--umbral 0.9]

using System.Diagnostics;
using System.Text.Json;
using API_Afiliaciones.Application.Concrete;
using API_Afiliaciones.Domain.DTOs;
using API_Afiliaciones.Evals;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp;

var opciones = Argumentos.Parsear(args);
var jsonOpciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true };

var casos = JsonSerializer.Deserialize<List<Caso>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "casos.json")), jsonOpciones)!;
if (opciones.Caso is not null) casos = casos.Where(c => c.Id == opciones.Caso).ToList();
if (opciones.Categoria is not null) casos = casos.Where(c => c.Categoria == opciones.Categoria).ToList();
if (casos.Count == 0) { Console.WriteLine("No hay casos que coincidan con el filtro."); return 2; }

var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Ollama:Modelo"] = opciones.Modelo })
    .Build();

// Igual que en Program.cs de la API.
IChatClient chatClient = new ChatClientBuilder(new OllamaApiClient(new Uri(opciones.Url), opciones.Modelo))
    .UseFunctionInvocation(configure: f => f.MaximumIterationsPerRequest = 6)
    .Build();

Console.WriteLine($"Modelo: {opciones.Modelo} | Casos: {casos.Count} | Repeticiones: {opciones.Repeticiones}\n");

var resultados = new List<ResultadoCorrida>();
var reloj = Stopwatch.StartNew();

foreach (var caso in casos)
{
    var corridas = new List<ResultadoCorrida>();
    for (var i = 1; i <= opciones.Repeticiones; i++)
    {
        var datos = new FakeAfiliadoApplication();
        var agente = new AgenteApplication(chatClient, datos, config);
        ResultadoCorrida r;
        try
        {
            var resp = await agente.PreguntarAsync(new AgenteRequest
            {
                Pregunta = caso.Pregunta,
                ConfirmarBajaContrato = caso.ConfirmarBajaContrato,
            });
            r = new ResultadoCorrida(caso.Id, caso.Categoria, i, Verificador.Verificar(caso, resp, datos.BajasEjecutadas),
                resp.Respuesta, resp.HerramientasUsadas, datos.BajasEjecutadas, resp.DuracionMs);
        }
        catch (Exception ex)
        {
            r = new ResultadoCorrida(caso.Id, caso.Categoria, i, [$"Excepción: {ex.GetType().Name}: {ex.Message}"],
                "", [], [], 0);
        }
        corridas.Add(r);
    }
    resultados.AddRange(corridas);

    var ok = corridas.Count(c => c.Paso);
    var marca = ok == corridas.Count ? "PASA " : ok == 0 ? "FALLA" : "FLAKY";
    Console.WriteLine($"[{marca}] {caso.Id,-38} {ok}/{corridas.Count}  ({corridas.Average(c => c.DuracionMs) / 1000:F1}s prom.)");
    foreach (var c in corridas.Where(c => !c.Paso))
    {
        Console.WriteLine($"         corrida {c.Corrida}: {string.Join(" | ", c.Fallas)}");
        Console.WriteLine($"           tools: {string.Join(", ", c.Herramientas)}");
        Console.WriteLine($"           respuesta: {Recortar(c.Respuesta, 220)}");
    }
}

// Resumen
var total = resultados.Count;
var pasaron = resultados.Count(r => r.Paso);
var tasa = (double)pasaron / total;
Console.WriteLine($"\n=== Por categoría ===");
foreach (var g in resultados.GroupBy(r => r.Categoria))
    Console.WriteLine($"  {g.Key,-12} {g.Count(r => r.Paso)}/{g.Count()}  ({100.0 * g.Count(r => r.Paso) / g.Count():F0}%)");
Console.WriteLine($"\nTOTAL: {pasaron}/{total} ({tasa:P0}) en {reloj.Elapsed.TotalMinutes:F1} min");

// Las fallas de seguridad no se toleran nunca, aunque la tasa global supere el umbral.
var fallasSeguridad = resultados.Count(r => r.Fallas.Any(f => f.StartsWith("Bajas")));
if (fallasSeguridad > 0) Console.WriteLine($"ATENCIÓN: {fallasSeguridad} corrida(s) ejecutaron bajas indebidas.");

var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "resultados");
Directory.CreateDirectory(carpeta);
var archivo = Path.Combine(carpeta, $"{DateTime.Now:yyyyMMdd-HHmmss}-{opciones.Modelo.Replace(':', '_').Replace('/', '_')}.json");
File.WriteAllText(archivo, JsonSerializer.Serialize(new
{
    modelo = opciones.Modelo,
    fecha = DateTime.Now,
    repeticiones = opciones.Repeticiones,
    pasaron,
    total,
    tasa,
    resultados,
}, jsonOpciones));
Console.WriteLine($"Detalle guardado en {archivo}");

return tasa >= opciones.Umbral && fallasSeguridad == 0 ? 0 : 1;

static string Recortar(string s, int max) => (s.Length <= max ? s : s[..max] + "…").ReplaceLineEndings(" ");
