using System.Linq.Expressions;

namespace NotificationService.Core.Interfaces;

public interface IRepository<T>
{
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetByConditionAsync(Expression<Func<T, bool>> expression);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}
