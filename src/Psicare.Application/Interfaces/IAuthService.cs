using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>
/// Serviço de autenticação e gestão de sessão.
/// </summary>
public interface IAuthService
{
    Task<LoginResponseDto?> AutenticarAsync(LoginRequestDto request);
    Task<UsuarioDto?> ObterUsuarioPorIdAsync(Guid id);
}
