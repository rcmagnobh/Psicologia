namespace Psicare.Application.DTOs;

/// <summary>DTOs de autenticação e usuário.</summary>

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UsuarioDto Usuario { get; set; } = null!;
    public DateTime Expiracao { get; set; }
}

public class UsuarioDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public string? CRP { get; set; }
    public Guid ClinicaId { get; set; }
    public string ClinicaNome { get; set; } = string.Empty;
}
