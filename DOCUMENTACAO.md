# Psicare — Sistema de Gestão para Clínicas de Psicologia

## Documentação Completa do Projeto

**Versão:** 1.0.0 (MVP)  
**Data:** Julho/2026  
**Tecnologia:** ASP.NET Core 10 + Entity Framework Core + SQLite  
**Arquitetura:** Clean Architecture (DDD)

---

## 1. Visão Geral

O **Psicare** é um sistema completo de gestão para clínicas de psicologia, desenvolvido conforme especificação do documento `Sistema.txt`. O MVP implementa os módulos essenciais para operação clínica:

| Módulo | Status | Descrição |
|--------|--------|-----------|
| 1 - Dashboard | ✅ Implementado | Indicadores clínicos e financeiros |
| 2 - Cadastro de Pacientes | ✅ Implementado | Cadastro completo com LGPD |
| 3 - Prontuário Eletrônico | ✅ Implementado | Evoluções, IA, linha do tempo |
| 4 - Agenda | ✅ Implementado | Calendário semanal, cores, confirmação |
| 5 - WhatsApp | 🔜 Estrutura pronta | Modelos de mensagem no banco |
| 6 - Financeiro | ✅ Implementado | Receitas, despesas, serviços |
| 7-16 | 🔜 Planejados | Estrutura de entidades preparada |

---

## 2. Arquitetura do Sistema

```
C:\Psicologia\
├── Psicare.sln                    # Solução Visual Studio
├── Sistema.txt                    # Documento de requisitos original
├── DOCUMENTACAO.md                # Este arquivo
└── src/
    ├── Psicare.Domain/            # Camada de Domínio (Entidades, Enums)
    ├── Psicare.Application/       # Camada de Aplicação (DTOs, Interfaces, Serviços)
    ├── Psicare.Infrastructure/    # Camada de Infraestrutura (EF Core, Repositórios)
    ├── Psicare.API/               # API REST (futuro mobile/integrações)
    └── Psicare.Web/               # Interface Web MVC (aplicação principal)
```

### 2.1 Clean Architecture — Camadas

```
┌─────────────────────────────────────────────┐
│              Psicare.Web (MVC)              │  ← Interface do usuário
├─────────────────────────────────────────────┤
│              Psicare.API (REST)             │  ← API para integrações
├─────────────────────────────────────────────┤
│           Psicare.Application               │  ← Regras de negócio, DTOs
│         (Interfaces, DTOs, Helpers)         │
├─────────────────────────────────────────────┤
│          Psicare.Infrastructure             │  ← EF Core, Repositórios
│       (DbContext, Services, Seed)           │
├─────────────────────────────────────────────┤
│             Psicare.Domain                  │  ← Entidades, Enums
│          (Entities, Enums, Common)          │
└─────────────────────────────────────────────┘
```

**Princípio:** Dependências fluem de fora para dentro. O Domain não depende de nada. A Application depende apenas do Domain. A Infrastructure implementa as interfaces da Application.

---

## 3. Camada de Domínio (Psicare.Domain)

### 3.1 Entidades

| Entidade | Arquivo | Descrição |
|----------|---------|-----------|
| `BaseEntity` | `Common/BaseEntity.cs` | Classe base com Id, auditoria e soft delete |
| `Clinica` | `Entities/Clinica.cs` | Clínica/consultório (multi-unidade futuro) |
| `Usuario` | `Entities/Usuario.cs` | Usuários com perfis de acesso |
| `Paciente` | `Entities/Paciente.cs` | Cadastro completo do paciente |
| `Consulta` | `Entities/Consulta.cs` | Agendamento na agenda |
| `EvolucaoProntuario` | `Entities/EvolucaoProntuario.cs` | Registro clínico da sessão |
| `AnexoProntuario` | `Entities/AnexoProntuario.cs` | Anexos (PDF, áudio, foto) |
| `Servico` | `Entities/Servico.cs` | Serviços oferecidos (sessão, casal, etc.) |
| `Pagamento` | `Entities/Pagamento.cs` | Receitas e cobranças |
| `Despesa` | `Entities/Despesa.cs` | Despesas da clínica |
| `Tarefa` | `Entities/Tarefa.cs` | Pendências e lembretes |
| `InteracaoCRM` | `Entities/InteracaoCRM.cs` | CRM — linha do tempo |
| `Documento` | `Entities/Documento.cs` | Recibos, atestados, contratos |
| `ModeloMensagem` | `Entities/ModeloMensagem.cs` | Templates WhatsApp |
| `LogAuditoria` | `Entities/LogAuditoria.cs` | Logs LGPD |

### 3.2 Enumeradores

Todos centralizados em `Enums/EnumsDominio.cs`:

- `Sexo`, `EstadoCivil`, `TipoConsulta`, `CategoriaConsulta`
- `StatusConsulta`, `FormaPagamento`, `StatusPagamento`
- `PerfilUsuario`, `TipoInteracao`, `PrioridadeTarefa`
- `StatusTarefa`, `TipoDocumento`, `TipoMovimentacao`

