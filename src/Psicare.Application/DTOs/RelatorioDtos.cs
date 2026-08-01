namespace Psicare.Application.DTOs;

/// <summary>DTOs de Relatórios (Módulo 8).</summary>

public class RelatorioFinanceiroDto
{
    public decimal Receita { get; set; }
    public decimal Despesa { get; set; }
    public decimal Lucro { get; set; }
    public int PagamentosRecebidos { get; set; }
    public int PagamentosPendentes { get; set; }
    public List<RelatorioItemDto> ReceitaPorMes { get; set; } = new();
}

public class RelatorioPacientesDto
{
    public int Total { get; set; }
    public int Novos { get; set; }
    public int Ativos { get; set; }
    public int Inativos { get; set; }
    public List<RelatorioItemDto> NovosPorMes { get; set; } = new();
}

public class RelatorioAtendimentosDto
{
    public int Total { get; set; }
    public int Realizados { get; set; }
    public int Cancelados { get; set; }
    public int Faltas { get; set; }
    public List<RelatorioItemDto> PorMes { get; set; } = new();
    public List<RelatorioItemDto> HorariosMaisOcupados { get; set; } = new();
    public List<RelatorioPsicologoDto> PorPsicologo { get; set; } = new();
}

public class RelatorioPsicologoDto
{
    public string Nome { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Receita { get; set; }
    public double TempoMedioMinutos { get; set; }
}

public class RelatorioItemDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}

public class RelatorioCompletoDto
{
    public int Mes { get; set; }
    public int Ano { get; set; }
    public RelatorioFinanceiroDto Financeiro { get; set; } = new();
    public RelatorioPacientesDto Pacientes { get; set; } = new();
    public RelatorioAtendimentosDto Atendimentos { get; set; } = new();
}
