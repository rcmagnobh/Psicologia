using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Helpers;
using Psicare.Application.Interfaces;
using Psicare.Domain.Entities;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>
/// Serviço de agenda estilo calendário (Módulo 4).
/// </summary>
public class AgendaService : IAgendaService
{
    private readonly PsicareDbContext _context;

    public AgendaService(PsicareDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ConsultaDto>> ListarPorPeriodoAsync(Guid clinicaId, DateTime inicio, DateTime fim)
    {
        return await _context.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Psicologo)
            .Include(c => c.Servico)
            .Where(c => c.Paciente.ClinicaId == clinicaId && c.Ativo && c.DataHora >= inicio && c.DataHora <= fim)
            .OrderBy(c => c.DataHora)
            .Select(c => MapToDto(c))
            .ToListAsync();
    }

    public async Task<IEnumerable<ConsultaDto>> ObterConsultasDoDiaAsync(Guid clinicaId, DateTime data)
    {
        var inicio = data.Date;
        var fim = inicio.AddDays(1);
        return await ListarPorPeriodoAsync(clinicaId, inicio, fim);
    }

    public async Task<ConsultaDto?> ObterPorIdAsync(Guid id)
    {
        var consulta = await _context.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Psicologo)
            .Include(c => c.Servico)
            .FirstOrDefaultAsync(c => c.Id == id);
        return consulta == null ? null : MapToDto(consulta);
    }

    public async Task<ConsultaDto> AgendarAsync(ConsultaCreateDto dto)
    {
        var tipo = EnumHelper.ParseEnum(dto.Tipo, TipoConsulta.Presencial);
        var categoria = EnumHelper.ParseEnum(dto.Categoria, CategoriaConsulta.Paciente);

        var consulta = new Consulta
        {
            PacienteId = dto.PacienteId,
            PsicologoId = dto.PsicologoId,
            ServicoId = dto.ServicoId,
            DataHora = dto.DataHora,
            DuracaoMinutos = dto.DuracaoMinutos,
            Tipo = tipo,
            Categoria = categoria,
            Status = StatusConsulta.Agendada,
            Observacoes = dto.Observacoes,
            Cor = EnumHelper.GetCorConsulta(categoria, tipo)
        };

        _context.Consultas.Add(consulta);
        await _context.SaveChangesAsync();

        await _context.Entry(consulta).Reference(c => c.Paciente).LoadAsync();
        await _context.Entry(consulta).Reference(c => c.Psicologo).LoadAsync();
        await _context.Entry(consulta).Reference(c => c.Servico).LoadAsync();

        return MapToDto(consulta);
    }

    public async Task<ConsultaDto> AtualizarAsync(Guid id, ConsultaUpdateDto dto)
    {
        var consulta = await _context.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Psicologo)
            .Include(c => c.Servico)
            .FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new KeyNotFoundException("Consulta não encontrada.");

        consulta.DataHora = dto.DataHora;
        consulta.DuracaoMinutos = dto.DuracaoMinutos;
        consulta.Tipo = EnumHelper.ParseEnum(dto.Tipo, TipoConsulta.Presencial);
        consulta.Status = EnumHelper.ParseEnum(dto.Status, StatusConsulta.Agendada);
        consulta.Observacoes = dto.Observacoes;
        consulta.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(consulta);
    }

    public async Task ConfirmarAsync(Guid id)
    {
        var consulta = await _context.Consultas.FindAsync(id)
            ?? throw new KeyNotFoundException("Consulta não encontrada.");
        consulta.Status = StatusConsulta.Confirmada;
        consulta.ConfirmadaPeloPaciente = true;
        await _context.SaveChangesAsync();
    }

    public async Task CancelarAsync(Guid id, string? motivo)
    {
        var consulta = await _context.Consultas.FindAsync(id)
            ?? throw new KeyNotFoundException("Consulta não encontrada.");
        consulta.Status = StatusConsulta.Cancelada;
        consulta.Observacoes = motivo ?? consulta.Observacoes;
        await _context.SaveChangesAsync();
    }

    public async Task ReagendarAsync(Guid id, DateTime novaDataHora)
    {
        var consulta = await _context.Consultas.FindAsync(id)
            ?? throw new KeyNotFoundException("Consulta não encontrada.");
        consulta.DataHora = novaDataHora;
        consulta.Status = StatusConsulta.Reagendada;
        await _context.SaveChangesAsync();
    }

    private static ConsultaDto MapToDto(Consulta c) => new()
    {
        Id = c.Id,
        PacienteId = c.PacienteId,
        PacienteNome = c.Paciente?.Nome ?? "",
        PsicologoId = c.PsicologoId,
        PsicologoNome = c.Psicologo?.Nome ?? "",
        DataHora = c.DataHora,
        DuracaoMinutos = c.DuracaoMinutos,
        Tipo = c.Tipo.ToString(),
        Categoria = c.Categoria.ToString(),
        Status = EnumHelper.StatusConsultaToString(c.Status),
        Observacoes = c.Observacoes,
        ConfirmadaPeloPaciente = c.ConfirmadaPeloPaciente,
        Cor = c.Cor,
        ServicoNome = c.Servico?.Nome,
        ValorServico = c.Servico?.Valor
    };
}