---

## 4. Camada de Aplicação (Psicare.Application)

### 4.1 Interfaces de Serviço

| Interface | Responsabilidade |
|-----------|-----------------|
| `IRepository<T>` | CRUD genérico |
| `IUnitOfWork` | Transações atômicas |
| `IAuthService` | Autenticação e sessão |
| `IDashboardService` | Indicadores do dashboard |
| `IPacienteService` | CRUD de pacientes |
| `IProntuarioService` | Evoluções clínicas + IA |
| `IAgendaService` | Agendamento e calendário |
| `IFinanceiroService` | Receitas, despesas, serviços |

### 4.2 DTOs (Data Transfer Objects)

Organizados por módulo em `DTOs/`:
- `AuthDtos.cs` — Login, Usuário
- `DashboardDtos.cs` — Dashboard, gráficos, alertas
- `PacienteDtos.cs` — Create, Update, Response
- `ProntuarioDtos.cs` — Evolução clínica
- `AgendaDtos.cs` — Consultas
- `FinanceiroDtos.cs` — Pagamentos, despesas, serviços

---

## 5. Camada de Infraestrutura (Psicare.Infrastructure)

### 5.1 Entity Framework Core

**DbContext:** `Data/PsicareDbContext.cs`

- Configuração Fluent API para todas as entidades
- Relacionamentos one-to-many e one-to-one
- Precisão decimal para valores financeiros
- Índices em CPF e Email

**Banco de Dados:** SQLite (arquivo `psicare.db`)
- Zero configuração — funciona imediatamente
- Alternativa: SQL Server (alterar `appsettings.json`)

### 5.2 Seed de Dados

O `DbSeeder` popula automaticamente na primeira execução:

- 1 clínica demo
- 2 usuários (admin + psicóloga)
- 5 serviços (individual, casal, infantil, online, grupo)
- 5 pacientes com dados completos
- 5 consultas (hoje e próximos dias)
- 4 pagamentos (pagos, pendentes, atrasados)
- 1 evolução de prontuário
- 1 modelo de mensagem WhatsApp

### 5.3 Serviços Implementados

Todos em `Services/`:
- `AuthService` — Autenticação SHA256
- `DashboardService` — KPIs e gráficos
- `PacienteService` — CRUD completo
- `ProntuarioService` — Evoluções + resumo IA
- `AgendaService` — Calendário semanal
- `FinanceiroService` — Fluxo de caixa

---

## 6. Interface Web (Psicare.Web)

### 6.1 Design System

