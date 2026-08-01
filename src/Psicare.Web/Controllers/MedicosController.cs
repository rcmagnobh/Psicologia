using Microsoft.AspNetCore.Mvc;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;

namespace Psicare.Web.Controllers;

/// <summary>
/// Cadastro de psicólogos e profissionais (CRP).
/// </summary>
public class MedicosController : BaseController
{
    private readonly IMedicoService _medicoService;

    public MedicosController(IMedicoService medicoService) => _medicoService = medicoService;

    public async Task<IActionResult> Index()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var medicos = await _medicoService.ListarAsync(ClinicaId);
        return View(medicos);
    }

    public IActionResult Criar()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        return View(new MedicoCreateDto());
    }

    [HttpPost]
    public async Task<IActionResult> Criar(MedicoCreateDto model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _medicoService.CriarAsync(model, ClinicaId);
            TempData["Sucesso"] = "Profissional cadastrado com sucesso!";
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
        var medico = await _medicoService.ObterPorIdAsync(id);
        if (medico == null) return NotFound();

        var model = new MedicoUpdateDto
        {
            Nome = medico.Nome,
            Email = medico.Email,
            CRP = medico.CRP ?? "",
            Telefone = medico.Telefone,
            Ativo = medico.Ativo
        };
        ViewBag.MedicoId = id;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(Guid id, MedicoUpdateDto model)
    {
        if (!ModelState.IsValid) { ViewBag.MedicoId = id; return View(model); }
        await _medicoService.AtualizarAsync(id, model);
        TempData["Sucesso"] = "Profissional atualizado com sucesso!";
        return RedirectToAction("Index");
    }
}
