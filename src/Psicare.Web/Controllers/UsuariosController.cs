using Microsoft.AspNetCore.Mvc;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;

namespace Psicare.Web.Controllers;

/// <summary>
/// Gestão de usuários do sistema (Módulo 15).
/// </summary>
public class UsuariosController : BaseController
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService) => _usuarioService = usuarioService;

    public async Task<IActionResult> Index(string? perfil)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        ViewBag.Perfil = perfil;
        var usuarios = await _usuarioService.ListarAsync(ClinicaId, perfil);
        return View(usuarios);
    }

    public IActionResult Criar()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        return View(new UsuarioCreateDto());
    }

    [HttpPost]
    public async Task<IActionResult> Criar(UsuarioCreateDto model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _usuarioService.CriarAsync(model, ClinicaId);
            TempData["Sucesso"] = "Usuário cadastrado com sucesso!";
            return RedirectToAction("Index");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    public async Task<IActionResult> Editar(Guid id)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var usuario = await _usuarioService.ObterPorIdAsync(id);
        if (usuario == null) return NotFound();

        var model = new UsuarioUpdateDto
        {
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Perfil,
            CRP = usuario.CRP,
            Telefone = usuario.Telefone,
            Ativo = usuario.Ativo
        };
        ViewBag.UsuarioId = id;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(Guid id, UsuarioUpdateDto model)
    {
        if (!ModelState.IsValid) { ViewBag.UsuarioId = id; return View(model); }
        try
        {
            await _usuarioService.AtualizarAsync(id, model);
            TempData["Sucesso"] = "Usuário atualizado com sucesso!";
            return RedirectToAction("Index");
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(Guid id)
    {
        await _usuarioService.RemoverAsync(id);
        TempData["Sucesso"] = "Usuário desativado com sucesso!";
        return RedirectToAction("Index");
    }
}
