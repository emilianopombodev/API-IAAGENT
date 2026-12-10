namespace API_Afiliaciones.Domain.DTOs
{
    public class AfiliadoDto
    {
        public int Contrato { get; set; }
        public byte Integrante { get; set; }
        public string Apellido { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public DateOnly FechaNacimiento { get; set; }
        public int Edad { get; set; }
        public string PlanCodigo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }

    public class BajaContratoResultado
    {
        public int Contrato { get; set; }
        public bool Existe { get; set; }
        /// <summary>Integrantes que pasaron a Baja (0 si ya estaban todos de baja).</summary>
        public int IntegrantesDadosDeBaja { get; set; }
    }

    public class AfiliadoFiltroRequest
    {
        public string? Apellido { get; set; }
        public string? Nombre { get; set; }
        public string? Documento { get; set; }
        public string? PlanCodigo { get; set; }
        public string? Estado { get; set; }
    }
}
