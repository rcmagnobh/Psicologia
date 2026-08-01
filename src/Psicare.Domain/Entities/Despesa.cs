using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Despesa da clínica para controle de fluxo de caixa.
/// </summary>
public class Despesa : BaseEntity
{
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public string? Categoria { get; set; }
    public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Transferencia;
    public StatusPagamento Status { get; set; } = StatusPagamento.Pendente;
    public bool Recorrente { get; set; }

    public Guid ClinicaId { get; set; }
    public Clinica Clinica { get; set; } = null!;
}
