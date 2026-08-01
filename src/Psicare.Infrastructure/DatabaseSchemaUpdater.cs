using Microsoft.EntityFrameworkCore;
using Psicare.Domain.Entities;
using Psicare.Infrastructure.Data;

namespace Psicare.Infrastructure;

/// <summary>
/// Garante que tabelas adicionadas após a criação inicial do banco existam (SQLite + EnsureCreated).
/// </summary>
internal static class DatabaseSchemaUpdater
{
    public static async Task ApplyAsync(PsicareDbContext context)
    {
        if (await TabelaExisteAsync(context, "MensagensWhatsApp"))
            return;

        // SQLite executa apenas um statement por ExecuteSqlRaw — comandos separados
        await context.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MensagensWhatsApp" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_MensagensWhatsApp" PRIMARY KEY,
                "Telefone" TEXT NOT NULL,
                "Conteudo" TEXT NOT NULL,
                "Tipo" TEXT NOT NULL,
                "Status" TEXT NOT NULL,
                "DataEnvio" TEXT NOT NULL,
                "PacienteId" TEXT NOT NULL,
                "ClinicaId" TEXT NOT NULL,
                "ModeloId" TEXT NULL,
                "UsuarioId" TEXT NULL,
                "DataCriacao" TEXT NOT NULL,
                "DataAtualizacao" TEXT NULL,
                "Ativo" INTEGER NOT NULL,
                CONSTRAINT "FK_MensagensWhatsApp_Pacientes_PacienteId" FOREIGN KEY ("PacienteId") REFERENCES "Pacientes" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_MensagensWhatsApp_Clinicas_ClinicaId" FOREIGN KEY ("ClinicaId") REFERENCES "Clinicas" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_MensagensWhatsApp_ModelosMensagem_ModeloId" FOREIGN KEY ("ModeloId") REFERENCES "ModelosMensagem" ("Id"),
                CONSTRAINT "FK_MensagensWhatsApp_Usuarios_UsuarioId" FOREIGN KEY ("UsuarioId") REFERENCES "Usuarios" ("Id")
            )
            """);

        await context.Database.ExecuteSqlRawAsync("""
            CREATE INDEX IF NOT EXISTS "IX_MensagensWhatsApp_PacienteId" ON "MensagensWhatsApp" ("PacienteId")
            """);
        await context.Database.ExecuteSqlRawAsync("""
            CREATE INDEX IF NOT EXISTS "IX_MensagensWhatsApp_ClinicaId" ON "MensagensWhatsApp" ("ClinicaId")
            """);
        await context.Database.ExecuteSqlRawAsync("""
            CREATE INDEX IF NOT EXISTS "IX_MensagensWhatsApp_ModeloId" ON "MensagensWhatsApp" ("ModeloId")
            """);
        await context.Database.ExecuteSqlRawAsync("""
            CREATE INDEX IF NOT EXISTS "IX_MensagensWhatsApp_UsuarioId" ON "MensagensWhatsApp" ("UsuarioId")
            """);
    }

    private static async Task<bool> TabelaExisteAsync(PsicareDbContext context, string nomeTabela)
    {
        var conn = context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=$name";
            var param = cmd.CreateParameter();
            param.ParameterName = "$name";
            param.Value = nomeTabela;
            cmd.Parameters.Add(param);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt64(result) > 0;
        }
        finally
        {
            await conn.CloseAsync();
        }
    }

    /// <summary>Adiciona modelos WhatsApp faltantes em bancos já existentes.</summary>
    public static async Task SeedModelosWhatsAppAsync(PsicareDbContext context)
    {
        var clinica = await context.Clinicas.FirstOrDefaultAsync();
        if (clinica == null) return;

        var existentes = await context.ModelosMensagem
            .Where(m => m.ClinicaId == clinica.Id)
            .Select(m => m.Tipo)
            .ToListAsync();

        var novos = new List<ModeloMensagem>();
        if (!existentes.Contains("Lembrete"))
            novos.Add(new ModeloMensagem { ClinicaId = clinica.Id, Nome = "Lembrete de Consulta", Tipo = "Lembrete", Assunto = "Lembrete", Corpo = "Olá {nome}.\n\nLembramos que sua consulta está agendada para {data} às {hora}.", Automatico = true });
        if (!existentes.Contains("Cobranca"))
            novos.Add(new ModeloMensagem { ClinicaId = clinica.Id, Nome = "Cobrança", Tipo = "Cobranca", Assunto = "Cobrança", Corpo = "Olá {nome}.\n\nIdentificamos um pagamento pendente. Entre em contato para regularizar.", Automatico = false });
        if (!existentes.Contains("Aniversario"))
            novos.Add(new ModeloMensagem { ClinicaId = clinica.Id, Nome = "Aniversário", Tipo = "Aniversario", Assunto = "Feliz Aniversário", Corpo = "Olá {nome}!\n\nA equipe Psicare deseja um feliz aniversário! 🎂", Automatico = true });

        if (novos.Count > 0)
        {
            context.ModelosMensagem.AddRange(novos);
            await context.SaveChangesAsync();
        }
    }
}
