using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Registro de pagamento/receita (Módulo 6 e 7 - Financeiro/Cobrança).
/// </summary>
public class Pagamento : BaseEntity
{
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal? ValorPago { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Pix;
    public StatusPagamento Status { get; set; } = StatusPagamento.Pendente;
    public string? ComprovanteUrl { get; set; }
    public string? PixCopiaCola { get; set; }
    public bool CobrancaEnviada { get; set; }
    public int ParcelaAtual { get; set; } = 1;
    public int TotalParcelas { get; set; } = 1;

    public Guid PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;

    public Guid? ServicoId { get; set; }
    public Servico? Servico { get; set; }

    public Guid? ConsultaId { get; set; }
    public Consulta? Consulta { get; set; }
}
