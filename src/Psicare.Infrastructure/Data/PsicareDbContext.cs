using Microsoft.EntityFrameworkCore;
using Psicare.Domain.Entities;

namespace Psicare.Infrastructure.Data;

/// <summary>
/// Contexto principal do Entity Framework Core.
/// Responsável pelo mapeamento ORM de todas as entidades do domínio Psicare.
/// </summary>
public class PsicareDbContext : DbContext
{
    public PsicareDbContext(DbContextOptions<PsicareDbContext> options) : base(options) { }

    // DbSets - Tabelas do banco de dados
    public DbSet<Clinica> Clinicas => Set<Clinica>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Consulta> Consultas => Set<Consulta>();
    public DbSet<EvolucaoProntuario> Evolucoes => Set<EvolucaoProntuario>();
    public DbSet<AnexoProntuario> AnexosProntuario => Set<AnexoProntuario>();
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    public DbSet<Despesa> Despesas => Set<Despesa>();
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();
    public DbSet<InteracaoCRM> InteracoesCRM => Set<InteracaoCRM>();
    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<ModeloMensagem> ModelosMensagem => Set<ModeloMensagem>();
    public DbSet<MensagemWhatsApp> MensagensWhatsApp => Set<MensagemWhatsApp>();
    public DbSet<LogAuditoria> LogsAuditoria => Set<LogAuditoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- Configurações de entidades ---

        modelBuilder.Entity<Clinica>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nome).HasMaxLength(200).IsRequired();
            e.Property(c => c.Cnpj).HasMaxLength(18);
            e.Property(c => c.Email).HasMaxLength(150);
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Nome).HasMaxLength(200).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.HasOne(u => u.Clinica).WithMany(c => c.Usuarios).HasForeignKey(u => u.ClinicaId);
        });

        modelBuilder.Entity<Paciente>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Nome).HasMaxLength(200).IsRequired();
            e.Property(p => p.CPF).HasMaxLength(14);
            e.HasIndex(p => p.CPF);
            e.HasOne(p => p.Clinica).WithMany(c => c.Pacientes).HasForeignKey(p => p.ClinicaId);
        });

        modelBuilder.Entity<Consulta>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasOne(c => c.Paciente).WithMany(p => p.Consultas).HasForeignKey(c => c.PacienteId);
            e.HasOne(c => c.Psicologo).WithMany(u => u.Consultas).HasForeignKey(c => c.PsicologoId);
            e.HasOne(c => c.Servico).WithMany(s => s.Consultas).HasForeignKey(c => c.ServicoId);
            e.HasOne(c => c.Evolucao).WithOne(ev => ev.Consulta).HasForeignKey<EvolucaoProntuario>(ev => ev.ConsultaId);
            e.HasOne(c => c.Pagamento).WithOne(p => p.Consulta).HasForeignKey<Pagamento>(p => p.ConsultaId);
        });

        modelBuilder.Entity<EvolucaoProntuario>(e =>
        {
            e.HasKey(ev => ev.Id);
            e.HasOne(ev => ev.Paciente).WithMany(p => p.Evolucoes).HasForeignKey(ev => ev.PacienteId);
            e.HasOne(ev => ev.Psicologo).WithMany(u => u.Evolucoes).HasForeignKey(ev => ev.PsicologoId);
        });

        modelBuilder.Entity<Servico>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Valor).HasPrecision(18, 2);
            e.HasOne(s => s.Clinica).WithMany(c => c.Servicos).HasForeignKey(s => s.ClinicaId);
        });

        modelBuilder.Entity<Pagamento>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Valor).HasPrecision(18, 2);
            e.Property(p => p.ValorPago).HasPrecision(18, 2);
            e.HasOne(p => p.Paciente).WithMany(pa => pa.Pagamentos).HasForeignKey(p => p.PacienteId);
        });

        modelBuilder.Entity<Despesa>(e =>
        {
            e.HasKey(d => d.Id);
            e.Property(d => d.Valor).HasPrecision(18, 2);
            e.HasOne(d => d.Clinica).WithMany().HasForeignKey(d => d.ClinicaId);
        });

        modelBuilder.Entity<Tarefa>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasOne(t => t.Responsavel).WithMany(u => u.Tarefas).HasForeignKey(t => t.ResponsavelId);
            e.HasOne(t => t.Paciente).WithMany().HasForeignKey(t => t.PacienteId);
        });

        modelBuilder.Entity<InteracaoCRM>(e =>
        {
            e.HasKey(i => i.Id);
            e.HasOne(i => i.Paciente).WithMany(p => p.Interacoes).HasForeignKey(i => i.PacienteId);
        });

        modelBuilder.Entity<Documento>(e =>
        {
            e.HasKey(d => d.Id);
            e.HasOne(d => d.Paciente).WithMany(p => p.Documentos).HasForeignKey(d => d.PacienteId);
        });

        modelBuilder.Entity<ModeloMensagem>(e =>
        {
            e.HasKey(m => m.Id);
            e.HasOne(m => m.Clinica).WithMany().HasForeignKey(m => m.ClinicaId);
        });

        modelBuilder.Entity<MensagemWhatsApp>(e =>
        {
            e.HasKey(m => m.Id);
            e.HasOne(m => m.Paciente).WithMany().HasForeignKey(m => m.PacienteId);
            e.HasOne(m => m.Clinica).WithMany().HasForeignKey(m => m.ClinicaId);
            e.HasOne(m => m.Modelo).WithMany().HasForeignKey(m => m.ModeloId);
            e.HasOne(m => m.Usuario).WithMany().HasForeignKey(m => m.UsuarioId);
        });

        modelBuilder.Entity<LogAuditoria>(e =>
        {
            e.HasKey(l => l.Id);
            e.Property(l => l.Acao).HasMaxLength(100);
        });
    }
}
