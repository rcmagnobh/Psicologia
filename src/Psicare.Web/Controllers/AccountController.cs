using Microsoft.AspNetCore.Mvc;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;

namespace Psicare.Web.Controllers;

/// <summary>
/// Controller de autenticação - login e logout.
/// </summary>
public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("UsuarioId") != null)
            return RedirectToAction("Index", "Dashboard");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequestDto model)
    {
        var result = await _authService.AutenticarAsync(model);
        if (result == null)
        {
            ViewBag.Erro = "E-mail ou senha inválidos.";
            return View(model);
        }

        HttpContext.Session.SetString("UsuarioId", result.Usuario.Id.ToString());
        HttpContext.Session.SetString("UsuarioNome", result.Usuario.Nome);
        HttpContext.Session.SetString("ClinicaId", result.Usuario.ClinicaId.ToString());
        HttpContext.Session.SetString("ClinicaNome", result.Usuario.ClinicaNome);
        HttpContext.Session.SetString("Perfil", result.Usuario.Perfil);

        return RedirectToAction("Index", "Dashboard");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
