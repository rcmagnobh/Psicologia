using System.Text;
using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>Relatórios clínicos e financeiros (Módulo 8).</summary>
public class RelatorioService : IRelatorioService
{
    private readonly PsicareDbContext _context;

    public RelatorioService(PsicareDbContext context) => _context = context;

    public async Task<RelatorioCompletoDto> ObterRelatorioCompletoAsync(Guid clinicaId, int mes, int ano)
    {
        return new RelatorioCompletoDto
        {
            Mes = mes,
            Ano = ano,
            Financeiro = await ObterFinanceiroAsync(clinicaId, mes, ano),
            Pacientes = await ObterPacientesAsync(clinicaId, mes, ano),
            Atendimentos = await ObterAtendimentosAsync(clinicaId, mes, ano)
        };
    }

    public async Task<RelatorioFinanceiroDto> ObterFinanceiroAsync(Guid clinicaId, int mes, int ano)
    {
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        var receita = await _context.Pagamentos
            .Include(p => p.Paciente)
            .Where(p => p.Paciente.ClinicaId == clinicaId && p.Status == StatusPagamento.Pago
                && p.DataPagamento >= inicio && p.DataPagamento < fim)
            .SumAsync(p => p.ValorPago ?? p.Valor);

        var despesa = await _context.Despesas
            .Where(d => d.ClinicaId == clinicaId && d.Status == StatusPagamento.Pago
                && d.DataPagamento >= inicio && d.DataPagamento < fim)
            .SumAsync(d => d.Valor);

        var receitaPorMes = new List<RelatorioItemDto>();
        for (int i = 5; i >= 0; i--)
        {
            var m = inicio.AddMonths(-i);
            var mi = new DateTime(m.Year, m.Month, 1);
            var mf = mi.AddMonths(1);
            receitaPorMes.Add(new RelatorioItemDto
            {
                Label = mi.ToString("MMM/yy"),
                Valor = await _context.Pagamentos
                    .Include(p => p.Paciente)
                    .Where(p => p.Paciente.ClinicaId == clinicaId && p.Status == StatusPagamento.Pago
                        && p.DataPagamento >= mi && p.DataPagamento < mf)
                    .SumAsync(p => p.ValorPago ?? p.Valor)
            });
        }

        return new RelatorioFinanceiroDto
        {
            Receita = receita,
            Despesa = despesa,
            Lucro = receita - despesa,
            PagamentosRecebidos = await _context.Pagamentos.Include(p => p.Paciente)
                .CountAsync(p => p.Paciente.ClinicaId == clinicaId && p.Status == StatusPagamento.Pago && p.DataPagamento >= inicio && p.DataPagamento < fim),
            PagamentosPendentes = await _context.Pagamentos.Include(p => p.Paciente)
                .CountAsync(p => p.Paciente.ClinicaId == clinicaId && (p.Status == StatusPagamento.Pendente || p.Status == StatusPagamento.Atrasado)),
            ReceitaPorMes = receitaPorMes
        };
    }

    public async Task<RelatorioPacientesDto> ObterPacientesAsync(Guid clinicaId, int mes, int ano)
    {
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);
        var limite90 = DateTime.Today.AddDays(-90);

        var total = await _context.Pacientes.CountAsync(p => p.ClinicaId == clinicaId && p.Ativo);
        var novos = await _context.Pacientes.CountAsync(p => p.ClinicaId == clinicaId && p.DataCriacao >= inicio && p.DataCriacao < fim);
        var ativos = await _context.Pacientes.CountAsync(p => p.ClinicaId == clinicaId && p.Ativo
            && p.Consultas.Any(c => c.DataHora >= limite90 && c.Status == StatusConsulta.Realizada));
        var inativos = total - ativos;

        var novosPorMes = new List<RelatorioItemDto>();
        for (int i = 5; i >= 0; i--)
        {
            var m = inicio.AddMonths(-i);
            var mi = new DateTime(m.Year, m.Month, 1);
            var mf = mi.AddMonths(1);
            novosPorMes.Add(new RelatorioItemDto
            {
                Label = mi.ToString("MMM/yy"),
                Valor = await _context.Pacientes.CountAsync(p => p.ClinicaId == clinicaId && p.DataCriacao >= mi && p.DataCriacao < mf)
            });
        }

