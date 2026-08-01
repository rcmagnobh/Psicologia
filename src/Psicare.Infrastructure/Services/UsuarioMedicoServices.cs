using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Helpers;
using Psicare.Application.Interfaces;
using Psicare.Domain.Entities;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>Gestão de usuários do sistema (Módulo 15).</summary>
public class UsuarioService : IUsuarioService
{
    private readonly PsicareDbContext _context;

    public UsuarioService(PsicareDbContext context) => _context = context;

    public async Task<IEnumerable<UsuarioListDto>> ListarAsync(Guid clinicaId, string? perfil = null)
    {
        var query = _context.Usuarios.Where(u => u.ClinicaId == clinicaId);
        if (!string.IsNullOrWhiteSpace(perfil) && Enum.TryParse<PerfilUsuario>(perfil, true, out var p))
            query = query.Where(u => u.Perfil == p);

        return await query.OrderBy(u => u.Nome).Select(u => MapList(u)).ToListAsync();
    }

    public async Task<UsuarioListDto?> ObterPorIdAsync(Guid id)
    {
        var u = await _context.Usuarios.FindAsync(id);
        return u == null ? null : MapList(u);
    }

    public async Task<UsuarioListDto> CriarAsync(UsuarioCreateDto dto, Guid clinicaId)
    {
        if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
            throw new InvalidOperationException("E-mail já cadastrado.");

        var usuario = new Usuario
        {
            ClinicaId = clinicaId,
            Nome = dto.Nome,
            Email = dto.Email,
            SenhaHash = AuthService.HashSenha(dto.Senha),
            Perfil = EnumHelper.ParseEnum(dto.Perfil, PerfilUsuario.Psicologo),
            CRP = dto.CRP,
            Telefone = dto.Telefone
        };
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return MapList(usuario);
    }

    public async Task<UsuarioListDto> AtualizarAsync(Guid id, UsuarioUpdateDto dto)
    {
        var usuario = await _context.Usuarios.FindAsync(id)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        usuario.Nome = dto.Nome;
        usuario.Email = dto.Email;
        usuario.Perfil = EnumHelper.ParseEnum(dto.Perfil, PerfilUsuario.Psicologo);
        usuario.CRP = dto.CRP;
        usuario.Telefone = dto.Telefone;
        usuario.Ativo = dto.Ativo;
        usuario.DataAtualizacao = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(dto.Senha))
            usuario.SenhaHash = AuthService.HashSenha(dto.Senha);

        await _context.SaveChangesAsync();
        return MapList(usuario);
    }

    public async Task RemoverAsync(Guid id)
    {
        var usuario = await _context.Usuarios.FindAsync(id)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");
        usuario.Ativo = false;
        usuario.DataAtualizacao = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private static UsuarioListDto MapList(Usuario u) => new()
    {
        Id = u.Id, Nome = u.Nome, Email = u.Email, Perfil = u.Perfil.ToString(),
        CRP = u.CRP, Telefone = u.Telefone, UltimoAcesso = u.UltimoAcesso, Ativo = u.Ativo
    };
}

/// <summary>Cadastro de psicólogos/profissionais (CRP obrigatório).</summary>
public class MedicoService : IMedicoService
{
    private readonly PsicareDbContext _context;
    private readonly IUsuarioService _usuarioService;

    public MedicoService(PsicareDbContext context, IUsuarioService usuarioService)
    {
        _context = context;
        _usuarioService = usuarioService;
    }

    public async Task<IEnumerable<MedicoDto>> ListarAsync(Guid clinicaId)
    {
        var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var medicos = await _context.Usuarios
            .Where(u => u.ClinicaId == clinicaId && (u.Perfil == PerfilUsuario.Psicologo || u.Perfil == PerfilUsuario.Supervisor))
            .ToListAsync();

        return medicos.Select(u => new MedicoDto
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            CRP = u.CRP,
            Telefone = u.Telefone,
            Ativo = u.Ativo,
            TotalConsultas = _context.Consultas.Count(c => c.PsicologoId == u.Id && c.Status == StatusConsulta.Realizada),
            ConsultasMes = _context.Consultas.Count(c => c.PsicologoId == u.Id && c.DataHora >= inicioMes && c.Status == StatusConsulta.Realizada)
        }).OrderBy(m => m.Nome);
    }

    public async Task<MedicoDto?> ObterPorIdAsync(Guid id)
    {
        var u = await _context.Usuarios.FindAsync(id);
        if (u == null || (u.Perfil != PerfilUsuario.Psicologo && u.Perfil != PerfilUsuario.Supervisor)) return null;
        var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        return new MedicoDto
        {
            Id = u.Id, Nome = u.Nome, Email = u.Email, CRP = u.CRP, Telefone = u.Telefone, Ativo = u.Ativo,
            TotalConsultas = await _context.Consultas.CountAsync(c => c.PsicologoId == u.Id && c.Status == StatusConsulta.Realizada),
            ConsultasMes = await _context.Consultas.CountAsync(c => c.PsicologoId == u.Id && c.DataHora >= inicioMes && c.Status == StatusConsulta.Realizada)
        };
    }

    public async Task<MedicoDto> CriarAsync(MedicoCreateDto dto, Guid clinicaId)
    {
        var created = await _usuarioService.CriarAsync(new UsuarioCreateDto
        {
            Nome = dto.Nome, Email = dto.Email, Senha = dto.Senha,
            Perfil = "Psicologo", CRP = dto.CRP, Telefone = dto.Telefone
        }, clinicaId);
        return (await ObterPorIdAsync(created.Id))!;
    }

    public async Task<MedicoDto> AtualizarAsync(Guid id, MedicoUpdateDto dto)
    {
        await _usuarioService.AtualizarAsync(id, new UsuarioUpdateDto
        {
            Nome = dto.Nome, Email = dto.Email, Senha = dto.Senha,
            Perfil = "Psicologo", CRP = dto.CRP, Telefone = dto.Telefone, Ativo = dto.Ativo
        });
        return (await ObterPorIdAsync(id))!;
    }
}
