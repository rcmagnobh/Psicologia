using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>
/// Serviço de agenda/calendário (Módulo 4).
/// </summary>
public interface IAgendaService
{
    Task<IEnumerable<ConsultaDto>> ListarPorPeriodoAsync(Guid clinicaId, DateTime inicio, DateTime fim);
    Task<IEnumerable<ConsultaDto>> ObterConsultasDoDiaAsync(Guid clinicaId, DateTime data);
    Task<ConsultaDto?> ObterPorIdAsync(Guid id);
    Task<ConsultaDto> AgendarAsync(ConsultaCreateDto dto);
    Task<ConsultaDto> AtualizarAsync(Guid id, ConsultaUpdateDto dto);
    Task ConfirmarAsync(Guid id);
    Task CancelarAsync(Guid id, string? motivo);
    Task ReagendarAsync(Guid id, DateTime novaDataHora);
}
