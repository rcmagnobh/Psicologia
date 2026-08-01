using Microsoft.EntityFrameworkCore;
using Psicare.Application.DTOs;
using Psicare.Application.Interfaces;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure.Services;

/// <summary>
/// Implementação do Dashboard (Módulo 1) com indicadores clínicos e financeiros.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly PsicareDbContext _context;

    public DashboardService(PsicareDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> ObterDadosAsync(Guid clinicaId)
    {
        var hoje = DateTime.Today;
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);
        var fimMes = inicioMes.AddMonths(1);

        var pacientes = _context.Pacientes.Where(p => p.ClinicaId == clinicaId && p.Ativo);
        var consultas = _context.Consultas
            .Include(c => c.Paciente)
            .Where(c => c.Paciente.ClinicaId == clinicaId && c.Ativo);

        var pagamentos = _context.Pagamentos
            .Include(p => p.Paciente)
            .Where(p => p.Paciente.ClinicaId == clinicaId && p.Ativo);

        // Indicadores principais
        var dto = new DashboardDto
        {
            TotalPacientes = await pacientes.CountAsync(),
            ConsultasDoDia = await consultas.CountAsync(c => c.DataHora.Date == hoje),
            PagamentosPendentes = await pagamentos.CountAsync(p => p.Status == StatusPagamento.Pendente || p.Status == StatusPagamento.Atrasado),
            ReceitaDoMes = await pagamentos
                .Where(p => p.Status == StatusPagamento.Pago && p.DataPagamento >= inicioMes && p.DataPagamento < fimMes)
                .SumAsync(p => p.ValorPago ?? p.Valor),
            PacientesNovos = await pacientes.CountAsync(p => p.DataCriacao >= inicioMes)
        };

        // Próximas consultas (próximos 7 dias)
        dto.ProximasConsultas = await consultas
            .Where(c => c.DataHora >= hoje && c.DataHora <= hoje.AddDays(7)
                && c.Status != StatusConsulta.Cancelada)
            .OrderBy(c => c.DataHora)
            .Take(10)
            .Select(c => new ConsultaResumoDto
            {
                Id = c.Id,
                PacienteNome = c.Paciente.Nome,
                DataHora = c.DataHora,
                Tipo = c.Tipo.ToString(),
                Status = c.Status.ToString()
            }).ToListAsync();

        // Aniversariantes do mês
        dto.Aniversariantes = await pacientes
            .Where(p => p.DataNascimento.HasValue && p.DataNascimento.Value.Month == hoje.Month)
            .Select(p => new PacienteResumoDto
            {
                Id = p.Id,
                Nome = p.Nome,
                DataNascimento = p.DataNascimento,
                Idade = p.DataNascimento.HasValue ? hoje.Year - p.DataNascimento.Value.Year : 0
            }).ToListAsync();

        // Alertas inteligentes
        var pacientesSemConsulta = await pacientes
            .Where(p => !p.Consultas.Any(c => c.DataHora >= hoje.AddDays(-90) && c.Status == StatusConsulta.Realizada))
            .CountAsync();

        if (pacientesSemConsulta > 0)
            dto.Alertas.Add(new AlertaDto { Tipo = "Adesão", Mensagem = $"{pacientesSemConsulta} paciente(s) sem consulta há 90+ dias", Severidade = "warning" });

        var pagamentosAtrasados = await pagamentos.CountAsync(p => p.Status == StatusPagamento.Atrasado);
        if (pagamentosAtrasados > 0)
            dto.Alertas.Add(new AlertaDto { Tipo = "Financeiro", Mensagem = $"{pagamentosAtrasados} pagamento(s) em atraso", Severidade = "danger" });

        // Gráficos - últimos 6 meses
        for (int i = 5; i >= 0; i--)
        {
            var mes = hoje.AddMonths(-i);
            var ini = new DateTime(mes.Year, mes.Month, 1);
            var fim = ini.AddMonths(1);
            var label = ini.ToString("MMM/yy");

            dto.AtendimentosPorMes.Add(new GraficoItemDto
            {
                Label = label,
                Valor = await consultas.CountAsync(c => c.Status == StatusConsulta.Realizada && c.DataHora >= ini && c.DataHora < fim)
            });

            dto.ReceitaMensal.Add(new GraficoItemDto
            {
                Label = label,
                Valor = await pagamentos
                    .Where(p => p.Status == StatusPagamento.Pago && p.DataPagamento >= ini && p.DataPagamento < fim)
                    .SumAsync(p => p.ValorPago ?? p.Valor)
            });

            dto.FaltasPorMes.Add(new GraficoItemDto
            {
                Label = label,
                Valor = await consultas.CountAsync(c => c.Status == StatusConsulta.Faltou && c.DataHora >= ini && c.DataHora < fim)
            });
        }

        return dto;
    }
}
