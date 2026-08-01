using Psicare.Domain.Common;

namespace Psicare.Domain.Entities;

/// <summary>
/// Anexo vinculado a uma evolução do prontuário (PDF, áudio, foto, exame).
/// </summary>
public class AnexoProntuario : BaseEntity
{
    public string NomeArquivo { get; set; } = string.Empty;
    public string CaminhoArquivo { get; set; } = string.Empty;
    public string TipoMime { get; set; } = string.Empty;
    public long TamanhoBytes { get; set; }
    public string? Descricao { get; set; }

    public Guid EvolucaoId { get; set; }
    public EvolucaoProntuario Evolucao { get; set; } = null!;
}
