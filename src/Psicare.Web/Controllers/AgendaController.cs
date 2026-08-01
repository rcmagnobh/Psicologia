using Microsoft.AspNetCore.Mvc;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;
using Psicare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Psicare.Web.Controllers;

/// <summary>
/// Agenda de consultas (Módulo 4).
/// </summary>
public class AgendaController : BaseController
{
    private readonly IAgendaService _agendaService;
    private readonly IPacienteService _pacienteService;
    private readonly IFinanceiroService _financeiroService;
    private readonly PsicareDbContext _context;

    public AgendaController(IAgendaService agendaService, IPacienteService pacienteService, IFinanceiroService financeiroService, PsicareDbContext context)
    {
        _agendaService = agendaService;
        _pacienteService = pacienteService;
        _financeiroService = financeiroService;
        _context = context;
    }

    public async Task<IActionResult> Index(DateTime? data)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var dia = data ?? DateTime.Today;
        ViewBag.DataSelecionada = dia;

        var inicioSemana = dia.AddDays(-(int)dia.DayOfWeek);
        var fimSemana = inicioSemana.AddDays(7);
        var consultas = await _agendaService.ListarPorPeriodoAsync(ClinicaId, inicioSemana, fimSemana);
        return View(consultas);
    }

    public async Task<IActionResult> Agendar()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        ViewBag.Pacientes = await _pacienteService.ListarAsync(ClinicaId);
        ViewBag.Psicologos = await _context.Usuarios.Where(u => u.ClinicaId == ClinicaId && u.Ativo).ToListAsync();
        ViewBag.Servicos = await _financeiroService.ListarServicosAsync(ClinicaId);
        return View(new ConsultaCreateDto { DataHora = DateTime.Today.AddHours(9), PsicologoId = UsuarioId });
    }

    [HttpPost]
    public async Task<IActionResult> Agendar(ConsultaCreateDto model)
    {
        await _agendaService.AgendarAsync(model);
        TempData["Sucesso"] = "Consulta agendada com sucesso!";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Confirmar(Guid id)
    {
        await _agendaService.ConfirmarAsync(id);
        TempData["Sucesso"] = "Consulta confirmada!";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Cancelar(Guid id, string? motivo)
    {
        await _agendaService.CancelarAsync(id, motivo);
        TempData["Sucesso"] = "Consulta cancelada.";
        return RedirectToAction("Index");
    }
}
