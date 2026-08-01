namespace Psicare.Application.DTOs;

/// <summary>DTOs de Usuários e Profissionais (Módulo 15).</summary>

public class UsuarioListDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public string? CRP { get; set; }
    public string? Telefone { get; set; }
    public DateTime? UltimoAcesso { get; set; }
    public bool Ativo { get; set; }
}

public class UsuarioCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string Perfil { get; set; } = "Psicologo";
    public string? CRP { get; set; }
    public string? Telefone { get; set; }
}

public class UsuarioUpdateDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Senha { get; set; }
    public string Perfil { get; set; } = "Psicologo";
    public string? CRP { get; set; }
    public string? Telefone { get; set; }
    public bool Ativo { get; set; } = true;
}

public class MedicoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? CRP { get; set; }
    public string? Telefone { get; set; }
    public int TotalConsultas { get; set; }
    public int ConsultasMes { get; set; }
    public bool Ativo { get; set; }
}

public class MedicoCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string CRP { get; set; } = string.Empty;
    public string? Telefone { get; set; }
}

public class MedicoUpdateDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Senha { get; set; }
    public string CRP { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public bool Ativo { get; set; } = true;
}
