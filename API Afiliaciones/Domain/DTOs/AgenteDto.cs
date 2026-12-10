namespace API_Afiliaciones.Domain.DTOs
{
    public class AgenteRequest
    {
        /// <summary>Pregunta en lenguaje natural sobre los afiliados.</summary>
        public string Pregunta { get; set; } = string.Empty;

        /// <summary>
        /// Confirmación explícita del usuario para dar de baja este contrato.
        /// Sin este campo el agente nunca ejecuta una baja: solo la propone.
        /// </summary>
        public int? ConfirmarBajaContrato { get; set; }
    }

    public class AgenteResponse
    {
        public string Respuesta { get; set; } = string.Empty;
        /// <summary>Herramientas que usó el agente para responder (útil para depurar).</summary>
        public List<string> HerramientasUsadas { get; set; } = new();
        public string Modelo { get; set; } = string.Empty;
        public long DuracionMs { get; set; }
        /// <summary>Si viene cargado, el agente propuso dar de baja este contrato y espera confirmación (reenviar con ConfirmarBajaContrato).</summary>
        public int? ContratoPendienteDeBaja { get; set; }
        /// <summary>Contrato que se dio de baja en este request, si hubo alguno.</summary>
        public int? ContratoDadoDeBaja { get; set; }
    }
}
