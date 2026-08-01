using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Representa a clínica/consultório que utiliza o sistema.
/// Permite multi-unidade em versões futuras (SaaS Enterprise).
/// </summary>
public class Clinica : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Cnpj { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? Endereco { get; set; }
    public string? LogoUrl { get; set; }
    public string? ChavePix { get; set; }

    /// <summary>Horário de funcionamento padrão (JSON ou texto).</summary>
    public string? HorarioFuncionamento { get; set; }

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    public ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();
    public ICollection<Servico> Servicos { get; set; } = new List<Servico>();
}
