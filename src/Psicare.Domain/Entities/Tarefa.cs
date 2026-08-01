using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Tarefa/pendência do sistema (Módulo 11).
/// </summary>
public class Tarefa : BaseEntity
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime? DataLimite { get; set; }
    public PrioridadeTarefa Prioridade { get; set; } = PrioridadeTarefa.Media;
    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;

    public Guid? ResponsavelId { get; set; }
    public Usuario? Responsavel { get; set; }

    public Guid? PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
}