        return new RelatorioPacientesDto
        {
            Total = total, Novos = novos, Ativos = ativos, Inativos = inativos, NovosPorMes = novosPorMes
        };
    }

    public async Task<RelatorioAtendimentosDto> ObterAtendimentosAsync(Guid clinicaId, int mes, int ano)
    {
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        var consultas = _context.Consultas.Include(c => c.Paciente).Include(c => c.Psicologo)
            .Where(c => c.Paciente.ClinicaId == clinicaId && c.DataHora >= inicio && c.DataHora < fim);

        var total = await consultas.CountAsync();
        var realizados = await consultas.CountAsync(c => c.Status == StatusConsulta.Realizada);
        var cancelados = await consultas.CountAsync(c => c.Status == StatusConsulta.Cancelada);
        var faltas = await consultas.CountAsync(c => c.Status == StatusConsulta.Faltou);

        var porMes = new List<RelatorioItemDto>();
        for (int i = 5; i >= 0; i--)
        {
            var m = inicio.AddMonths(-i);
            var mi = new DateTime(m.Year, m.Month, 1);
            var mf = mi.AddMonths(1);
            porMes.Add(new RelatorioItemDto
            {
                Label = mi.ToString("MMM/yy"),
                Valor = await _context.Consultas.Include(c => c.Paciente)
                    .CountAsync(c => c.Paciente.ClinicaId == clinicaId && c.Status == StatusConsulta.Realizada
                        && c.DataHora >= mi && c.DataHora < mf)
            });
        }

        var horarios = await consultas
            .Where(c => c.Status == StatusConsulta.Realizada || c.Status == StatusConsulta.Confirmada)
            .GroupBy(c => c.DataHora.Hour)
            .Select(g => new RelatorioItemDto { Label = g.Key + "h", Valor = g.Count() })
            .OrderByDescending(h => h.Valor)
            .Take(5)
            .ToListAsync();

        var psicologos = await _context.Usuarios
            .Where(u => u.ClinicaId == clinicaId && u.Perfil == PerfilUsuario.Psicologo)
            .ToListAsync();

        var porPsicologo = new List<RelatorioPsicologoDto>();
        foreach (var ps in psicologos)
        {
            var cons = await _context.Consultas
                .Where(c => c.PsicologoId == ps.Id && c.DataHora >= inicio && c.DataHora < fim)
                .ToListAsync();
            var receita = await _context.Pagamentos.Include(p => p.Paciente)
                .Where(p => p.Paciente.ClinicaId == clinicaId && p.DataPagamento >= inicio && p.DataPagamento < fim
                    && cons.Select(c => c.PacienteId).Contains(p.PacienteId) && p.Status == StatusPagamento.Pago)
                .SumAsync(p => p.ValorPago ?? p.Valor);

            porPsicologo.Add(new RelatorioPsicologoDto
            {
                Nome = ps.Nome,
                Quantidade = cons.Count(c => c.Status == StatusConsulta.Realizada),
                Receita = receita,
                TempoMedioMinutos = cons.Any() ? cons.Average(c => c.DuracaoMinutos) : 0
            });
        }

        return new RelatorioAtendimentosDto
        {
            Total = total, Realizados = realizados, Cancelados = cancelados, Faltas = faltas,
            PorMes = porMes, HorariosMaisOcupados = horarios, PorPsicologo = porPsicologo
        };
    }

    public async Task<byte[]> ExportarCsvAsync(Guid clinicaId, string tipo, int mes, int ano)
    {
        var sb = new StringBuilder();
        switch (tipo.ToLower())
        {
            case "financeiro":
                var fin = await ObterFinanceiroAsync(clinicaId, mes, ano);
                sb.AppendLine("Relatório Financeiro");
                sb.AppendLine($"Receita;{fin.Receita:N2}");
                sb.AppendLine($"Despesa;{fin.Despesa:N2}");
                sb.AppendLine($"Lucro;{fin.Lucro:N2}");
                foreach (var item in fin.ReceitaPorMes)
                    sb.AppendLine($"{item.Label};{item.Valor:N2}");
                break;
            case "pacientes":
                var pac = await ObterPacientesAsync(clinicaId, mes, ano);
                sb.AppendLine("Relatório de Pacientes");
                sb.AppendLine($"Total;{pac.Total}");
                sb.AppendLine($"Novos;{pac.Novos}");
                sb.AppendLine($"Ativos;{pac.Ativos}");
                sb.AppendLine($"Inativos;{pac.Inativos}");
                break;
            default:
                var atd = await ObterAtendimentosAsync(clinicaId, mes, ano);
                sb.AppendLine("Relatório de Atendimentos");
                sb.AppendLine($"Total;{atd.Total}");
                sb.AppendLine($"Realizados;{atd.Realizados}");
                sb.AppendLine($"Cancelados;{atd.Cancelados}");
                sb.AppendLine($"Faltas;{atd.Faltas}");
                foreach (var ps in atd.PorPsicologo)
                    sb.AppendLine($"{ps.Nome};{ps.Quantidade};{ps.Receita:N2};{ps.TempoMedioMinutos:N0}");
                break;
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
