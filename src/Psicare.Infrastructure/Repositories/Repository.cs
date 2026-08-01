using Microsoft.EntityFrameworkCore;
using Psicare.Application.Interfaces;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Repositories;

/// <summary>
/// Implementação genérica do repositório utilizando Entity Framework Core.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly PsicareDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(PsicareDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> ObterPorIdAsync(Guid id) =>
        await _dbSet.FindAsync(id);

    public virtual async Task<IEnumerable<T>> ObterTodosAsync() =>
        await _dbSet.ToListAsync();

    public virtual async Task<IEnumerable<T>> BuscarAsync(System.Linq.Expressions.Expression<Func<T, bool>> predicate) =>
        await _dbSet.Where(predicate).ToListAsync();

    public virtual async Task<T> AdicionarAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public virtual Task AtualizarAsync(T entity)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }

    public virtual Task RemoverAsync(T entity)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public virtual async Task<int> ContarAsync(System.Linq.Expressions.Expression<Func<T, bool>>? predicate = null) =>
        predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

    public virtual async Task<bool> ExisteAsync(System.Linq.Expressions.Expression<Func<T, bool>> predicate) =>
        await _dbSet.AnyAsync(predicate);
}
