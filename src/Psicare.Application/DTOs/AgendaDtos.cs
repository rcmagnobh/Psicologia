namespace Psicare.Application.DTOs;

/// <summary>DTOs de Agenda (Módulo 4).</summary>

public class ConsultaDto
{
    public Guid Id { get; set; }
    public Guid PacienteId { get; set; }
    public string PacienteNome { get; set; } = string.Empty;
    public Guid PsicologoId { get; set; }
    public string PsicologoNome { get; set; } = string.Empty;
    public DateTime DataHora { get; set; }
    public int DuracaoMinutos { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Observacoes { get; set; }
    public bool ConfirmadaPeloPaciente { get; set; }
    public string? Cor { get; set; }
    public string? ServicoNome { get; set; }
    public decimal? ValorServico { get; set; }
}

public class ConsultaCreateDto
{
    public Guid PacienteId { get; set; }
    public Guid PsicologoId { get; set; }
    public DateTime DataHora { get; set; }
    public int DuracaoMinutos { get; set; } = 50;
    public string Tipo { get; set; } = "Presencial";
    public string Categoria { get; set; } = "Paciente";
    public string? Observacoes { get; set; }
    public Guid? ServicoId { get; set; }
}

public class ConsultaUpdateDto
{
    public DateTime DataHora { get; set; }
    public int DuracaoMinutos { get; set; } = 50;
    public string Tipo { get; set; } = "Presencial";
    public string Status { get; set; } = "Agendada";
    public string? Observacoes { get; set; }
}
