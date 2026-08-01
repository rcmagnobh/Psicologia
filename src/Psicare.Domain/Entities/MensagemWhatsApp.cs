using Psicare.Domain.Common;

namespace Psicare.Domain.Entities;

/// <summary>
/// Registro de mensagem WhatsApp enviada (Módulo 5).
/// </summary>
public class MensagemWhatsApp : BaseEntity
{
    public string Telefone { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Status { get; set; } = "Enviada";
    public DateTime DataEnvio { get; set; } = DateTime.UtcNow;

    public Guid PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;

    public Guid ClinicaId { get; set; }
    public Clinica Clinica { get; set; } = null!;

    public Guid? ModeloId { get; set; }
    public ModeloMensagem? Modelo { get; set; }

    public Guid? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
