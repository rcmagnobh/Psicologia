namespace Psicare.Application.DTOs;

/// <summary>DTOs de Paciente (Módulo 2).</summary>

public class PacienteDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? CPF { get; set; }
    public string? RG { get; set; }
    public string Sexo { get; set; } = string.Empty;
    public DateTime? DataNascimento { get; set; }
    public int? Idade { get; set; }
    public string EstadoCivil { get; set; } = string.Empty;
    public string? Profissao { get; set; }
    public string? Escolaridade { get; set; }
    public string? Telefone { get; set; }
    public string? WhatsApp { get; set; }
    public string? Email { get; set; }
    public string? CEP { get; set; }
    public string? Rua { get; set; }
    public string? Numero { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Estado { get; set; }
    public string? FotoUrl { get; set; }
    public string? Convenio { get; set; }
    public string? Indicacao { get; set; }
    public string? Observacoes { get; set; }
    public bool ConsentimentoLGPD { get; set; }
    public DateTime DataCriacao { get; set; }
}

public class PacienteCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string? CPF { get; set; }
    public string? RG { get; set; }
    public string Sexo { get; set; } = "NaoInformado";
    public DateTime? DataNascimento { get; set; }
    public string EstadoCivil { get; set; } = "NaoInformado";
    public string? Profissao { get; set; }
    public string? Escolaridade { get; set; }
    public string? Telefone { get; set; }
    public string? WhatsApp { get; set; }
    public string? Email { get; set; }
    public string? CEP { get; set; }
    public string? Rua { get; set; }
    public string? Numero { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Estado { get; set; }
    public string? Convenio { get; set; }
    public string? Indicacao { get; set; }
    public string? Observacoes { get; set; }
    public bool ConsentimentoLGPD { get; set; }
}

public class PacienteUpdateDto : PacienteCreateDto { }
