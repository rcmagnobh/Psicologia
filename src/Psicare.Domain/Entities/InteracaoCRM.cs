using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Interação registrada no CRM do paciente (Módulo 12).
/// Linha do tempo de todas as interações.
/// </summary>
public class InteracaoCRM : BaseEntity
{
    public TipoInteracao Tipo { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataInteracao { get; set; } = DateTime.UtcNow;

    public Guid PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;

    public Guid? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
