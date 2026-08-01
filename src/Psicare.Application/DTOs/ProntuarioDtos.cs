namespace Psicare.Application.DTOs;

/// <summary>DTOs de Prontuário (Módulo 3).</summary>

public class EvolucaoDto
{
    public Guid Id { get; set; }
    public Guid PacienteId { get; set; }
    public string PacienteNome { get; set; } = string.Empty;
    public DateTime Data { get; set; }
    public string Hora { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Anotacoes { get; set; }
    public string? HipoteseDiagnostica { get; set; }
    public string? PlanoTerapeutico { get; set; }
    public string? Objetivos { get; set; }
    public string? Intervencoes { get; set; }
    public string? Observacoes { get; set; }
    public string? ResumoIA { get; set; }
    public string PsicologoNome { get; set; } = string.Empty;
    public int Versao { get; set; }
}

public class EvolucaoCreateDto
{
    public Guid PacienteId { get; set; }
    public DateTime Data { get; set; }
    public string Hora { get; set; } = "09:00";
    public string Tipo { get; set; } = "Presencial";
    public string? Anotacoes { get; set; }
    public string? HipoteseDiagnostica { get; set; }
    public string? PlanoTerapeutico { get; set; }
    public string? Objetivos { get; set; }
    public string? Intervencoes { get; set; }
    public string? Observacoes { get; set; }
    public Guid? ConsultaId { get; set; }
}

public class EvolucaoUpdateDto
{
    public string? Anotacoes { get; set; }
    public string? HipoteseDiagnostica { get; set; }
    public string? PlanoTerapeutico { get; set; }
    public string? Objetivos { get; set; }
    public string? Intervencoes { get; set; }
    public string? Observacoes { get; set; }
}
