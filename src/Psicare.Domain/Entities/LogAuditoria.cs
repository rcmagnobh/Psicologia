using Psicare.Domain.Common;

namespace Psicare.Domain.Entities;

/// <summary>
/// Log de auditoria para conformidade LGPD (Módulo 14).
/// </summary>
public class LogAuditoria : BaseEntity
{
    public string Acao { get; set; } = string.Empty;
    public string Entidade { get; set; } = string.Empty;
    public Guid? EntidadeId { get; set; }
    public string? Detalhes { get; set; }
    public string? EnderecoIP { get; set; }
    public DateTime DataHora { get; set; } = DateTime.UtcNow;

    public Guid? UsuarioId { get; set; }
    public string? UsuarioNome { get; set; }
}
