using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;
using Psicare.Domain.Entities;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>Integração WhatsApp — modelos, envio e histórico (Módulo 5).</summary>
public class WhatsAppService : IWhatsAppService
{
    private readonly PsicareDbContext _context;

    public WhatsAppService(PsicareDbContext context) => _context = context;

    public async Task<WhatsAppDashboardDto> ObterDashboardAsync(Guid clinicaId)
    {
        var hoje = DateTime.Today;
        var modelos = await ListarModelosAsync(clinicaId);
        var historico = await _context.MensagensWhatsApp
            .Include(m => m.Paciente)
            .Where(m => m.ClinicaId == clinicaId && m.Ativo)
            .OrderByDescending(m => m.DataEnvio)
            .Take(10)
            .Select(m => MapHistorico(m))
            .ToListAsync();

        return new WhatsAppDashboardDto
        {
            TotalModelos = modelos.Count(),
            MensagensEnviadas = await _context.MensagensWhatsApp.CountAsync(m => m.ClinicaId == clinicaId),
            MensagensHoje = await _context.MensagensWhatsApp.CountAsync(m => m.ClinicaId == clinicaId && m.DataEnvio.Date == hoje),
            Modelos = modelos.ToList(),
            UltimasMensagens = historico
        };
    }

    public async Task<IEnumerable<ModeloMensagemDto>> ListarModelosAsync(Guid clinicaId)
    {
        return await _context.ModelosMensagem
            .Where(m => m.ClinicaId == clinicaId && m.Ativo)
            .OrderBy(m => m.Nome)
            .Select(m => new ModeloMensagemDto
            {
                Id = m.Id, Nome = m.Nome, Assunto = m.Assunto,
                Corpo = m.Corpo, Tipo = m.Tipo, Automatico = m.Automatico
            }).ToListAsync();
    }

    public async Task<ModeloMensagemDto> CriarModeloAsync(ModeloMensagemCreateDto dto, Guid clinicaId)
    {
        var modelo = new ModeloMensagem
        {
            ClinicaId = clinicaId,
            Nome = dto.Nome,
            Assunto = dto.Assunto,
            Corpo = dto.Corpo,
            Tipo = dto.Tipo,
            Automatico = dto.Automatico
        };
        _context.ModelosMensagem.Add(modelo);
        await _context.SaveChangesAsync();
        return new ModeloMensagemDto
        {
            Id = modelo.Id, Nome = modelo.Nome, Assunto = modelo.Assunto,
            Corpo = modelo.Corpo, Tipo = modelo.Tipo, Automatico = modelo.Automatico
        };
    }

    public async Task<string> PreviewMensagemAsync(Guid modeloId, Guid pacienteId)
    {
        var modelo = await _context.ModelosMensagem.FindAsync(modeloId)
            ?? throw new KeyNotFoundException("Modelo não encontrado.");
        var paciente = await _context.Pacientes.FindAsync(pacienteId)
            ?? throw new KeyNotFoundException("Paciente não encontrado.");
        return SubstituirPlaceholders(modelo.Corpo, paciente);
    }

    public async Task<MensagemHistoricoDto> EnviarMensagemAsync(EnviarMensagemDto dto, Guid clinicaId, Guid usuarioId)
    {
        var paciente = await _context.Pacientes.FindAsync(dto.PacienteId)
            ?? throw new KeyNotFoundException("Paciente não encontrado.");

        var conteudo = dto.Conteudo;
        if (dto.ModeloId.HasValue)
        {
            var modelo = await _context.ModelosMensagem.FindAsync(dto.ModeloId.Value);
            if (modelo != null) conteudo = SubstituirPlaceholders(modelo.Corpo, paciente);
        }

        var telefone = paciente.WhatsApp ?? paciente.Telefone ?? "";
        var mensagem = new MensagemWhatsApp
        {
            ClinicaId = clinicaId,
            PacienteId = dto.PacienteId,
            ModeloId = dto.ModeloId,
            UsuarioId = usuarioId,
            Telefone = telefone,
            Conteudo = conteudo,
            Tipo = dto.Tipo,
            Status = string.IsNullOrEmpty(telefone) ? "Erro" : "Enviada",
            DataEnvio = DateTime.UtcNow
        };
        _context.MensagensWhatsApp.Add(mensagem);

        _context.InteracoesCRM.Add(new InteracaoCRM
        {
            PacienteId = dto.PacienteId,
            UsuarioId = usuarioId,
            Tipo = TipoInteracao.WhatsApp,
            Titulo = $"WhatsApp - {dto.Tipo}",
            Descricao = conteudo,
            DataInteracao = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        await _context.Entry(mensagem).Reference(m => m.Paciente).LoadAsync();
        return MapHistorico(mensagem);
    }

    public async Task<IEnumerable<MensagemHistoricoDto>> ListarHistoricoAsync(Guid clinicaId)
    {
        return await _context.MensagensWhatsApp
            .Include(m => m.Paciente)
            .Where(m => m.ClinicaId == clinicaId && m.Ativo)
            .OrderByDescending(m => m.DataEnvio)
            .Select(m => MapHistorico(m))
            .ToListAsync();
    }

    private static string SubstituirPlaceholders(string texto, Paciente paciente)
    {
        return texto
            .Replace("{nome}", paciente.Nome.Split(' ')[0])
            .Replace("{nome_completo}", paciente.Nome)
            .Replace("{data}", DateTime.Today.AddDays(1).ToString("dd/MM/yyyy"))
            .Replace("{hora}", "15:00");
    }

    private static MensagemHistoricoDto MapHistorico(MensagemWhatsApp m) => new()
    {
        Id = m.Id,
        PacienteNome = m.Paciente?.Nome ?? "",
        Telefone = m.Telefone,
        Tipo = m.Tipo,
        Status = m.Status,
        Conteudo = m.Conteudo,
        DataEnvio = m.DataEnvio
    };
}