**Paleta de cores profissional:**
- Primary: Teal (#0D9488 → #14B8A6) — calma, confiança
- Secondary: Roxo (#7C3AED) — elegância
- Sidebar: Slate escuro (#1E293B) — contraste
- Alertas: Verde, Laranja, Vermelho, Azul

**Tipografia:** Inter (Google Fonts)

**Componentes:** Cards, stat-cards, badges, timeline, chart-bars, agenda

### 6.2 Controllers

| Controller | Rota | Módulo |
|-----------|------|--------|
| `AccountController` | `/Account/Login` | Autenticação |
| `DashboardController` | `/Dashboard` | Módulo 1 |
| `PacientesController` | `/Pacientes` | Módulo 2 |
| `ProntuarioController` | `/Prontuario` | Módulo 3 |
| `AgendaController` | `/Agenda` | Módulo 4 |
| `FinanceiroController` | `/Financeiro` | Módulo 6 |

### 6.3 Autenticação

- Sessão server-side (8 horas)
- Filtro `AuthFilter` protege todas as rotas
- Credenciais demo pré-preenchidas no login

---

## 7. Banco de Dados — Tabelas

O EF Core cria automaticamente as seguintes tabelas:

```
Clinicas
Usuarios
Pacientes
Consultas
Evolucoes
AnexosProntuario
Servicos
Pagamentos
Despesas
Tarefas
InteracoesCRM
Documentos
ModelosMensagem
LogsAuditoria
```

---

## 8. Como Executar o Sistema

### 8.1 Pré-requisitos

- **.NET 10 SDK** (ou .NET 9+) — [Download](https://dotnet.microsoft.com/download)
- Nenhuma instalação de banco de dados necessária (SQLite embutido)

### 8.2 Execução Rápida

```powershell
# 1. Navegar até o projeto
cd C:\Psicologia\src\Psicare.Web

# 2. Executar
dotnet run

# 3. Acessar no navegador
# http://localhost:5000  (ou a porta exibida no terminal)
```

### 8.3 Execução com Porta Específica

```powershell
cd C:\Psicologia\src\Psicare.Web
dotnet run --urls "http://localhost:5050"
```

### 8.4 Compilar a Solução Completa

```powershell
cd C:\Psicologia
dotnet build
```

### 8.5 Credenciais de Acesso

| Campo | Valor |
|-------|-------|
| **E-mail** | admin@psicare.com.br |
| **Senha** | admin123 |

> Credenciais alternativas: ana@psicare.com.br / admin123 (perfil Psicólogo)

### 8.6 Usando SQL Server (Opcional)

Altere `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=Psicare;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

E em `Program.cs`, altere `useSqlite: true` para `useSqlite: false`.

---

## 9. Funcionalidades Implementadas

### Dashboard (Módulo 1)
- Total de pacientes, consultas do dia, receita do mês
- Pagamentos pendentes, pacientes novos, aniversariantes
- Gráficos de atendimentos e receita (6 meses)
- Próximas consultas e alertas inteligentes

### Pacientes (Módulo 2)
- Cadastro completo (dados pessoais, contato, endereço)
- Busca por nome, CPF ou e-mail
- Consentimento LGPD
- Visualização detalhada e edição

### Prontuário (Módulo 3)
- Evoluções clínicas com linha do tempo
- Anotações, hipótese diagnóstica, plano terapêutico
- Objetivos, intervenções, observações
- Resumo automático por IA (simulado)
- Controle de versão

### Agenda (Módulo 4)
- Visualização semanal estilo calendário
- Cores por tipo (presencial, online, 1ª consulta)
- Agendar, confirmar, cancelar consultas
- Navegação entre semanas

### Financeiro (Módulo 6)
- Resumo: receitas, despesas, lucro, pendências
- Registro e baixa de pagamentos
- Cadastro de serviços com valores
- Múltiplas formas de pagamento (PIX, cartão, etc.)

---

## 10. Roadmap — Próximos Módulos

| Prioridade | Módulo | Descrição |
|-----------|--------|-----------|
| Alta | WhatsApp (5) | Integração Business API |
| Alta | Cobrança Automática (7) | PIX, QR Code, lembretes |
| Alta | Relatórios (8) | PDF, Excel, CSV |
| Média | Documentos (9) | Recibos, atestados, contratos |
| Média | Teleconsulta (10) | Videochamada integrada |
| Média | LGPD (14) | Criptografia, logs, backup |
| Baixa | Portal do Paciente | Área exclusiva |
| Baixa | App Mobile | .NET MAUI ou React Native |
| Baixa | IA Avançada | OpenAI, transcrição |

---

## 11. Padrões e Convenções de Código

### Orientação a Objetos
- **Entidades** representam o domínio de negócio
- **DTOs** isolam a camada de apresentação
- **Interfaces** definem contratos (Inversão de Dependência)
- **Services** encapsulam regras de negócio
- **Repository** abstrai acesso a dados

### Comentários XML
Todas as classes, métodos e propriedades públicas possuem comentários `///` explicativos para facilitar manutenção.

### Nomenclatura
- Classes e métodos: PascalCase
- Propriedades: PascalCase
- Variáveis locais: camelCase
- Interfaces: prefixo `I` (ex: `IPacienteService`)
- DTOs: sufixo `Dto` (ex: `PacienteDto`)

---

## 12. Estrutura de Arquivos Completa

```
src/Psicare.Domain/
├── Common/BaseEntity.cs
├── Enums/EnumsDominio.cs
└── Entities/
    ├── Clinica.cs, Usuario.cs, Paciente.cs
    ├── Consulta.cs, EvolucaoProntuario.cs, AnexoProntuario.cs
    ├── Servico.cs, Pagamento.cs, Despesa.cs
    ├── Tarefa.cs, InteracaoCRM.cs, Documento.cs
    ├── ModeloMensagem.cs, LogAuditoria.cs

src/Psicare.Application/
├── DTOs/ (Auth, Dashboard, Paciente, Prontuario, Agenda, Financeiro)
├── Interfaces/ (IRepository, IUnitOfWork, IAuth, IDashboard, etc.)
└── Helpers/EnumHelper.cs

src/Psicare.Infrastructure/
├── Data/PsicareDbContext.cs
├── Repositories/ (Repository.cs, UnitOfWork.cs)
├── Services/ (Auth, Dashboard, Paciente, Prontuario, Agenda, Financeiro)
└── DependencyInjection.cs (DI + DbSeeder)

src/Psicare.Web/
├── Controllers/ (Account, Dashboard, Pacientes, Prontuario, Agenda, Financeiro)
├── Filters/AuthFilter.cs
├── Views/ (Login, Dashboard, Pacientes, Prontuario, Agenda, Financeiro)
├── wwwroot/css/psicare.css
├── Program.cs
└── appsettings.json
```

---

## 13. Suporte e Manutenção

Para dúvidas sobre a estrutura do código, consulte os comentários XML em cada arquivo fonte. A arquitetura Clean Architecture facilita:

- **Adicionar módulos:** Criar entidade → DTO → Interface → Service → Controller → View
- **Trocar banco:** Alterar connection string e provider no `DependencyInjection.cs`
- **Adicionar API:** Controllers REST em `Psicare.API` reutilizam os mesmos services
- **Testes:** Interfaces permitem mock fácil para unit tests

---

**Psicare** — Gestão inteligente para clínicas de psicologia.  
Desenvolvido com ASP.NET Core, Entity Framework Core e Clean Architecture.
