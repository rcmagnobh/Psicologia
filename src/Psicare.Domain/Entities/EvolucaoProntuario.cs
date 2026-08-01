using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Evolução do prontuário eletrônico (Módulo 3).
/// Cada atendimento gera um registro com anotações clínicas e plano terapêutico.
/// </summary>
public class EvolucaoProntuario : BaseEntity
{
    public DateTime Data { get; set; }
    public TimeSpan Hora { get; set; }
    public TipoConsulta Tipo { get; set; } = TipoConsulta.Presencial;

    /// <summary>Anotações clínicas da sessão.</summary>
    public string? Anotacoes { get; set; }

    /// <summary>Hipótese diagnóstica (CID ou descrição).</summary>
    public string? HipoteseDiagnostica { get; set; }

    /// <summary>Plano terapêutico definido.</summary>
    public string? PlanoTerapeutico { get; set; }

    /// <summary>Objetivos terapêuticos da sessão.</summary>
    public string? Objetivos { get; set; }

    /// <summary>Intervenções realizadas.</summary>
    public string? Intervencoes { get; set; }

    public string? Observacoes { get; set; }

    /// <summary>Resumo gerado por IA (funcionalidade inteligente).</summary>
    public string? ResumoIA { get; set; }

    /// <summary>Palavras-chave extraídas por IA.</summary>
    public string? PalavrasChaveIA { get; set; }

    public int Versao { get; set; } = 1;
    public bool AssinadoDigitalmente { get; set; }

    public Guid PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;

    public Guid PsicologoId { get; set; }
    public Usuario Psicologo { get; set; } = null!;

    public Guid? ConsultaId { get; set; }
    public Consulta? Consulta { get; set; }

    public ICollection<AnexoProntuario> Anexos { get; set; } = new List<AnexoProntuario>();
}
