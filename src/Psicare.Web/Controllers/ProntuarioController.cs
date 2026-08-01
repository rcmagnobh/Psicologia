using Microsoft.AspNetCore.Mvc;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;
using Psicare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Psicare.Web.Controllers;

/// <summary>
/// Prontuário eletrônico (Módulo 3).
/// </summary>
public class ProntuarioController : BaseController
{
    private readonly IProntuarioService _prontuarioService;
    private readonly IPacienteService _pacienteService;
    private readonly PsicareDbContext _context;

    public ProntuarioController(IProntuarioService prontuarioService, IPacienteService pacienteService, PsicareDbContext context)
    {
        _prontuarioService = prontuarioService;
        _pacienteService = pacienteService;
        _context = context;
    }

    public async Task<IActionResult> Index(Guid? pacienteId)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        ViewBag.Pacientes = await _pacienteService.ListarAsync(ClinicaId);

        if (pacienteId.HasValue)
        {
            ViewBag.PacienteSelecionado = await _pacienteService.ObterPorIdAsync(pacienteId.Value);
            var evolucoes = await _prontuarioService.ListarPorPacienteAsync(pacienteId.Value);
            return View(evolucoes);
        }

        return View(Enumerable.Empty<EvolucaoDto>());
    }

    public async Task<IActionResult> NovaEvolucao(Guid pacienteId)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        ViewBag.Paciente = await _pacienteService.ObterPorIdAsync(pacienteId);
        return View(new EvolucaoCreateDto { PacienteId = pacienteId, Data = DateTime.Today, Hora = DateTime.Now.ToString("HH:mm") });
    }

    [HttpPost]
    public async Task<IActionResult> NovaEvolucao(EvolucaoCreateDto model)
    {
        await _prontuarioService.CriarAsync(model, UsuarioId);
        TempData["Sucesso"] = "Evolução registrada com sucesso!";
        return RedirectToAction("Index", new { pacienteId = model.PacienteId });
    }

    public async Task<IActionResult> Detalhes(Guid id)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var evolucao = await _prontuarioService.ObterPorIdAsync(id);
        if (evolucao == null) return NotFound();
        return View(evolucao);
    }

    [HttpPost]
    public async Task<IActionResult> GerarResumoIA(Guid id, Guid pacienteId)
    {
        var resumo = await _prontuarioService.GerarResumoIAAsync(id);
        TempData["Sucesso"] = "Resumo IA gerado com sucesso!";
        return RedirectToAction("Detalhes", new { id });
    }
}
