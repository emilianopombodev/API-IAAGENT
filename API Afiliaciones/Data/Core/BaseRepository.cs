namespace API_Afiliaciones.Data.Core
{
    using Microsoft.EntityFrameworkCore;
    using System.Linq.Expressions;

    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<TEntity> _dbSetEntity;

        public BaseRepository(DbContext context)
        {
            _context = context;
            _dbSetEntity = _context.Set<TEntity>();
        }

        public virtual IQueryable<TEntity> GetAll()
            => _dbSetEntity.AsNoTracking();

        public virtual IQueryable<TEntity> GetByFilter(Expression<Func<TEntity, bool>> where)
            => _dbSetEntity.AsNoTracking().Where(where);

        public virtual Task<TEntity?> GetOneByFilterAsync(Expression<Func<TEntity, bool>> where)
            => _dbSetEntity.AsNoTracking().FirstOrDefaultAsync(where);

        public virtual async Task<TEntity?> GetByIdAsync(params object[] keyValues)
            => await _dbSetEntity.FindAsync(keyValues);

        public virtual Task<int> CountAsync(Expression<Func<TEntity, bool>>? filter = null)
            => filter == null ? _dbSetEntity.CountAsync() : _dbSetEntity.CountAsync(filter);

        public virtual Task<bool> ExistAsync(Expression<Func<TEntity, bool>> filter)
            => _dbSetEntity.AnyAsync(filter);
    }
}
