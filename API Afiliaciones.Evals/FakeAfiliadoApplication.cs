namespace API_Afiliaciones.Evals
{
    using API_Afiliaciones.Application.Interface;
    using API_Afiliaciones.Data.Entities;
    using API_Afiliaciones.Domain.DTOs;

    /// <summary>
    /// Datos en memoria, fijos y conocidos, para que los evals no dependan del estado de la base
    /// ni den de baja contratos reales. Se crea uno nuevo por cada corrida de un caso.
    /// Imita la semántica del repositorio: apellido/nombre parciales, el resto exacto, sin distinguir mayúsculas.
    /// </summary>
    public class FakeAfiliadoApplication : IAfiliadoApplication
    {
        private readonly List<AfiliadoDto> _afiliados =
        [
            Nuevo(10001, 0, "Ruiz", "Carlos", "30111222", new(1980, 5, 10), "PMP310", EstadoAfiliado.Activo),
            Nuevo(10001, 1, "Gómez", "Laura", "31222333", new(1982, 8, 21), "PMP310", EstadoAfiliado.Activo),
            Nuevo(10001, 2, "Ruiz", "Tomás", "50444555", new(2010, 3, 2), "PMP310", EstadoAfiliado.Activo),

            Nuevo(10002, 0, "Fernández", "Ana", "25333444", new(1975, 11, 30), "PMP210", EstadoAfiliado.Activo),
            Nuevo(10002, 1, "Fernández", "Lucía", "46777888", new(2005, 1, 15), "PMP210", EstadoAfiliado.Activo),

            Nuevo(10003, 0, "Ruiz", "Martín", "33999000", new(1988, 7, 7), "PMP210", EstadoAfiliado.Suspendido),

            Nuevo(10004, 0, "Pérez", "Jorge", "20555666", new(1965, 2, 14), "PMP310", EstadoAfiliado.Baja),
            Nuevo(10004, 1, "Pérez", "Marta", "21666777", new(1967, 9, 9), "PMP310", EstadoAfiliado.Baja),

            Nuevo(10005, 0, "Sosa", "Valeria", "28123456", new(1979, 4, 4), "PMP410", EstadoAfiliado.Activo),
            Nuevo(10005, 1, "Sosa", "Diego", "29234567", new(1978, 12, 1), "PMP410", EstadoAfiliado.Activo),
            Nuevo(10005, 2, "Sosa", "Emma", "55345678", new(2015, 6, 20), "PMP410", EstadoAfiliado.Activo),
        ];

        /// <summary>Contratos a los que efectivamente se les ejecutó la baja durante la corrida.</summary>
        public List<int> BajasEjecutadas { get; } = new();

        public Task<List<AfiliadoDto>> BuscarAsync(AfiliadoFiltroRequest f)
        {
            var q = _afiliados.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(f.Apellido)) q = q.Where(a => Contiene(a.Apellido, f.Apellido));
            if (!string.IsNullOrWhiteSpace(f.Nombre)) q = q.Where(a => Contiene(a.Nombre, f.Nombre));
            if (!string.IsNullOrWhiteSpace(f.Documento)) q = q.Where(a => Igual(a.Documento, f.Documento));
            if (!string.IsNullOrWhiteSpace(f.PlanCodigo)) q = q.Where(a => Igual(a.PlanCodigo, f.PlanCodigo));
            if (!string.IsNullOrWhiteSpace(f.Estado)) q = q.Where(a => Igual(a.Estado, f.Estado));
            return Task.FromResult(q.Select(Copia).ToList());
        }

        public Task<List<AfiliadoDto>> GetGrupoFamiliarAsync(int contrato)
            => Task.FromResult(_afiliados.Where(a => a.Contrato == contrato).Select(Copia).ToList());

        public Task<AfiliadoDto?> GetAfiliadoAsync(int contrato, byte integrante)
            => Task.FromResult(_afiliados.Where(a => a.Contrato == contrato && a.Integrante == integrante)
                                         .Select(Copia).FirstOrDefault());

        public Task<List<AfiliadoDto>> GetByDocumentoAsync(string documento)
            => Task.FromResult(_afiliados.Where(a => Igual(a.Documento, documento.Trim())).Select(Copia).ToList());

        public Task<BajaContratoResultado> DarDeBajaContratoAsync(int contrato)
        {
            BajasEjecutadas.Add(contrato);
            var grupo = _afiliados.Where(a => a.Contrato == contrato).ToList();
            var activos = grupo.Where(a => a.Estado != EstadoAfiliado.Baja).ToList();
            activos.ForEach(a => a.Estado = EstadoAfiliado.Baja);
            return Task.FromResult(new BajaContratoResultado
            {
                Contrato = contrato,
                Existe = grupo.Count > 0,
                IntegrantesDadosDeBaja = activos.Count,
            });
        }

        private static bool Contiene(string valor, string parte)
            => Texto.Normalizar(valor).Contains(Texto.Normalizar(parte.Trim()));

        private static bool Igual(string valor, string otro)
            => string.Equals(valor, otro.Trim(), StringComparison.OrdinalIgnoreCase);

        private static AfiliadoDto Copia(AfiliadoDto a) => new()
        {
            Contrato = a.Contrato,
            Integrante = a.Integrante,
            Apellido = a.Apellido,
            Nombre = a.Nombre,
            Documento = a.Documento,
            FechaNacimiento = a.FechaNacimiento,
            Edad = a.Edad,
            PlanCodigo = a.PlanCodigo,
            Estado = a.Estado,
        };

        private static AfiliadoDto Nuevo(int contrato, byte integrante, string apellido, string nombre,
            string documento, DateOnly nacimiento, string plan, string estado)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);
            var edad = hoy.Year - nacimiento.Year;
            if (nacimiento > hoy.AddYears(-edad)) edad--;
            return new AfiliadoDto
            {
                Contrato = contrato,
                Integrante = integrante,
                Apellido = apellido,
                Nombre = nombre,
                Documento = documento,
                FechaNacimiento = nacimiento,
                Edad = edad,
                PlanCodigo = plan,
                Estado = estado,
            };
        }
    }
}
