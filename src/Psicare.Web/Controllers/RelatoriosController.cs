using Microsoft.AspNetCore.Mvc;
using Psicare.Application.Interfaces;

namespace Psicare.Web.Controllers;

/// <summary>
/// Relatórios clínicos e financeiros (Módulo 8).
/// </summary>
public class RelatoriosController : BaseController
{
    private readonly IRelatorioService _relatorioService;

    public RelatoriosController(IRelatorioService relatorioService) => _relatorioService = relatorioService;

    public async Task<IActionResult> Index(int? mes, int? ano)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var m = mes ?? DateTime.Today.Month;
        var a = ano ?? DateTime.Today.Year;
        ViewBag.Mes = m;
        ViewBag.Ano = a;
        var relatorio = await _relatorioService.ObterRelatorioCompletoAsync(ClinicaId, m, a);
        return View(relatorio);
    }

    public async Task<IActionResult> Exportar(string tipo, int mes, int ano)
    {
        var bytes = await _relatorioService.ExportarCsvAsync(ClinicaId, tipo, mes, ano);
        var nome = $"relatorio_{tipo}_{mes:D2}_{ano}.csv";
        return File(bytes, "text/csv", nome);
    }
}
