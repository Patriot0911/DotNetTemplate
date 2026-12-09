using DotNetBase.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Linq.Expressions;

namespace DotNetBase.Persistence.Repositories
{
    public abstract class RepositoryBase<T> : IRepository<T> where T : class
    {
        private readonly DbSet<T> _dbSet;
        private readonly DbContext _dataContext;

        protected RepositoryBase(DbContext dataContext)
        {
            _dataContext = dataContext;
            _dbSet = _dataContext.Set<T>();
        }

        protected DbContext DataContext => _dataContext;

        public virtual async Task<T> AddAsync(T entity)
        {
            var result = await _dbSet.AddAsync(entity);
            return result.Entity;
        }

        public virtual async Task AddRange(IList<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }

        public virtual void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public virtual void DeleteRange(IList<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public virtual void Delete(Expression<Func<T, bool>> where)
        {
            foreach (var obj in _dbSet.Where(where))
            {
                _dbSet.Remove(obj);
            }
        }
        public virtual async Task<T?> GetById(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<T?> GetById(decimal id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<T?> GetById(long id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<T?> GetById(string id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual IQueryable<T> GetAll()
        {
            return _dbSet.AsNoTracking();
        }

        public void Attach(T entity)
        {
            _dbSet.Attach(entity);
        }

        public void AttachRange(IList<T> entities)
        {
            _dbSet.AttachRange(entities);
        }

        public virtual async Task<T?> GetAsync(Expression<Func<T, bool>> where)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(where);
        }

        public virtual async Task<T?> GetFirst(Expression<Func<T, bool>> where)
        {
            return await _dbSet.FirstOrDefaultAsync(where);
        }

        public virtual async Task<int> SaveChangesAsync()
        {
            return await DataContext.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
        {
            return await DataContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public void RemoveRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class
        {
            DataContext.Set<TEntity>().RemoveRange(entities);
        }
    }
}
