# 🧠 Psicare — Sistema de Gestão para Clínicas de Psicologia

[DOCUMENTAÇÃO COMPLETA](DOCUMENTACAO.md)

[![Status](https://img.shields.io/badge/status-MVP-brightgreen)](DOCUMENTACAO.md) [![Tecnologia](https://img.shields.io/badge/.NET-10-blue)](https://dotnet.microsoft.com)

Um sistema completo (MVP) para gestão clínica: pacientes, prontuário, agenda, financeiro e dashboard.

---

## 🚀 Visão geral

Psicare é uma aplicação ASP.NET Core estruturada com Clean Architecture (Domain, Application, Infrastructure, Web/API). O MVP cobre cadastro de pacientes, prontuário eletrônico, agenda e financeiro; integração WhatsApp está planejada.

## 🧩 Principais módulos

- ✅ Dashboard — KPIs e gráficos
- ✅ Pacientes — CRUD com LGPD
- ✅ Prontuário — evoluções, anexos, resumo IA (simulado)
- ✅ Agenda — calendário semanal, confirmações
- ✅ Financeiro — receitas, despesas, pagamentos
- 🔜 WhatsApp — templates e estrutura

## 🏗️ Arquitetura (resumo)

```
Psicare.Web (UI)
Psicare.API (REST)
Psicare.Application (DTOs, Interfaces)
Psicare.Infrastructure (EF Core, Repos)
Psicare.Domain (Entidades, Enums)
```

## 🛠️ Como executar (rápido)

Pré-requisitos: .NET 10 SDK

1. cd src\Psicare.Web
2. dotnet run
3. Abrir http://localhost:5000 (porta exibida no terminal)

Credenciais demo: admin@psicare.com.br / admin123

## 📁 Observações importantes

- Projeto contém arquivos bin/obj e sqlite de build; recomenda-se adicionar um .gitignore apropriado (VisualStudio, bin/, obj/, **/psicare.db). Quer que eu adicione um .gitignore agora? ✅

## 🛣️ Roadmap resumido

- Integração WhatsApp (alta)
- Cobrança automática / PIX
- Relatórios PDF/Excel
- Portal do paciente / App mobile

---

## 📚 Referências

Veja DOCUMENTACAO.md para especificações completas, estrutura de arquivos, seed de dados e detalhes de cada módulo.

---

_Desenvolvido com ❤️ usando ASP.NET Core, EF Core e princípios de Clean Architecture._
