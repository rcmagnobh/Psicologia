namespace Psicare.Application.DTOs;

/// <summary>DTOs Financeiros (Módulo 6).</summary>

public class PagamentoDto
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal? ValorPago { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public string FormaPagamento { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PacienteNome { get; set; } = string.Empty;
    public Guid PacienteId { get; set; }
}

public class PagamentoCreateDto
{
    public Guid PacienteId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public string FormaPagamento { get; set; } = "Pix";
    public Guid? ServicoId { get; set; }
    public Guid? ConsultaId { get; set; }
}

public class PagamentoBaixaDto
{
    public decimal ValorPago { get; set; }
    public string FormaPagamento { get; set; } = "Pix";
    public DateTime DataPagamento { get; set; } = DateTime.UtcNow;
}

public class DespesaDto
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public string? Categoria { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class DespesaCreateDto
{
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public string? Categoria { get; set; }
    public string FormaPagamento { get; set; } = "Transferencia";
}

public class ResumoFinanceiroDto
{
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }
    public decimal Lucro { get; set; }
    public int PagamentosPendentes { get; set; }
    public decimal ValorPendente { get; set; }
}

public class ServicoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Valor { get; set; }
    public int DuracaoMinutos { get; set; }
}

public class ServicoCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Valor { get; set; }
    public int DuracaoMinutos { get; set; } = 50;
}
