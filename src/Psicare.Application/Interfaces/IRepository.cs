using System.Linq.Expressions;

namespace Psicare.Application.Interfaces;

/// <summary>
/// Contrato genérico de repositório para operações CRUD.
/// Implementado na camada Infrastructure com Entity Framework Core.
/// </summary>
/// <typeparam name="T">Tipo da entidade de domínio.</typeparam>
public interface IRepository<T> where T : class
{
    Task<T?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<T>> ObterTodosAsync();
    Task<IEnumerable<T>> BuscarAsync(Expression<Func<T, bool>> predicate);
    Task<T> AdicionarAsync(T entity);
    Task AtualizarAsync(T entity);
    Task RemoverAsync(T entity);
    Task<int> ContarAsync(Expression<Func<T, bool>>? predicate = null);
    Task<bool> ExisteAsync(Expression<Func<T, bool>> predicate);
}
