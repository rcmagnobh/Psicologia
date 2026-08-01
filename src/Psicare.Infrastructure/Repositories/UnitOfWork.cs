using Psicare.Application.Interfaces;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Repositories;

/// <summary>
/// Implementação da unidade de trabalho para controle transacional.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly PsicareDbContext _context;

    public UnitOfWork(PsicareDbContext context)
    {
        _context = context;
    }

    public async Task<int> SalvarAlteracoesAsync() =>
        await _context.SaveChangesAsync();

    public async Task IniciarTransacaoAsync() =>
        await _context.Database.BeginTransactionAsync();

    public async Task ConfirmarTransacaoAsync() =>
        await _context.Database.CommitTransactionAsync();

    public async Task ReverterTransacaoAsync() =>
        await _context.Database.RollbackTransactionAsync();

    public void Dispose() => _context.Dispose();
}
