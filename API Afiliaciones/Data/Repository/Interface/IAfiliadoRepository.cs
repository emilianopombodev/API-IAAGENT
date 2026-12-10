namespace API_Afiliaciones.Data.Repository.Interface
{
    using API_Afiliaciones.Data.Core;
    using API_Afiliaciones.Data.Entities;

    public interface IAfiliadoRepository : IBaseRepository<Afiliado>
    {
        Task<List<Afiliado>> GetByContratoAsync(int contrato);
        Task<Afiliado?> GetByContratoIntegranteAsync(int contrato, byte integrante);
        Task<List<Afiliado>> GetByDocumentoAsync(string documento);
        Task<List<Afiliado>> SearchAsync(string? apellido, string? nombre, string? documento, string? planCodigo, string? estado);

        /// <summary>Pasa a Baja a los integrantes del contrato que todavía no lo están. Devuelve cuántos cambió.</summary>
        Task<int> DarDeBajaContratoAsync(int contrato);
    }
}
