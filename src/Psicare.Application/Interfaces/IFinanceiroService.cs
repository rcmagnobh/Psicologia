using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>
/// Serviço financeiro (Módulo 6 e 7).
/// </summary>
public interface IFinanceiroService
{
    Task<IEnumerable<PagamentoDto>> ListarPagamentosAsync(Guid clinicaId, StatusPagamentoFiltro? filtro = null);
    Task<IEnumerable<DespesaDto>> ListarDespesasAsync(Guid clinicaId);
    Task<PagamentoDto> RegistrarPagamentoAsync(PagamentoCreateDto dto);
    Task<PagamentoDto> BaixarPagamentoAsync(Guid id, PagamentoBaixaDto dto);
    Task<DespesaDto> RegistrarDespesaAsync(DespesaCreateDto dto, Guid clinicaId);
    Task<ResumoFinanceiroDto> ObterResumoAsync(Guid clinicaId, int mes, int ano);
    Task<IEnumerable<ServicoDto>> ListarServicosAsync(Guid clinicaId);
    Task<ServicoDto> CriarServicoAsync(ServicoCreateDto dto, Guid clinicaId);
}

/// <summary>Filtro de status para listagem de pagamentos.</summary>
public enum StatusPagamentoFiltro
{
    Todos = 0,
    Pendentes = 1,
    Pagos = 2,
    Atrasados = 3
}
