using System.Linq.Expressions;

namespace Bd.Repository;

public interface IRepositoryBase<T> where T : class
{
    Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> predicate);
    Task<IEnumerable<T>> GetAll(Func<IQueryable<T>, IQueryable<T>>? includes = null);
    Task<TResult?> FindAsync<TResult>(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, TResult>> selector);
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(Guid id);
}