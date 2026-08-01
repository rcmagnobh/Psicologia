using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Helpers;
using Psicare.Application.Interfaces;
using Psicare.Domain.Entities;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>
/// Serviço de prontuário eletrônico (Módulo 3).
/// </summary>
public class ProntuarioService : IProntuarioService
{
    private readonly PsicareDbContext _context;

    public ProntuarioService(PsicareDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EvolucaoDto>> ListarPorPacienteAsync(Guid pacienteId)
    {
        return await _context.Evolucoes
            .Include(e => e.Paciente)
            .Include(e => e.Psicologo)
            .Where(e => e.PacienteId == pacienteId && e.Ativo)
            .OrderByDescending(e => e.Data)
            .Select(e => MapToDto(e))
            .ToListAsync();
    }

    public async Task<EvolucaoDto?> ObterPorIdAsync(Guid id)
    {
        var evolucao = await _context.Evolucoes
            .Include(e => e.Paciente)
            .Include(e => e.Psicologo)
            .FirstOrDefaultAsync(e => e.Id == id);
        return evolucao == null ? null : MapToDto(evolucao);
    }

    public async Task<EvolucaoDto> CriarAsync(EvolucaoCreateDto dto, Guid psicologoId)
    {
        var horaParts = dto.Hora.Split(':');
        var hora = new TimeSpan(int.Parse(horaParts[0]), horaParts.Length > 1 ? int.Parse(horaParts[1]) : 0, 0);

        var evolucao = new EvolucaoProntuario
        {
            PacienteId = dto.PacienteId,
            PsicologoId = psicologoId,
            ConsultaId = dto.ConsultaId,
            Data = dto.Data,
            Hora = hora,
            Tipo = EnumHelper.ParseEnum(dto.Tipo, TipoConsulta.Presencial),
            Anotacoes = dto.Anotacoes,
            HipoteseDiagnostica = dto.HipoteseDiagnostica,
            PlanoTerapeutico = dto.PlanoTerapeutico,
            Objetivos = dto.Objetivos,
            Intervencoes = dto.Intervencoes,
            Observacoes = dto.Observacoes
        };

        _context.Evolucoes.Add(evolucao);
        await _context.SaveChangesAsync();

        await _context.Entry(evolucao).Reference(e => e.Paciente).LoadAsync();
        await _context.Entry(evolucao).Reference(e => e.Psicologo).LoadAsync();

        return MapToDto(evolucao);
    }

    public async Task<EvolucaoDto> AtualizarAsync(Guid id, EvolucaoUpdateDto dto)
    {
        var evolucao = await _context.Evolucoes
            .Include(e => e.Paciente)
            .Include(e => e.Psicologo)
            .FirstOrDefaultAsync(e => e.Id == id)
            ?? throw new KeyNotFoundException("Evolução não encontrada.");

        evolucao.Versao++;
        evolucao.Anotacoes = dto.Anotacoes;
        evolucao.HipoteseDiagnostica = dto.HipoteseDiagnostica;
        evolucao.PlanoTerapeutico = dto.PlanoTerapeutico;
        evolucao.Objetivos = dto.Objetivos;
        evolucao.Intervencoes = dto.Intervencoes;
        evolucao.Observacoes = dto.Observacoes;
        evolucao.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(evolucao);
    }

    /// <summary>
    /// Gera resumo automático simulando IA (MVP).
    /// Em produção, integrar com OpenAI API.
    /// </summary>
    public async Task<string> GerarResumoIAAsync(Guid evolucaoId)
    {
        var evolucao = await _context.Evolucoes.FindAsync(evolucaoId)
            ?? throw new KeyNotFoundException("Evolução não encontrada.");

        var resumo = $"Resumo da sessão ({evolucao.Data:dd/MM/yyyy}): " +
                     $"Paciente compareceu para sessão {evolucao.Tipo.ToString().ToLower()}. " +
                     (string.IsNullOrEmpty(evolucao.Anotacoes) ? "Sem anotações registradas." : $"Principais pontos: {evolucao.Anotacoes[..Math.Min(200, evolucao.Anotacoes.Length)]}...") +
                     (string.IsNullOrEmpty(evolucao.Objetivos) ? "" : $" Objetivos: {evolucao.Objetivos}.");

        evolucao.ResumoIA = resumo;
        evolucao.PalavrasChaveIA = "sessão, evolução, acompanhamento";
        await _context.SaveChangesAsync();

        return resumo;
    }

    private static EvolucaoDto MapToDto(EvolucaoProntuario e) => new()
    {
        Id = e.Id,
        PacienteId = e.PacienteId,
        PacienteNome = e.Paciente?.Nome ?? "",
        Data = e.Data,
        Hora = e.Hora.ToString(@"hh\:mm"),
        Tipo = e.Tipo.ToString(),
        Anotacoes = e.Anotacoes,
        HipoteseDiagnostica = e.HipoteseDiagnostica,
        PlanoTerapeutico = e.PlanoTerapeutico,
        Objetivos = e.Objetivos,
        Intervencoes = e.Intervencoes,
        Observacoes = e.Observacoes,
        ResumoIA = e.ResumoIA,
        PsicologoNome = e.Psicologo?.Nome ?? "",
        Versao = e.Versao
    };
}
