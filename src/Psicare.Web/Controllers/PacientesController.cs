using Microsoft.AspNetCore.Mvc;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;

namespace Psicare.Web.Controllers;

/// <summary>
/// Gestão de pacientes (Módulo 2).
/// </summary>
public class PacientesController : BaseController
{
    private readonly IPacienteService _pacienteService;

    public PacientesController(IPacienteService pacienteService)
    {
        _pacienteService = pacienteService;
    }

    public async Task<IActionResult> Index(string? busca)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var pacientes = await _pacienteService.ListarAsync(ClinicaId, busca);
        ViewBag.Busca = busca;
        return View(pacientes);
    }

    public IActionResult Criar()
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        return View(new PacienteCreateDto());
    }

    [HttpPost]
    public async Task<IActionResult> Criar(PacienteCreateDto model)
    {
        if (!ModelState.IsValid) return View(model);
        await _pacienteService.CriarAsync(model, ClinicaId);
        TempData["Sucesso"] = "Paciente cadastrado com sucesso!";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Detalhes(Guid id)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var paciente = await _pacienteService.ObterPorIdAsync(id);
        if (paciente == null) return NotFound();
        return View(paciente);
    }

    public async Task<IActionResult> Editar(Guid id)
    {
        ViewBag.UsuarioNome = UsuarioNome;
        ViewBag.ClinicaNome = ClinicaNome;
        var paciente = await _pacienteService.ObterPorIdAsync(id);
        if (paciente == null) return NotFound();

        var model = new PacienteUpdateDto
        {
            Nome = paciente.Nome, CPF = paciente.CPF, RG = paciente.RG,
            Sexo = paciente.Sexo, DataNascimento = paciente.DataNascimento,
            EstadoCivil = paciente.EstadoCivil, Profissao = paciente.Profissao,
            Escolaridade = paciente.Escolaridade, Telefone = paciente.Telefone,
            WhatsApp = paciente.WhatsApp, Email = paciente.Email,
            CEP = paciente.CEP, Rua = paciente.Rua, Numero = paciente.Numero,
            Bairro = paciente.Bairro, Cidade = paciente.Cidade, Estado = paciente.Estado,
            Convenio = paciente.Convenio, Indicacao = paciente.Indicacao,
            Observacoes = paciente.Observacoes, ConsentimentoLGPD = paciente.ConsentimentoLGPD
        };
        ViewBag.PacienteId = id;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(Guid id, PacienteUpdateDto model)
    {
        if (!ModelState.IsValid) { ViewBag.PacienteId = id; return View(model); }
        await _pacienteService.AtualizarAsync(id, model);
        TempData["Sucesso"] = "Paciente atualizado com sucesso!";
        return RedirectToAction("Detalhes", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(Guid id)
    {
        await _pacienteService.RemoverAsync(id);
        TempData["Sucesso"] = "Paciente removido com sucesso!";
        return RedirectToAction("Index");
    }
}
