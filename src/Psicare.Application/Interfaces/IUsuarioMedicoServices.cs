using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>Serviço de gestão de usuários (Módulo 15).</summary>
public interface IUsuarioService
{
    Task<IEnumerable<UsuarioListDto>> ListarAsync(Guid clinicaId, string? perfil = null);
    Task<UsuarioListDto?> ObterPorIdAsync(Guid id);
    Task<UsuarioListDto> CriarAsync(UsuarioCreateDto dto, Guid clinicaId);
    Task<UsuarioListDto> AtualizarAsync(Guid id, UsuarioUpdateDto dto);
    Task RemoverAsync(Guid id);
}

/// <summary>Serviço de cadastro de psicólogos/profissionais.</summary>
public interface IMedicoService
{
    Task<IEnumerable<MedicoDto>> ListarAsync(Guid clinicaId);
    Task<MedicoDto?> ObterPorIdAsync(Guid id);
    Task<MedicoDto> CriarAsync(MedicoCreateDto dto, Guid clinicaId);
    Task<MedicoDto> AtualizarAsync(Guid id, MedicoUpdateDto dto);
}
