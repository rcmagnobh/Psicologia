using Psicare.Domain.Common;
using Psicare.Domain.Enums;

namespace Psicare.Domain.Entities;

/// <summary>
/// Cadastro completo do paciente (Módulo 2).
/// Contém dados pessoais, contato, endereço e informações clínicas básicas.
/// </summary>
public class Paciente : BaseEntity
{
    // --- Dados Pessoais ---
    public string Nome { get; set; } = string.Empty;
    public string? CPF { get; set; }
    public string? RG { get; set; }
    public Sexo Sexo { get; set; } = Sexo.NaoInformado;
    public DateTime? DataNascimento { get; set; }
    public EstadoCivil EstadoCivil { get; set; } = EstadoCivil.NaoInformado;
    public string? Profissao { get; set; }
    public string? Escolaridade { get; set; }

    // --- Contato ---
    public string? Telefone { get; set; }
    public string? WhatsApp { get; set; }
    public string? Email { get; set; }

    // --- Endereço ---
    public string? CEP { get; set; }
    public string? Rua { get; set; }
    public string? Numero { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Estado { get; set; }

    // --- Outros ---
    public string? FotoUrl { get; set; }
    public string? Convenio { get; set; }
    public string? Indicacao { get; set; }
    public string? Observacoes { get; set; }
    public bool ConsentimentoLGPD { get; set; }
    public DateTime? DataConsentimentoLGPD { get; set; }

    public Guid ClinicaId { get; set; }
    public Clinica Clinica { get; set; } = null!;

    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    public ICollection<EvolucaoProntuario> Evolucoes { get; set; } = new List<EvolucaoProntuario>();
    public ICollection<Pagamento> Pagamentos { get; set; } = new List<Pagamento>();
    public ICollection<InteracaoCRM> Interacoes { get; set; } = new List<InteracaoCRM>();
    public ICollection<Documento> Documentos { get; set; } = new List<Documento>();
}
