using Psicare.Domain.Common;

namespace Psicare.Domain.Entities;

/// <summary>
/// Modelo de mensagem WhatsApp (Módulo 5).
/// Templates prontos para confirmação, lembrete, cobrança, aniversário.
/// </summary>
public class ModeloMensagem : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Assunto { get; set; } = string.Empty;
    public string Corpo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty; // Confirmacao, Lembrete, Cobranca, etc.
    public bool Automatico { get; set; }

    public Guid ClinicaId { get; set; }
    public Clinica Clinica { get; set; } = null!;
}
