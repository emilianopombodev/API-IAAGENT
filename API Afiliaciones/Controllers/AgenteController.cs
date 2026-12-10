namespace API_Afiliaciones.Controllers
{
    using API_Afiliaciones.Application.Interface;
    using API_Afiliaciones.Domain.DTOs;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Agente de IA (modelo local vía Ollama) que responde preguntas sobre afiliados.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AgenteController : ControllerBase
    {
        private readonly IAgenteApplication _agente;
        private readonly ILogger<AgenteController> _logger;

        public AgenteController(IAgenteApplication agente, ILogger<AgenteController> logger)
        {
            _agente = agente;
            _logger = logger;
        }

        /// <summary>
        /// Hace una pregunta en lenguaje natural. Ej: "¿Quiénes integran el contrato 10001?"
        /// Para dar de baja un contrato: primero pedirlo ("dar de baja el contrato 10001"); la respuesta
        /// trae ContratoPendienteDeBaja. Para ejecutarla, reenviar con ConfirmarBajaContrato = ese número.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<AgenteResponse>> Preguntar([FromBody] AgenteRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Pregunta))
                return BadRequest("La pregunta no puede estar vacía.");

            try
            {
                return Ok(await _agente.PreguntarAsync(request, cancellationToken));
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "No se pudo contactar a Ollama");
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    "No se pudo contactar al modelo local. Verificá que Ollama esté corriendo.");
            }
        }
    }
}
