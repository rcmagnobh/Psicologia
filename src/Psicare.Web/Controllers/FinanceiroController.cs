using Microsoft.AspNetCore.Mvc;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;

namespace Psicare.Web.Controllers;

/// <summary>
/// Módulo financeiro (Módulo 6).
/// </summary>
public class FinanceiroController : BaseController
{
    private readonly IFinanceiroService _financeiroService;
    private readonly IPacienteService _pacienteService;

    public FinanceiroController(IFinanceiroService financeiroService, IPacienteService pacienteService)
    {
        _financeiroService = financeiroService;
        _pacienteService = pacienteService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var resumo = await _financeiroService.ObterResumoAsync(ClinicaId, DateTime.Today.Month, DateTime.Today.Year);
        var pagamentos = await _financeiroService.ListarPagamentosAsync(ClinicaId);
        var despesas = await _financeiroService.ListarDespesasAsync(ClinicaId);
        ViewBag.Resumo = resumo;
        ViewBag.Despesas = despesas;
        return View(pagamentos);
    }

    public async Task<IActionResult> NovoPagamento()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        ViewBag.Pacientes = await _pacienteService.ListarAsync(ClinicaId);
        ViewBag.Servicos = await _financeiroService.ListarServicosAsync(ClinicaId);
        return View(new PagamentoCreateDto { DataVencimento = DateTime.Today.AddDays(7) });
    }

    [HttpPost]
    public async Task<IActionResult> NovoPagamento(PagamentoCreateDto model)
    {
        await _financeiroService.RegistrarPagamentoAsync(model);
        TempData["Sucesso"] = "Pagamento registrado!";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> BaixarPagamento(Guid id, PagamentoBaixaDto model)
    {
        await _financeiroService.BaixarPagamentoAsync(id, model);
        TempData["Sucesso"] = "Pagamento baixado com sucesso!";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Servicos()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var servicos = await _financeiroService.ListarServicosAsync(ClinicaId);
        return View(servicos);
    }

    [HttpPost]
    public async Task<IActionResult> CriarServico(ServicoCreateDto model)
    {
        await _financeiroService.CriarServicoAsync(model, ClinicaId);
        TempData["Sucesso"] = "Serviço criado!";
        return RedirectToAction("Servicos");
    }
}
