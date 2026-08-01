namespace Psicare.Domain.Enums;

/// <summary>Enumeradores centralizados do domínio Psicare.</summary>

/// <summary>Sexo biológico ou identidade informada pelo paciente.</summary>
public enum Sexo
{
    NaoInformado = 0,
    Masculino = 1,
    Feminino = 2,
    Outro = 3
}

/// <summary>Estado civil do paciente.</summary>
public enum EstadoCivil
{
    NaoInformado = 0,
    Solteiro = 1,
    Casado = 2,
    Divorciado = 3,
    Viuvo = 4,
    UniaoEstavel = 5
}

/// <summary>Modalidade de atendimento da consulta.</summary>
public enum TipoConsulta
{
    Presencial = 1,
    Online = 2,
    Telefone = 3
}

/// <summary>Categoria da consulta na agenda.</summary>
public enum CategoriaConsulta
{
    Paciente = 1,
    Retorno = 2,
    PrimeiraConsulta = 3,
    Bloqueio = 4,
    Ferias = 5,
    Intervalo = 6
}

/// <summary>Status atual da consulta agendada.</summary>
public enum StatusConsulta
{
    Agendada = 1,
    Confirmada = 2,
    EmAndamento = 3,
    Realizada = 4,
    Cancelada = 5,
    Faltou = 6,
    Reagendada = 7
}

/// <summary>Forma de pagamento utilizada.</summary>
public enum FormaPagamento
{
    Dinheiro = 1,
    Pix = 2,
    CartaoCredito = 3,
    CartaoDebito = 4,
    Transferencia = 5,
    Boleto = 6
}

/// <summary>Status do pagamento financeiro.</summary>
public enum StatusPagamento
{
    Pendente = 1,
    Pago = 2,
    Atrasado = 3,
    Cancelado = 4,
    Parcial = 5
}

/// <summary>Tipo de movimentação financeira.</summary>
public enum TipoMovimentacao
{
    Receita = 1,
    Despesa = 2
}

/// <summary>Perfil de acesso do usuário do sistema.</summary>
public enum PerfilUsuario
{
    Administrador = 1,
    Psicologo = 2,
    Secretaria = 3,
    Supervisor = 4,
    Recepcao = 5
}

/// <summary>Tipo de interação registrada no CRM do paciente.</summary>
public enum TipoInteracao
{
    Telefonema = 1,
    WhatsApp = 2,
    Email = 3,
    Consulta = 4,
    Documento = 5,
    Pagamento = 6,
    Anotacao = 7
}

/// <summary>Prioridade de tarefas e pendências.</summary>
public enum PrioridadeTarefa
{
    Baixa = 1,
    Media = 2,
    Alta = 3,
    Urgente = 4
}

/// <summary>Status de conclusão de tarefas.</summary>
public enum StatusTarefa
{
    Pendente = 1,
    EmAndamento = 2,
    Concluida = 3,
    Cancelada = 4
}

/// <summary>Tipo de documento gerado pelo sistema.</summary>
public enum TipoDocumento
{
    Recibo = 1,
    Declaracao = 2,
    Atestado = 3,
    RelatorioPsicologico = 4,
    Encaminhamento = 5,
    Contrato = 6,
    Consentimento = 7,
    Anexo = 8
}
