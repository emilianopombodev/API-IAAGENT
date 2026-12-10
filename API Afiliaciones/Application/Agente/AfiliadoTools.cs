namespace API_Afiliaciones.Application.Agente
{
    using API_Afiliaciones.Application.Interface;
    using API_Afiliaciones.Data.Entities;
    using API_Afiliaciones.Domain.DTOs;
    using System.ComponentModel;

    /// <summary>
    /// Herramientas que el agente puede llamar. Cada método reutiliza la capa Application existente.
    /// Las consultas se ejecutan directo; la baja de contrato solo se ejecuta si el usuario la
    /// confirmó en el request (no alcanza con que el modelo "diga" que el usuario confirmó).
    /// </summary>
    public class AfiliadoTools
    {
        private readonly IAfiliadoApplication _afiliados;
        private readonly int? _contratoConfirmadoParaBaja;

        public List<string> Usadas { get; } = new();

        /// <summary>Contrato cuya baja el agente pidió y quedó esperando confirmación del usuario.</summary>
        public int? ContratoPendienteDeBaja { get; private set; }

        /// <summary>Contrato que efectivamente se dio de baja en este request.</summary>
        public int? ContratoDadoDeBaja { get; private set; }

        public AfiliadoTools(IAfiliadoApplication afiliados, int? contratoConfirmadoParaBaja = null)
        {
            _afiliados = afiliados;
            _contratoConfirmadoParaBaja = contratoConfirmadoParaBaja;
        }

        [Description("Busca afiliados con filtros opcionales. Sin filtros devuelve todos. Apellido y nombre buscan coincidencias parciales.")]
        public async Task<List<AfiliadoDto>> BuscarAfiliados(
            [Description("Apellido o parte del apellido")] string? apellido = null,
            [Description("Nombre o parte del nombre")] string? nombre = null,
            [Description("Número de documento exacto, solo dígitos")] string? documento = null,
            [Description("Código de plan exacto, por ejemplo PMP310")] string? planCodigo = null,
            [Description("Estado exacto, por ejemplo Activo o Suspendido")] string? estado = null)
        {
            Usadas.Add($"BuscarAfiliados(apellido={apellido}, nombre={nombre}, documento={documento}, plan={planCodigo}, estado={estado})");
            return await _afiliados.BuscarAsync(new AfiliadoFiltroRequest
            {
                Apellido = apellido,
                Nombre = nombre,
                Documento = documento,
                PlanCodigo = planCodigo,
                Estado = estado
            });
        }

        [Description("Devuelve todos los integrantes (grupo familiar) de un número de contrato. El integrante 0 es el titular.")]
        public async Task<List<AfiliadoDto>> ObtenerGrupoFamiliar(
            [Description("Número de contrato")] int contrato)
        {
            Usadas.Add($"ObtenerGrupoFamiliar(contrato={contrato})");
            return await _afiliados.GetGrupoFamiliarAsync(contrato);
        }

        [Description("Devuelve un integrante puntual de un contrato, o null si no existe.")]
        public async Task<AfiliadoDto?> ObtenerAfiliado(
            [Description("Número de contrato")] int contrato,
            [Description("Número de integrante (0 = titular)")] int integrante)
        {
            Usadas.Add($"ObtenerAfiliado(contrato={contrato}, integrante={integrante})");
            if (integrante < 0 || integrante > byte.MaxValue) return null;
            return await _afiliados.GetAfiliadoAsync(contrato, (byte)integrante);
        }

        [Description("Da de baja un contrato completo: el titular y todo su grupo familiar pasan a estado Baja. " +
                     "Si el usuario todavía no confirmó la baja, NO se ejecuta: devuelve los integrantes afectados para que le pidas confirmación.")]
        public async Task<string> DarDeBajaContrato(
            [Description("Número de contrato a dar de baja")] int contrato)
        {
            Usadas.Add($"DarDeBajaContrato(contrato={contrato})");

            var grupo = await _afiliados.GetGrupoFamiliarAsync(contrato);
            if (grupo.Count == 0)
                return $"No existe el contrato {contrato}. No se dio de baja nada.";

            var activos = grupo.Where(a => a.Estado != EstadoAfiliado.Baja).ToList();
            if (activos.Count == 0)
                return $"El contrato {contrato} ya estaba dado de baja. No se cambió nada.";

            if (_contratoConfirmadoParaBaja != contrato)
            {
                ContratoPendienteDeBaja = contrato;
                var lista = string.Join("; ", activos.Select(a =>
                    $"integrante {a.Integrante}: {a.Apellido}, {a.Nombre} ({a.Estado})"));
                return $"NO SE EJECUTÓ LA BAJA. Falta la confirmación del usuario. " +
                       $"Si confirma, pasarían a Baja estos integrantes del contrato {contrato}: {lista}. " +
                       "Pedile al usuario que confirme la baja.";
            }

            var resultado = await _afiliados.DarDeBajaContratoAsync(contrato);
            ContratoDadoDeBaja = contrato;
            return $"Baja ejecutada: el contrato {contrato} quedó dado de baja ({resultado.IntegrantesDadosDeBaja} integrantes pasaron a Baja).";
        }
    }
}
