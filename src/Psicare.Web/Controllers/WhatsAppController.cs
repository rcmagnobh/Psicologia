using Microsoft.AspNetCore.Mvc;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;

namespace Psicare.Web.Controllers;

/// <summary>
/// Integração WhatsApp — modelos, envio e histórico (Módulo 5).
/// </summary>
public class WhatsAppController : BaseController
{
    private readonly IWhatsAppService _whatsAppService;
    private readonly IPacienteService _pacienteService;

    public WhatsAppController(IWhatsAppService whatsAppService, IPacienteService pacienteService)
    {
        _whatsAppService = whatsAppService;
        _pacienteService = pacienteService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var dashboard = await _whatsAppService.ObterDashboardAsync(ClinicaId);
        return View(dashboard);
    }

    public async Task<IActionResult> Modelos()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var modelos = await _whatsAppService.ListarModelosAsync(ClinicaId);
        return View(modelos);
    }

    public IActionResult CriarModelo()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        return View(new ModeloMensagemCreateDto());
    }

    [HttpPost]
    public async Task<IActionResult> CriarModelo(ModeloMensagemCreateDto model)
    {
        if (!ModelState.IsValid) return View(model);
        await _whatsAppService.CriarModeloAsync(model, ClinicaId);
        TempData["Sucesso"] = "Modelo de mensagem criado com sucesso!";
        return RedirectToAction("Modelos");
    }

    public async Task<IActionResult> Enviar()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        ViewBag.Pacientes = await _pacienteService.ListarAsync(ClinicaId);
        ViewBag.Modelos = await _whatsAppService.ListarModelosAsync(ClinicaId);
        return View(new EnviarMensagemDto());
    }

    [HttpPost]
    public async Task<IActionResult> Enviar(EnviarMensagemDto model)
    {
        ViewBag.Pacientes = await _pacienteService.ListarAsync(ClinicaId);
        ViewBag.Modelos = await _whatsAppService.ListarModelosAsync(ClinicaId);
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _whatsAppService.EnviarMensagemAsync(model, ClinicaId, UsuarioId);
            TempData["Sucesso"] = "Mensagem enviada com sucesso!";
            return RedirectToAction("Historico");
        }
        catch (KeyNotFoundException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    public async Task<IActionResult> Historico()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var historico = await _whatsAppService.ListarHistoricoAsync(ClinicaId);
        return View(historico);
    }

    [HttpGet]
    public async Task<IActionResult> Preview(Guid modeloId, Guid pacienteId)
    {
        try
        {
            var texto = await _whatsAppService.PreviewMensagemAsync(modeloId, pacienteId);
            return Content(texto, "text/plain");
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
