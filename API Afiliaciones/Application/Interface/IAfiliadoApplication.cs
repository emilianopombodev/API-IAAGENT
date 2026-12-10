namespace API_Afiliaciones.Application.Interface
{
    using API_Afiliaciones.Domain.DTOs;

    public interface IAfiliadoApplication
    {
        Task<List<AfiliadoDto>> BuscarAsync(AfiliadoFiltroRequest filtro);
        Task<List<AfiliadoDto>> GetGrupoFamiliarAsync(int contrato);
        Task<AfiliadoDto?> GetAfiliadoAsync(int contrato, byte integrante);
        Task<List<AfiliadoDto>> GetByDocumentoAsync(string documento);
        Task<BajaContratoResultado> DarDeBajaContratoAsync(int contrato);
    }
}
