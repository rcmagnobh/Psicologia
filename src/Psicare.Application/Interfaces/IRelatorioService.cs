using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>Serviço de relatórios (Módulo 8).</summary>
public interface IRelatorioService
{
    Task<RelatorioCompletoDto> ObterRelatorioCompletoAsync(Guid clinicaId, int mes, int ano);
    Task<RelatorioFinanceiroDto> ObterFinanceiroAsync(Guid clinicaId, int mes, int ano);
    Task<RelatorioPacientesDto> ObterPacientesAsync(Guid clinicaId, int mes, int ano);
    Task<RelatorioAtendimentosDto> ObterAtendimentosAsync(Guid clinicaId, int mes, int ano);
    Task<byte[]> ExportarCsvAsync(Guid clinicaId, string tipo, int mes, int ano);
}
