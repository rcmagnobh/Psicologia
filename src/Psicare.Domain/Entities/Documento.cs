using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Documento gerado ou anexado (Módulo 9).
/// Recibos, declarações, atestados, contratos, consentimento LGPD.
/// </summary>
public class Documento : BaseEntity
{
    public TipoDocumento Tipo { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Conteudo { get; set; }
    public string? CaminhoArquivo { get; set; }
    public bool AssinadoEletronicamente { get; set; }
    public DateTime? DataAssinatura { get; set; }

    public Guid? PacienteId { get; set; }
    public Paciente? Paciente { get; set; }

    public Guid? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
