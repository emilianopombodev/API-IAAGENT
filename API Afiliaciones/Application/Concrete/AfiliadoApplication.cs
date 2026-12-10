namespace API_Afiliaciones.Application.Concrete
{
    using API_Afiliaciones.Application.Interface;
    using API_Afiliaciones.Data.Entities;
    using API_Afiliaciones.Data.Repository.Interface;
    using API_Afiliaciones.Domain.DTOs;

    public class AfiliadoApplication : IAfiliadoApplication
    {
        private readonly IAfiliadoRepository _repository;

        public AfiliadoApplication(IAfiliadoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AfiliadoDto>> BuscarAsync(AfiliadoFiltroRequest filtro)
        {
            var afiliados = await _repository.SearchAsync(
                filtro.Apellido, filtro.Nombre, filtro.Documento, filtro.PlanCodigo, filtro.Estado);
            return afiliados.Select(ToDto).ToList();
        }

        public async Task<List<AfiliadoDto>> GetGrupoFamiliarAsync(int contrato)
            => (await _repository.GetByContratoAsync(contrato)).Select(ToDto).ToList();

        public async Task<AfiliadoDto?> GetAfiliadoAsync(int contrato, byte integrante)
        {
            var afiliado = await _repository.GetByContratoIntegranteAsync(contrato, integrante);
            return afiliado == null ? null : ToDto(afiliado);
        }

        public async Task<List<AfiliadoDto>> GetByDocumentoAsync(string documento)
            => (await _repository.GetByDocumentoAsync(documento.Trim())).Select(ToDto).ToList();

        public async Task<BajaContratoResultado> DarDeBajaContratoAsync(int contrato)
        {
            var existe = await _repository.ExistAsync(a => a.Contrato == contrato);
            return new BajaContratoResultado
            {
                Contrato = contrato,
                Existe = existe,
                IntegrantesDadosDeBaja = existe ? await _repository.DarDeBajaContratoAsync(contrato) : 0
            };
        }

        private static AfiliadoDto ToDto(Afiliado a) => new()
        {
            Contrato = a.Contrato,
            Integrante = a.Integrante,
            Apellido = a.Apellido,
            Nombre = a.Nombre,
            Documento = a.Documento,
            FechaNacimiento = a.FechaNacimiento,
            Edad = CalcularEdad(a.FechaNacimiento),
            PlanCodigo = a.PlanCodigo,
            Estado = a.Estado
        };

        private static int CalcularEdad(DateOnly fechaNacimiento)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);
            var edad = hoy.Year - fechaNacimiento.Year;
            if (fechaNacimiento > hoy.AddYears(-edad)) edad--;
            return edad;
        }
    }
}
