namespace Psicare.Application.Interfaces;

/// <summary>
/// Unidade de trabalho para transações atômicas no banco de dados.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    Task<int> SalvarAlteracoesAsync();
    Task IniciarTransacaoAsync();
    Task ConfirmarTransacaoAsync();
    Task ReverterTransacaoAsync();
}
