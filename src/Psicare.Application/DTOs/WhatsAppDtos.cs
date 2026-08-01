namespace Psicare.Application.DTOs;

/// <summary>DTOs do módulo WhatsApp (Módulo 5).</summary>

public class ModeloMensagemDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Assunto { get; set; } = string.Empty;
    public string Corpo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Automatico { get; set; }
}

public class ModeloMensagemCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string Assunto { get; set; } = string.Empty;
    public string Corpo { get; set; } = string.Empty;
    public string Tipo { get; set; } = "Confirmacao";
    public bool Automatico { get; set; }
}

public class EnviarMensagemDto
{
    public Guid PacienteId { get; set; }
    public Guid? ModeloId { get; set; }
    public string Tipo { get; set; } = "Confirmacao";
    public string Conteudo { get; set; } = string.Empty;
}

public class MensagemHistoricoDto
{
    public Guid Id { get; set; }
    public string PacienteNome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty;
    public DateTime DataEnvio { get; set; }
}

public class WhatsAppDashboardDto
{
    public int TotalModelos { get; set; }
    public int MensagensEnviadas { get; set; }
    public int MensagensHoje { get; set; }
    public List<ModeloMensagemDto> Modelos { get; set; } = new();
    public List<MensagemHistoricoDto> UltimasMensagens { get; set; } = new();
}
