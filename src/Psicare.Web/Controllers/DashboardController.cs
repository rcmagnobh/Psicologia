using Microsoft.AspNetCore.Mvc;
using Psicare.Application.Interfaces;

namespace Psicare.Web.Controllers;

/// <summary>
/// Dashboard principal (Módulo 1) - indicadores clínicos e financeiros.
/// </summary>
public class DashboardController : BaseController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var dados = await _dashboardService.ObterDadosAsync(ClinicaId);
        return View(dados);
    }
}
