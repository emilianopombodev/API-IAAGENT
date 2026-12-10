namespace API_Afiliaciones.Data.Entities
{
    /// <summary>
    /// Tabla dbo.afiliados de PMP_Afiliados. Clave: Contrato + Integrante.
    /// </summary>
    public class Afiliado
    {
        public int Contrato { get; set; }
        public byte Integrante { get; set; }
        public string Apellido { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Documento { get; set; } = null!;
        public DateOnly FechaNacimiento { get; set; }
        public string PlanCodigo { get; set; } = null!;
        public string Estado { get; set; } = null!;
    }

    /// <summary>
    /// Valores permitidos por CK_afiliados_Estado.
    /// </summary>
    public static class EstadoAfiliado
    {
        public const string Activo = "Activo";
        public const string Suspendido = "Suspendido";
        public const string Baja = "Baja";
    }
}
