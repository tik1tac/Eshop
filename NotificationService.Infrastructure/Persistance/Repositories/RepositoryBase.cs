using System.Linq.Expressions;

using Microsoft.EntityFrameworkCore;

using NotificationService.Core.Interfaces;
using NotificationService.Infrastructure.Persistance;

namespace Auth.Infrastructure.Persistence.Repository;

public class RepositoryBase<T> : IRepository<T> where T : class
{
    protected readonly NotificationContext Context;
    public RepositoryBase(NotificationContext context) => this.Context = context;

    public async Task AddAsync(T entity) => await Context.Set<T>().AddAsync(entity);
    public async Task UpdateAsync(T entity) => await Task.FromResult(Context.Set<T>().Update(entity));

    public async Task DeleteAsync(T entity) => await Task.FromResult(Context.Set<T>().Remove(entity));

    public async Task<List<T>> GetAllAsync() => await (Context.Set<T>().AsNoTracking()).ToListAsync();

    public async Task<List<T>> GetByConditionAsync(Expression<Func<T, bool>> expression) =>
        await (Context.Set<T>().Where(expression).AsNoTracking()).ToListAsync();
}
