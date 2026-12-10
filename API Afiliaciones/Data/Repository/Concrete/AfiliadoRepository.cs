namespace API_Afiliaciones.Data.Repository.Concrete
{
    using API_Afiliaciones.Data.Core;
    using API_Afiliaciones.Data.Entities;
    using API_Afiliaciones.Data.Repository.Interface;
    using Microsoft.EntityFrameworkCore;

    public class AfiliadoRepository : BaseRepository<Afiliado>, IAfiliadoRepository
    {
        public AfiliadoRepository(PMP_AfiliadosDB context) : base(context)
        {
        }

        public Task<List<Afiliado>> GetByContratoAsync(int contrato)
            => GetByFilter(a => a.Contrato == contrato)
                .OrderBy(a => a.Integrante)
                .ToListAsync();

        public Task<Afiliado?> GetByContratoIntegranteAsync(int contrato, byte integrante)
            => GetOneByFilterAsync(a => a.Contrato == contrato && a.Integrante == integrante);

        public Task<List<Afiliado>> GetByDocumentoAsync(string documento)
            => GetByFilter(a => a.Documento == documento).ToListAsync();

        public Task<List<Afiliado>> SearchAsync(string? apellido, string? nombre, string? documento, string? planCodigo, string? estado)
        {
            var query = GetAll();

            if (!string.IsNullOrWhiteSpace(apellido))
                query = query.Where(a => a.Apellido.Contains(apellido));
            if (!string.IsNullOrWhiteSpace(nombre))
                query = query.Where(a => a.Nombre.Contains(nombre));
            if (!string.IsNullOrWhiteSpace(documento))
                query = query.Where(a => a.Documento == documento);
            if (!string.IsNullOrWhiteSpace(planCodigo))
                query = query.Where(a => a.PlanCodigo == planCodigo);
            if (!string.IsNullOrWhiteSpace(estado))
                query = query.Where(a => a.Estado == estado);

            return query
                .OrderBy(a => a.Contrato)
                .ThenBy(a => a.Integrante)
                .ToListAsync();
        }

        public Task<int> DarDeBajaContratoAsync(int contrato)
            => _dbSetEntity
                .Where(a => a.Contrato == contrato && a.Estado != EstadoAfiliado.Baja)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.Estado, EstadoAfiliado.Baja));
    }
}
