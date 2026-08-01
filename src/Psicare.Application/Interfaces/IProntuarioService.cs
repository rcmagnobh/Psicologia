using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>
/// Serviço de prontuário eletrônico (Módulo 3).
/// </summary>
public interface IProntuarioService
{
    Task<IEnumerable<EvolucaoDto>> ListarPorPacienteAsync(Guid pacienteId);
    Task<EvolucaoDto?> ObterPorIdAsync(Guid id);
    Task<EvolucaoDto> CriarAsync(EvolucaoCreateDto dto, Guid psicologoId);
    Task<EvolucaoDto> AtualizarAsync(Guid id, EvolucaoUpdateDto dto);
    Task<string> GerarResumoIAAsync(Guid evolucaoId);
}
