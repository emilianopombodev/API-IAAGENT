namespace API_Afiliaciones.Data.Core
{
    using System.Linq.Expressions;

    public interface IBaseRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> GetAll();
        IQueryable<TEntity> GetByFilter(Expression<Func<TEntity, bool>> where);
        Task<TEntity?> GetOneByFilterAsync(Expression<Func<TEntity, bool>> where);
        Task<TEntity?> GetByIdAsync(params object[] keyValues);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? filter = null);
        Task<bool> ExistAsync(Expression<Func<TEntity, bool>> filter);
    }
}
