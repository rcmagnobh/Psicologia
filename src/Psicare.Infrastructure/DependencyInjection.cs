using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Psicare.Application.Interfaces;
using Psicare.Domain.Entities;
using Psicare.Domain.Enums;
using Psicare.Infrastructure.Data;
using Psicare.Infrastructure.Repositories;
using Psicare.Infrastructure.Services;

namespace Psicare.Infrastructure;

/// <summary>
/// Extensão para registro de dependências da camada Infrastructure no DI container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, bool useSqlite = true)
    {
        services.AddDbContext<PsicareDbContext>(options =>
        {
            if (useSqlite)
                options.UseSqlite(connectionString);
            else
                options.UseSqlServer(connectionString);
        });

        // Repositórios e Unit of Work
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Serviços de aplicação
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IPacienteService, PacienteService>();
        services.AddScoped<IProntuarioService, ProntuarioService>();
        services.AddScoped<IAgendaService, AgendaService>();
        services.AddScoped<IFinanceiroService, FinanceiroService>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IMedicoService, MedicoService>();
        services.AddScoped<IWhatsAppService, WhatsAppService>();
        services.AddScoped<IRelatorioService, RelatorioService>();

        return services;
    }

    /// <summary>
    /// Aplica migrations e popula dados iniciais (seed).
    /// </summary>
    public static async Task InitializeDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PsicareDbContext>();
        await context.Database.EnsureCreatedAsync();
        await DatabaseSchemaUpdater.ApplyAsync(context);
        await DbSeeder.SeedAsync(context);
        await DatabaseSchemaUpdater.SeedModelosWhatsAppAsync(context);
    }
}

