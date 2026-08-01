using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Helpers;
using Psicare.Application.Interfaces;
using Psicare.Domain.Entities;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>
/// Serviço financeiro - receitas, despesas e fluxo de caixa (Módulo 6).
/// </summary>
public class FinanceiroService : IFinanceiroService
{
    private readonly PsicareDbContext _context;

    public FinanceiroService(PsicareDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PagamentoDto>> ListarPagamentosAsync(Guid clinicaId, StatusPagamentoFiltro? filtro = null)
    {
        var query = _context.Pagamentos
            .Include(p => p.Paciente)
            .Where(p => p.Paciente.ClinicaId == clinicaId && p.Ativo);

        query = filtro switch
        {
            StatusPagamentoFiltro.Pendentes => query.Where(p => p.Status == StatusPagamento.Pendente),
            StatusPagamentoFiltro.Pagos => query.Where(p => p.Status == StatusPagamento.Pago),
            StatusPagamentoFiltro.Atrasados => query.Where(p => p.Status == StatusPagamento.Atrasado),
            _ => query
        };

        return await query.OrderByDescending(p => p.DataVencimento)
            .Select(p => new PagamentoDto
            {
                Id = p.Id,
                Descricao = p.Descricao,
                Valor = p.Valor,
                ValorPago = p.ValorPago,
                DataVencimento = p.DataVencimento,
                DataPagamento = p.DataPagamento,
                FormaPagamento = p.FormaPagamento.ToString(),
                Status = p.Status.ToString(),
                PacienteNome = p.Paciente.Nome,
                PacienteId = p.PacienteId
            }).ToListAsync();
    }

    public async Task<IEnumerable<DespesaDto>> ListarDespesasAsync(Guid clinicaId)
    {
        return await _context.Despesas
            .Where(d => d.ClinicaId == clinicaId && d.Ativo)
            .OrderByDescending(d => d.DataVencimento)
            .Select(d => new DespesaDto
            {
                Id = d.Id,
                Descricao = d.Descricao,
                Valor = d.Valor,
                DataVencimento = d.DataVencimento,
                DataPagamento = d.DataPagamento,
                Categoria = d.Categoria,
                Status = d.Status.ToString()
            }).ToListAsync();
    }

    public async Task<PagamentoDto> RegistrarPagamentoAsync(PagamentoCreateDto dto)
    {
        var pagamento = new Pagamento
        {
            PacienteId = dto.PacienteId,
            ServicoId = dto.ServicoId,
            ConsultaId = dto.ConsultaId,
            Descricao = dto.Descricao,
            Valor = dto.Valor,
            DataVencimento = dto.DataVencimento,
            FormaPagamento = EnumHelper.ParseEnum(dto.FormaPagamento, FormaPagamento.Pix),
            Status = StatusPagamento.Pendente
        };

        _context.Pagamentos.Add(pagamento);
        await _context.SaveChangesAsync();

        var paciente = await _context.Pacientes.FindAsync(dto.PacienteId);
        return new PagamentoDto
        {
            Id = pagamento.Id,
            Descricao = pagamento.Descricao,
            Valor = pagamento.Valor,
            DataVencimento = pagamento.DataVencimento,
            FormaPagamento = pagamento.FormaPagamento.ToString(),
            Status = pagamento.Status.ToString(),
            PacienteNome = paciente?.Nome ?? "",
            PacienteId = pagamento.PacienteId
        };
    }

    public async Task<PagamentoDto> BaixarPagamentoAsync(Guid id, PagamentoBaixaDto dto)
    {
        var pagamento = await _context.Pagamentos.Include(p => p.Paciente).FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new KeyNotFoundException("Pagamento não encontrado.");

        pagamento.ValorPago = dto.ValorPago;
        pagamento.DataPagamento = dto.DataPagamento;
        pagamento.FormaPagamento = EnumHelper.ParseEnum(dto.FormaPagamento, FormaPagamento.Pix);
        pagamento.Status = StatusPagamento.Pago;

        await _context.SaveChangesAsync();

        return new PagamentoDto
        {
            Id = pagamento.Id,
            Descricao = pagamento.Descricao,
            Valor = pagamento.Valor,
            ValorPago = pagamento.ValorPago,
            DataVencimento = pagamento.DataVencimento,
            DataPagamento = pagamento.DataPagamento,
            FormaPagamento = pagamento.FormaPagamento.ToString(),
            Status = pagamento.Status.ToString(),
            PacienteNome = pagamento.Paciente.Nome,
            PacienteId = pagamento.PacienteId
        };
    }

    public async Task<DespesaDto> RegistrarDespesaAsync(DespesaCreateDto dto, Guid clinicaId)
    {
        var despesa = new Despesa
        {
            ClinicaId = clinicaId,
            Descricao = dto.Descricao,
            Valor = dto.Valor,
            DataVencimento = dto.DataVencimento,
            Categoria = dto.Categoria,
            FormaPagamento = EnumHelper.ParseEnum(dto.FormaPagamento, FormaPagamento.Transferencia),
            Status = StatusPagamento.Pendente
        };

        _context.Despesas.Add(despesa);
        await _context.SaveChangesAsync();

        return new DespesaDto
        {
            Id = despesa.Id,
            Descricao = despesa.Descricao,
            Valor = despesa.Valor,
            DataVencimento = despesa.DataVencimento,
            Categoria = despesa.Categoria,
            Status = despesa.Status.ToString()
        };
    }

    public async Task<ResumoFinanceiroDto> ObterResumoAsync(Guid clinicaId, int mes, int ano)
    {
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        var receitas = await _context.Pagamentos
            .Include(p => p.Paciente)
            .Where(p => p.Paciente.ClinicaId == clinicaId && p.Status == StatusPagamento.Pago
                && p.DataPagamento >= inicio && p.DataPagamento < fim)
            .SumAsync(p => p.ValorPago ?? p.Valor);

        var despesas = await _context.Despesas
            .Where(d => d.ClinicaId == clinicaId && d.Status == StatusPagamento.Pago
                && d.DataPagamento >= inicio && d.DataPagamento < fim)
            .SumAsync(d => d.Valor);

        var pendentes = await _context.Pagamentos
            .Include(p => p.Paciente)
            .Where(p => p.Paciente.ClinicaId == clinicaId && (p.Status == StatusPagamento.Pendente || p.Status == StatusPagamento.Atrasado))
            .ToListAsync();

        return new ResumoFinanceiroDto
        {
            TotalReceitas = receitas,
            TotalDespesas = despesas,
            Lucro = receitas - despesas,
            PagamentosPendentes = pendentes.Count,
            ValorPendente = pendentes.Sum(p => p.Valor)
        };
    }

    public async Task<IEnumerable<ServicoDto>> ListarServicosAsync(Guid clinicaId)
    {
        return await _context.Servicos
            .Where(s => s.ClinicaId == clinicaId && s.Ativo)
            .Select(s => new ServicoDto { Id = s.Id, Nome = s.Nome, Descricao = s.Descricao, Valor = s.Valor, DuracaoMinutos = s.DuracaoMinutos })
            .ToListAsync();
    }

    public async Task<ServicoDto> CriarServicoAsync(ServicoCreateDto dto, Guid clinicaId)
    {
        var servico = new Servico
        {
            ClinicaId = clinicaId,
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Valor = dto.Valor,
            DuracaoMinutos = dto.DuracaoMinutos
        };

        _context.Servicos.Add(servico);
        await _context.SaveChangesAsync();

        return new ServicoDto { Id = servico.Id, Nome = servico.Nome, Descricao = servico.Descricao, Valor = servico.Valor, DuracaoMinutos = servico.DuracaoMinutos };
    }
}
