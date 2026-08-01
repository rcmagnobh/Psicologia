using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>
/// Serviço de cadastro e gestão de pacientes (Módulo 2).
/// </summary>
public interface IPacienteService
{
    Task<IEnumerable<PacienteDto>> ListarAsync(Guid clinicaId, string? busca = null);
    Task<PacienteDto?> ObterPorIdAsync(Guid id);
    Task<PacienteDto> CriarAsync(PacienteCreateDto dto, Guid clinicaId);
    Task<PacienteDto> AtualizarAsync(Guid id, PacienteUpdateDto dto);
    Task RemoverAsync(Guid id);
    Task<IEnumerable<PacienteDto>> ObterAniversariantesAsync(Guid clinicaId, int mes);
}
