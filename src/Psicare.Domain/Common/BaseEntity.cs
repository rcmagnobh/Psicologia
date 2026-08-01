namespace Psicare.Domain.Common;

/// <summary>
/// Classe base abstrata para todas as entidades do domínio.
/// Fornece identificador único e controle de auditoria (criação/atualização).
/// </summary>
public abstract class BaseEntity
{
    /// <summary>Identificador único da entidade (GUID).</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Data e hora de criação do registro.</summary>
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    /// <summary>Data e hora da última atualização do registro.</summary>
    public DateTime? DataAtualizacao { get; set; }

    /// <summary>Indica se o registro foi logicamente excluído (soft delete).</summary>
    public bool Ativo { get; set; } = true;
}