/// <summary>
/// Popula o banco com dados iniciais para demonstração.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(PsicareDbContext context)
    {
        if (await context.Clinicas.AnyAsync()) return;

        // Clínica demo
        var clinica = new Clinica
        {
            Nome = "Psicare Clínica Demo",
            Email = "contato@psicare.com.br",
            Telefone = "(11) 3456-7890",
            Endereco = "Av. Paulista, 1000 - São Paulo/SP",
            ChavePix = "contato@psicare.com.br"
        };
        context.Clinicas.Add(clinica);

        // Usuário administrador (senha: admin123)
        var admin = new Usuario
        {
            Nome = "Dr. Carlos Silva",
            Email = "admin@psicare.com.br",
            SenhaHash = AuthService.HashSenha("admin123"),
            Perfil = PerfilUsuario.Administrador,
            CRP = "06/123456",
            ClinicaId = clinica.Id
        };
        context.Usuarios.Add(admin);

        var psicologa = new Usuario
        {
            Nome = "Dra. Ana Oliveira",
            Email = "ana@psicare.com.br",
            SenhaHash = AuthService.HashSenha("admin123"),
            Perfil = PerfilUsuario.Psicologo,
            CRP = "06/654321",
            ClinicaId = clinica.Id
        };
        context.Usuarios.Add(psicologa);

        // Serviços
        var servicos = new[]
        {
            new Servico { Nome = "Sessão Individual", Valor = 250m, DuracaoMinutos = 50, ClinicaId = clinica.Id },
            new Servico { Nome = "Sessão Casal", Valor = 350m, DuracaoMinutos = 60, ClinicaId = clinica.Id },
            new Servico { Nome = "Sessão Infantil", Valor = 280m, DuracaoMinutos = 45, ClinicaId = clinica.Id },
            new Servico { Nome = "Teleconsulta", Valor = 220m, DuracaoMinutos = 50, ClinicaId = clinica.Id },
            new Servico { Nome = "Sessão em Grupo", Valor = 150m, DuracaoMinutos = 90, ClinicaId = clinica.Id }
        };
        context.Servicos.AddRange(servicos);

        // Pacientes demo
        var pacientes = new[]
        {
            new Paciente { Nome = "João Pedro Santos", CPF = "123.456.789-00", DataNascimento = new DateTime(1990, 5, 15), Telefone = "(11) 98765-4321", WhatsApp = "(11) 98765-4321", Email = "joao@email.com", Sexo = Sexo.Masculino, ClinicaId = clinica.Id, ConsentimentoLGPD = true, DataConsentimentoLGPD = DateTime.UtcNow },
            new Paciente { Nome = "Maria Fernanda Costa", CPF = "987.654.321-00", DataNascimento = new DateTime(1985, 8, 22), Telefone = "(11) 91234-5678", WhatsApp = "(11) 91234-5678", Email = "maria@email.com", Sexo = Sexo.Feminino, ClinicaId = clinica.Id, ConsentimentoLGPD = true, DataConsentimentoLGPD = DateTime.UtcNow },
            new Paciente { Nome = "Lucas Mendes", CPF = "456.789.123-00", DataNascimento = new DateTime(2000, 3, 10), Telefone = "(11) 99876-5432", Sexo = Sexo.Masculino, ClinicaId = clinica.Id, ConsentimentoLGPD = true, DataConsentimentoLGPD = DateTime.UtcNow },
            new Paciente { Nome = "Beatriz Almeida", CPF = "321.654.987-00", DataNascimento = new DateTime(1995, 12, 5), Telefone = "(11) 97654-3210", Email = "beatriz@email.com", Sexo = Sexo.Feminino, ClinicaId = clinica.Id, ConsentimentoLGPD = true, DataConsentimentoLGPD = DateTime.UtcNow },
            new Paciente { Nome = "Ricardo Souza", CPF = "654.321.789-00", DataNascimento = new DateTime(1978, 7, 31), Telefone = "(11) 96543-2109", Sexo = Sexo.Masculino, ClinicaId = clinica.Id, ConsentimentoLGPD = true, DataConsentimentoLGPD = DateTime.UtcNow }
        };
        context.Pacientes.AddRange(pacientes);

        await context.SaveChangesAsync();

        // Consultas demo (hoje e próximos dias)
        var hoje = DateTime.Today;
        var consultas = new[]
        {
            new Consulta { PacienteId = pacientes[0].Id, PsicologoId = admin.Id, ServicoId = servicos[0].Id, DataHora = hoje.AddHours(9), Tipo = TipoConsulta.Presencial, Categoria = CategoriaConsulta.Paciente, Status = StatusConsulta.Confirmada, Cor = "#14B8A6" },
            new Consulta { PacienteId = pacientes[1].Id, PsicologoId = admin.Id, ServicoId = servicos[3].Id, DataHora = hoje.AddHours(10), Tipo = TipoConsulta.Online, Categoria = CategoriaConsulta.Retorno, Status = StatusConsulta.Agendada, Cor = "#3B82F6" },
            new Consulta { PacienteId = pacientes[2].Id, PsicologoId = psicologa.Id, ServicoId = servicos[0].Id, DataHora = hoje.AddHours(14), Tipo = TipoConsulta.Presencial, Categoria = CategoriaConsulta.PrimeiraConsulta, Status = StatusConsulta.Agendada, Cor = "#7C3AED" },
            new Consulta { PacienteId = pacientes[3].Id, PsicologoId = admin.Id, ServicoId = servicos[0].Id, DataHora = hoje.AddDays(1).AddHours(11), Tipo = TipoConsulta.Presencial, Status = StatusConsulta.Agendada, Cor = "#14B8A6" },
            new Consulta { PacienteId = pacientes[4].Id, PsicologoId = psicologa.Id, ServicoId = servicos[1].Id, DataHora = hoje.AddDays(2).AddHours(16), Tipo = TipoConsulta.Presencial, Categoria = CategoriaConsulta.Paciente, Status = StatusConsulta.Agendada, Cor = "#14B8A6" }
        };
        context.Consultas.AddRange(consultas);

        // Pagamentos demo
        context.Pagamentos.AddRange(
            new Pagamento { PacienteId = pacientes[0].Id, Descricao = "Sessão Individual - Julho", Valor = 250m, ValorPago = 250m, DataVencimento = hoje.AddDays(-5), DataPagamento = hoje.AddDays(-3), Status = StatusPagamento.Pago, FormaPagamento = FormaPagamento.Pix },
            new Pagamento { PacienteId = pacientes[1].Id, Descricao = "Teleconsulta - Julho", Valor = 220m, DataVencimento = hoje.AddDays(3), Status = StatusPagamento.Pendente, FormaPagamento = FormaPagamento.Pix },
            new Pagamento { PacienteId = pacientes[2].Id, Descricao = "Sessão Individual - Junho", Valor = 250m, DataVencimento = hoje.AddDays(-15), Status = StatusPagamento.Atrasado, FormaPagamento = FormaPagamento.Pix },
            new Pagamento { PacienteId = pacientes[3].Id, Descricao = "Sessão Individual - Julho", Valor = 250m, ValorPago = 250m, DataVencimento = hoje.AddDays(-2), DataPagamento = hoje, Status = StatusPagamento.Pago, FormaPagamento = FormaPagamento.CartaoCredito }
        );

        // Evoluções demo
        context.Evolucoes.Add(new EvolucaoProntuario
        {
            PacienteId = pacientes[0].Id,
            PsicologoId = admin.Id,
            Data = hoje.AddDays(-7),
            Hora = new TimeSpan(9, 0, 0),
            Tipo = TipoConsulta.Presencial,
            Anotacoes = "Paciente relatou melhora significativa nos sintomas de ansiedade. Demonstra maior capacidade de identificar gatilhos emocionais.",
            HipoteseDiagnostica = "F41.1 - Transtorno de Ansiedade Generalizada",
            PlanoTerapeutico = "Continuar TCC com foco em técnicas de relaxamento e reestruturação cognitiva.",
            Objetivos = "Reduzir episódios de ansiedade em 50% nas próximas 4 semanas.",
            Intervencoes = "Exercício de respiração diafragmática, registro de pensamentos automáticos."
        });

        // Modelos de mensagem WhatsApp
        context.ModelosMensagem.AddRange(
            new ModeloMensagem
            {
                ClinicaId = clinica.Id,
                Nome = "Confirmação de Consulta",
                Tipo = "Confirmacao",
                Assunto = "Confirmação",
                Corpo = "Olá {nome}.\n\nSua sessão será {data} às {hora}.\n\nConfirme respondendo SIM.",
                Automatico = true
            },
            new ModeloMensagem
            {
                ClinicaId = clinica.Id,
                Nome = "Lembrete de Consulta",
                Tipo = "Lembrete",
                Assunto = "Lembrete",
                Corpo = "Olá {nome}.\n\nLembramos que sua consulta está agendada para {data} às {hora}.",
                Automatico = true
            },
            new ModeloMensagem
            {
                ClinicaId = clinica.Id,
                Nome = "Cobrança",
                Tipo = "Cobranca",
                Assunto = "Cobrança",
                Corpo = "Olá {nome}.\n\nIdentificamos um pagamento pendente. Entre em contato para regularizar.",
                Automatico = false
            },
            new ModeloMensagem
            {
                ClinicaId = clinica.Id,
                Nome = "Aniversário",
                Tipo = "Aniversario",
                Assunto = "Feliz Aniversário",
                Corpo = "Olá {nome}!\n\nA equipe Psicare deseja um feliz aniversário! 🎂",
                Automatico = true
            }
        );

        await context.SaveChangesAsync();
    }
}
