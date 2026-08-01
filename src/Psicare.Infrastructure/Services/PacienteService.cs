using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Helpers;
using Psicare.Application.Interfaces;
using Psicare.Domain.Entities;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>
/// Serviço de gestão de pacientes (Módulo 2).
/// </summary>
public class PacienteService : IPacienteService
{
    private readonly PsicareDbContext _context;

    public PacienteService(PsicareDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PacienteDto>> ListarAsync(Guid clinicaId, string? busca = null)
    {
        var query = _context.Pacientes.Where(p => p.ClinicaId == clinicaId && p.Ativo);

        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(p => p.Nome.Contains(busca) || (p.CPF != null && p.CPF.Contains(busca)) || (p.Email != null && p.Email.Contains(busca)));

        var pacientes = await query.OrderBy(p => p.Nome).ToListAsync();
        return pacientes.Select(MapToDto);
    }

    public async Task<PacienteDto?> ObterPorIdAsync(Guid id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        return paciente == null ? null : MapToDto(paciente);
    }

    public async Task<PacienteDto> CriarAsync(PacienteCreateDto dto, Guid clinicaId)
    {
        var paciente = new Paciente
        {
            ClinicaId = clinicaId,
            Nome = dto.Nome,
            CPF = dto.CPF,
            RG = dto.RG,
            Sexo = EnumHelper.ParseEnum(dto.Sexo, Sexo.NaoInformado),
            DataNascimento = dto.DataNascimento,
            EstadoCivil = EnumHelper.ParseEnum(dto.EstadoCivil, EstadoCivil.NaoInformado),
            Profissao = dto.Profissao,
            Escolaridade = dto.Escolaridade,
            Telefone = dto.Telefone,
            WhatsApp = dto.WhatsApp,
            Email = dto.Email,
            CEP = dto.CEP,
            Rua = dto.Rua,
            Numero = dto.Numero,
            Bairro = dto.Bairro,
            Cidade = dto.Cidade,
            Estado = dto.Estado,
            Convenio = dto.Convenio,
            Indicacao = dto.Indicacao,
            Observacoes = dto.Observacoes,
            ConsentimentoLGPD = dto.ConsentimentoLGPD,
            DataConsentimentoLGPD = dto.ConsentimentoLGPD ? DateTime.UtcNow : null
        };

        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();
        return MapToDto(paciente);
    }

    public async Task<PacienteDto> AtualizarAsync(Guid id, PacienteUpdateDto dto)
    {
        var paciente = await _context.Pacientes.FindAsync(id)
            ?? throw new KeyNotFoundException("Paciente não encontrado.");

        paciente.Nome = dto.Nome;
        paciente.CPF = dto.CPF;
        paciente.RG = dto.RG;
        paciente.Sexo = EnumHelper.ParseEnum(dto.Sexo, Sexo.NaoInformado);
        paciente.DataNascimento = dto.DataNascimento;
        paciente.EstadoCivil = EnumHelper.ParseEnum(dto.EstadoCivil, EstadoCivil.NaoInformado);
        paciente.Profissao = dto.Profissao;
        paciente.Escolaridade = dto.Escolaridade;
        paciente.Telefone = dto.Telefone;
        paciente.WhatsApp = dto.WhatsApp;
        paciente.Email = dto.Email;
        paciente.CEP = dto.CEP;
        paciente.Rua = dto.Rua;
        paciente.Numero = dto.Numero;
        paciente.Bairro = dto.Bairro;
        paciente.Cidade = dto.Cidade;
        paciente.Estado = dto.Estado;
        paciente.Convenio = dto.Convenio;
        paciente.Indicacao = dto.Indicacao;
        paciente.Observacoes = dto.Observacoes;
        paciente.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(paciente);
    }

    public async Task RemoverAsync(Guid id)
    {
        var paciente = await _context.Pacientes.FindAsync(id)
            ?? throw new KeyNotFoundException("Paciente não encontrado.");
        paciente.Ativo = false;
        paciente.DataAtualizacao = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<PacienteDto>> ObterAniversariantesAsync(Guid clinicaId, int mes)
    {
        var pacientes = await _context.Pacientes
            .Where(p => p.ClinicaId == clinicaId && p.Ativo && p.DataNascimento.HasValue && p.DataNascimento.Value.Month == mes)
            .OrderBy(p => p.DataNascimento!.Value.Day)
            .ToListAsync();
        return pacientes.Select(MapToDto);
    }

    private static PacienteDto MapToDto(Paciente p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        CPF = p.CPF,
        RG = p.RG,
        Sexo = EnumHelper.SexoToString(p.Sexo),
        DataNascimento = p.DataNascimento,
        Idade = p.DataNascimento.HasValue ? DateTime.Today.Year - p.DataNascimento.Value.Year : null,
        EstadoCivil = p.EstadoCivil.ToString(),
        Profissao = p.Profissao,
        Escolaridade = p.Escolaridade,
        Telefone = p.Telefone,
        WhatsApp = p.WhatsApp,
        Email = p.Email,
        CEP = p.CEP,
        Rua = p.Rua,
        Numero = p.Numero,
        Bairro = p.Bairro,
        Cidade = p.Cidade,
        Estado = p.Estado,
        FotoUrl = p.FotoUrl,
        Convenio = p.Convenio,
        Indicacao = p.Indicacao,
        Observacoes = p.Observacoes,
        ConsentimentoLGPD = p.ConsentimentoLGPD,
        DataCriacao = p.DataCriacao
    };
}
