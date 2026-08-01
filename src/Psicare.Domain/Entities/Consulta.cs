using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Consulta agendada na agenda (Módulo 4).
/// Suporta visualizações dia/semana/mês, reagendamento e confirmação.
/// </summary>
public class Consulta : BaseEntity
{
    public DateTime DataHora { get; set; }
    public int DuracaoMinutos { get; set; } = 50;
    public TipoConsulta Tipo { get; set; } = TipoConsulta.Presencial;
    public CategoriaConsulta Categoria { get; set; } = CategoriaConsulta.Paciente;
    public StatusConsulta Status { get; set; } = StatusConsulta.Agendada;
    public string? Observacoes { get; set; }
    public bool LembreteEnviado { get; set; }
    public bool ConfirmadaPeloPaciente { get; set; }
    public string? Cor { get; set; }

    public Guid PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;

    public Guid PsicologoId { get; set; }
    public Usuario Psicologo { get; set; } = null!;

    public Guid? ServicoId { get; set; }
    public Servico? Servico { get; set; }

    public EvolucaoProntuario? Evolucao { get; set; }
    public Pagamento? Pagamento { get; set; }
}
