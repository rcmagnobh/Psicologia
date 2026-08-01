using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>
/// Serviço de autenticação com hash SHA256 (MVP).
/// Em produção, utilizar BCrypt ou ASP.NET Identity.
/// </summary>
public class AuthService : IAuthService
{
    private readonly PsicareDbContext _context;

    public AuthService(PsicareDbContext context)
    {
        _context = context;
    }

    public async Task<LoginResponseDto?> AutenticarAsync(LoginRequestDto request)
    {
        var senhaHash = HashSenha(request.Senha);
        var usuario = await _context.Usuarios
            .Include(u => u.Clinica)
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.SenhaHash == senhaHash && u.Ativo);

        if (usuario == null) return null;

        usuario.UltimoAcesso = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new LoginResponseDto
        {
            Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
            Expiracao = DateTime.UtcNow.AddHours(8),
            Usuario = MapUsuario(usuario)
        };
    }

    public async Task<UsuarioDto?> ObterUsuarioPorIdAsync(Guid id)
    {
        var usuario = await _context.Usuarios.Include(u => u.Clinica).FirstOrDefaultAsync(u => u.Id == id);
        return usuario == null ? null : MapUsuario(usuario);
    }

    /// <summary>Gera hash SHA256 da senha para armazenamento seguro.</summary>
    public static string HashSenha(string senha)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha));
        return Convert.ToHexString(bytes).ToLower();
    }

    private static UsuarioDto MapUsuario(Domain.Entities.Usuario u) => new()
    {
        Id = u.Id,
        Nome = u.Nome,
        Email = u.Email,
        Perfil = u.Perfil.ToString(),
        CRP = u.CRP,
        ClinicaId = u.ClinicaId,
        ClinicaNome = u.Clinica?.Nome ?? ""
    };
}
