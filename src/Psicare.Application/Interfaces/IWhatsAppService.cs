using Psicare.Application.DTOs;

namespace Psicare.Application.Interfaces;

/// <summary>Serviço WhatsApp (Módulo 5).</summary>
public interface IWhatsAppService
{
    Task<WhatsAppDashboardDto> ObterDashboardAsync(Guid clinicaId);
    Task<IEnumerable<ModeloMensagemDto>> ListarModelosAsync(Guid clinicaId);
    Task<ModeloMensagemDto> CriarModeloAsync(ModeloMensagemCreateDto dto, Guid clinicaId);
    Task<string> PreviewMensagemAsync(Guid modeloId, Guid pacienteId);
    Task<MensagemHistoricoDto> EnviarMensagemAsync(EnviarMensagemDto dto, Guid clinicaId, Guid usuarioId);
    Task<IEnumerable<MensagemHistoricoDto>> ListarHistoricoAsync(Guid clinicaId);
}
