using Psicare.Domain.Enums;

namespace Psicare.Application.Helpers;

/// <summary>
/// Utilitários para conversão entre enums do domínio e strings para exibição/API.
/// </summary>
public static class EnumHelper
{
    public static T ParseEnum<T>(string value, T defaultValue) where T : struct, Enum
    {
        return Enum.TryParse<T>(value, true, out var result) ? result : defaultValue;
    }

    public static string SexoToString(Sexo sexo) => sexo switch
    {
        Sexo.Masculino => "Masculino",
        Sexo.Feminino => "Feminino",
        Sexo.Outro => "Outro",
        _ => "Não informado"
    };

    public static string StatusConsultaToString(StatusConsulta status) => status switch
    {
        StatusConsulta.Agendada => "Agendada",
        StatusConsulta.Confirmada => "Confirmada",
        StatusConsulta.EmAndamento => "Em andamento",
        StatusConsulta.Realizada => "Realizada",
        StatusConsulta.Cancelada => "Cancelada",
        StatusConsulta.Faltou => "Faltou",
        StatusConsulta.Reagendada => "Reagendada",
        _ => status.ToString()
    };

    public static string GetCorConsulta(CategoriaConsulta categoria, TipoConsulta tipo) => categoria switch
    {
        CategoriaConsulta.PrimeiraConsulta => "#7C3AED",
        CategoriaConsulta.Retorno => "#0D9488",
        CategoriaConsulta.Bloqueio => "#64748B",
        CategoriaConsulta.Ferias => "#F59E0B",
        CategoriaConsulta.Intervalo => "#94A3B8",
        _ => tipo == TipoConsulta.Online ? "#3B82F6" : "#14B8A6"
    };
}
