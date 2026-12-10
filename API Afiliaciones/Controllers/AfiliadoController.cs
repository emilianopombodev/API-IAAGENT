namespace API_Afiliaciones.Controllers
{
    using API_Afiliaciones.Application.Interface;
    using API_Afiliaciones.Domain.DTOs;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Controlador de afiliados (PMP_Afiliados.dbo.afiliados)
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AfiliadoController : ControllerBase
    {
        private readonly IAfiliadoApplication _service;

        public AfiliadoController(IAfiliadoApplication service)
        {
            _service = service;
        }

        /// <summary>
        /// Busca afiliados por filtros opcionales (apellido, nombre, documento, plan, estado).
        /// Sin filtros devuelve todos.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<AfiliadoDto>>> Buscar([FromQuery] AfiliadoFiltroRequest filtro)
            => Ok(await _service.BuscarAsync(filtro));

        /// <summary>
        /// Devuelve el grupo familiar (todos los integrantes) de un contrato.
        /// </summary>
        [HttpGet("{contrato:int}")]
        public async Task<ActionResult<List<AfiliadoDto>>> GetGrupoFamiliar(int contrato)
        {
            var grupo = await _service.GetGrupoFamiliarAsync(contrato);
            return grupo.Count == 0 ? NotFound($"No existe el contrato {contrato}.") : Ok(grupo);
        }

        /// <summary>
        /// Devuelve un integrante puntual de un contrato.
        /// </summary>
        [HttpGet("{contrato:int}/{integrante:int}")]
        public async Task<ActionResult<AfiliadoDto>> GetAfiliado(int contrato, byte integrante)
        {
            var afiliado = await _service.GetAfiliadoAsync(contrato, integrante);
            return afiliado == null
                ? NotFound($"No existe el integrante {integrante} del contrato {contrato}.")
                : Ok(afiliado);
        }

        /// <summary>
        /// Busca afiliados por número de documento.
        /// </summary>
        [HttpGet("documento/{documento}")]
        public async Task<ActionResult<List<AfiliadoDto>>> GetByDocumento(string documento)
        {
            var afiliados = await _service.GetByDocumentoAsync(documento);
            return afiliados.Count == 0 ? NotFound($"No hay afiliados con documento {documento}.") : Ok(afiliados);
        }
    }
}
