using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Usuário do sistema com perfil de acesso e credenciais.
/// Suporta múltiplos perfis: Administrador, Psicólogo, Secretária, etc.
/// </summary>
public class Usuario : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public PerfilUsuario Perfil { get; set; } = PerfilUsuario.Psicologo;
    public string? CRP { get; set; }
    public string? Telefone { get; set; }
    public string? FotoUrl { get; set; }
    public DateTime? UltimoAcesso { get; set; }

    public Guid ClinicaId { get; set; }
    public Clinica Clinica { get; set; } = null!;

    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    public ICollection<EvolucaoProntuario> Evolucoes { get; set; } = new List<EvolucaoProntuario>();
    public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
}
