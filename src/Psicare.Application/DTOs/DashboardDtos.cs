namespace Psicare.Application.DTOs;

/// <summary>DTOs do Dashboard (Módulo 1).</summary>

public class DashboardDto
{
    public int TotalPacientes { get; set; }
    public int ConsultasDoDia { get; set; }
    public int PagamentosPendentes { get; set; }
    public decimal ReceitaDoMes { get; set; }
    public int PacientesNovos { get; set; }
    public List<ConsultaResumoDto> ProximasConsultas { get; set; } = new();
    public List<PacienteResumoDto> Aniversariantes { get; set; } = new();
    public List<AlertaDto> Alertas { get; set; } = new();
    public List<GraficoItemDto> AtendimentosPorMes { get; set; } = new();
    public List<GraficoItemDto> ReceitaMensal { get; set; } = new();
    public List<GraficoItemDto> FaltasPorMes { get; set; } = new();
}

public class ConsultaResumoDto
{
    public Guid Id { get; set; }
    public string PacienteNome { get; set; } = string.Empty;
    public DateTime DataHora { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class PacienteResumoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime? DataNascimento { get; set; }
    public int Idade { get; set; }
}

public class AlertaDto
{
    public string Tipo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public string Severidade { get; set; } = "info";
}

public class GraficoItemDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}
