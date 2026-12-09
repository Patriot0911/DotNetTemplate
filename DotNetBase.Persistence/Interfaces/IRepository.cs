using Microsoft.EntityFrameworkCore.Storage;
using System.Linq.Expressions;

namespace DotNetBase.Persistence.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T> AddAsync(T entity);
        Task AddRange(IList<T> entities);
        void Delete(T entity);
        void Delete(Expression<Func<T, bool>> where);
        void DeleteRange(IList<T> entities);
        Task<T?> GetById(int id);
        Task<T?> GetById(decimal id);
        Task<T?> GetById(long id);
        Task<T?> GetById(string id);
        Task<T?> GetAsync(Expression<Func<T, bool>> where);
        Task<T?> GetFirst(Expression<Func<T, bool>> where);

        IQueryable<T> GetAll();
        void Attach(T entity);
        void AttachRange(IList<T> entities);
        Task<int> SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
        void RemoveRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;
    }
}
