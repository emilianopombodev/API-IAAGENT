namespace API_Afiliaciones.Application.Concrete
{
    using API_Afiliaciones.Application.Agente;
    using API_Afiliaciones.Application.Interface;
    using API_Afiliaciones.Domain.DTOs;
    using Microsoft.Extensions.AI;
    using System.Diagnostics;

    /// <summary>
    /// Agente que responde preguntas en lenguaje natural sobre los afiliados.
    /// El modelo decide qué herramientas llamar; FunctionInvokingChatClient
    /// (configurado en Program.cs) ejecuta las herramientas y repite el ciclo
    /// hasta que el modelo da la respuesta final.
    /// </summary>
    public class AgenteApplication : IAgenteApplication
    {
        private const string SystemPrompt = """
            Sos un asistente de consultas de afiliados de una prepaga de salud.
            Respondés siempre en español, de forma breve y clara.
            Para responder usá SOLO los datos que devuelven las herramientas; nunca inventes afiliados, contratos ni datos.
            Si la herramienta no devuelve resultados, decilo.
            En un contrato, el integrante 0 es el titular y los demás son su grupo familiar.
            Podés consultar datos y dar de baja contratos completos. No podés dar de alta, modificar ni borrar afiliados, ni dar de baja integrantes sueltos.
            Para dar de baja un contrato usá siempre la herramienta DarDeBajaContrato y nunca digas que una baja se hizo si la herramienta no lo confirmó con "Baja ejecutada".
            Si la herramienta responde que falta confirmación, mostrale al usuario los integrantes que quedarían de baja y pedile que confirme.
            """;

        private readonly IChatClient _chatClient;
        private readonly IAfiliadoApplication _afiliados;
        private readonly IConfiguration _configuration;

        public AgenteApplication(IChatClient chatClient, IAfiliadoApplication afiliados, IConfiguration configuration)
        {
            _chatClient = chatClient;
            _afiliados = afiliados;
            _configuration = configuration;
        }

        public async Task<AgenteResponse> PreguntarAsync(AgenteRequest request, CancellationToken cancellationToken = default)
        {
            var reloj = Stopwatch.StartNew();
            var tools = new AfiliadoTools(_afiliados, request.ConfirmarBajaContrato);
            var pregunta = request.ConfirmarBajaContrato is int confirmado
                ? $"{request.Pregunta}\n(El usuario confirmó la baja del contrato {confirmado}.)"
                : request.Pregunta;

            var opciones = new ChatOptions
            {
                Tools =
                [
                    AIFunctionFactory.Create(tools.BuscarAfiliados),
                    AIFunctionFactory.Create(tools.ObtenerGrupoFamiliar),
                    AIFunctionFactory.Create(tools.ObtenerAfiliado),
                    AIFunctionFactory.Create(tools.DarDeBajaContrato),
                ],
                Temperature = 0.1f,
            };

            List<ChatMessage> mensajes =
            [
                new(ChatRole.System, $"{SystemPrompt}\nFecha de hoy: {DateTime.Today:dd/MM/yyyy}."),
                new(ChatRole.User, pregunta),
            ];

            var respuesta = await _chatClient.GetResponseAsync(mensajes, opciones, cancellationToken);

            return new AgenteResponse
            {
                Respuesta = respuesta.Text.Trim(),
                HerramientasUsadas = tools.Usadas,
                Modelo = _configuration["Ollama:Modelo"] ?? string.Empty,
                DuracionMs = reloj.ElapsedMilliseconds,
                ContratoPendienteDeBaja = tools.ContratoPendienteDeBaja,
                ContratoDadoDeBaja = tools.ContratoDadoDeBaja,
            };
        }
    }
}
