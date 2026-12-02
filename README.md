# JobTracker

Rastreador de candidaturas com plano de desenvolvimento de carreira. Domínio descrito em [GLOSSARY.md](GLOSSARY.md); decisões em [docs/adr](docs/adr).

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `src/JobTracker.Domain` | Regras de domínio, sem dependências externas |
| `src/JobTracker.Application` | Casos de uso (handlers próprios, [ADR 0002](docs/adr/0002-handlers-proprios-sem-mediatr.md)) |
| `src/JobTracker.Infrastructure` | Adaptadores (banco, e-mail, IA) |
| `src/JobTracker.Api` | Controllers HTTP; serve também o SPA compilado em `wwwroot` |
| `src/JobTracker.Web` | SPA React + TypeScript (Vite) |
| `tests/` | Testes do Domain (unitários) e da Api (integração) |
| `produto.json` | Configuração central do produto (nome exibido) |

## Pré-requisitos

- .NET SDK 10
- Node.js 24
- Docker Desktop em execução (os testes de integração sobem um SQL Server via Testcontainers)

## Rodar localmente

**Api servindo o SPA na mesma origem** (compila o SPA para `wwwroot` e sobe em http://localhost:5146):

```powershell
dotnet run --project src/JobTracker.Api --launch-profile http -p:CompilarSpa=true
```

**Desenvolvimento do SPA com recarga automática**: com a Api rodando (comando acima, ou sem `-p:CompilarSpa=true`), em outro terminal:

```powershell
npm --prefix src/JobTracker.Web run dev
```

O Vite abre em http://localhost:5173 e encaminha `/api` para a Api.

## Testes e verificações

Backend (todos os testes; exige Docker):

```powershell
dotnet test --solution JobTracker.slnx
```

Formatação do backend:

```powershell
dotnet format JobTracker.slnx --verify-no-changes
```

Frontend (lint, tipos e testes):

```powershell
npm --prefix src/JobTracker.Web run lint; npm --prefix src/JobTracker.Web run typecheck; npm --prefix src/JobTracker.Web test
```

O CI ([.github/workflows/ci.yml](.github/workflows/ci.yml)) roda tudo isso em cada PR e push na `main`, com build em que warnings viram erro, resumo de cobertura no PR e cobertura mínima de 90% no Domain.
