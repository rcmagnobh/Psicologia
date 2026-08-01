using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>
/// Serviço do Dashboard (Módulo 1) - indicadores clínicos e financeiros.
/// </summary>
public interface IDashboardService
{
    Task<DashboardDto> ObterDadosAsync(Guid clinicaId);
}
