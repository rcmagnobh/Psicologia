using Psicare.Domain.Common;

namespace Psicare.Domain.Entities;

/// <summary>
/// Serviço oferecido pela clínica (Módulo 6 - Financeiro).
/// Ex: Sessão individual, casal, infantil, online, grupo.
/// </summary>
public class Servico : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Valor { get; set; }
    public int DuracaoMinutos { get; set; } = 50;
    public bool Recorrente { get; set; }

    public Guid ClinicaId { get; set; }
    public Clinica Clinica { get; set; } = null!;

    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    public ICollection<Pagamento> Pagamentos { get; set; } = new List<Pagamento>();
}
