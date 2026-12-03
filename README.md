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
| `produto.json` | Configuração central do produto (nome exibido na interface e nos e-mails) |

## Pré-requisitos

- .NET SDK 10
- Node.js 24
- Docker Desktop em execução (SQL Server local e testes de integração via Testcontainers)
- Certificado HTTPS de desenvolvimento do .NET confiável (os cookies de sessão são `Secure`), uma vez por máquina:

```powershell
dotnet dev-certs https --trust
```

## Rodar localmente

**Banco de dados**: SQL Server em container (só para desenvolvimento) e as migrations. As migrations nunca rodam na inicialização do app.

```powershell
docker compose up -d --wait
```

```powershell
dotnet tool restore; dotnet ef database update --project src/JobTracker.Infrastructure --startup-project src/JobTracker.Api
```

**Api servindo o SPA na mesma origem** (compila o SPA para `wwwroot` e sobe em https://localhost:7286):

```powershell
dotnet run --project src/JobTracker.Api --launch-profile https -p:BuildSpa=true
```

**Desenvolvimento do SPA com recarga automática**: com a Api rodando (comando acima, ou sem `-p:BuildSpa=true`), em outro terminal:

```powershell
npm --prefix src/JobTracker.Web run dev
```

O Vite abre em http://localhost:5173 e encaminha `/api` para a Api.

**E-mails de conta**: em desenvolvimento nenhum e-mail é enviado. O adaptador em memória (`Email:Provedor = EmMemoria`) escreve cada mensagem, com o link (confirmação de e-mail, redefinição de senha), no log do console da Api. Os links usam o endereço de `App:Url` (`https://localhost:7286` em desenvolvimento).

**Simular o servidor acordando**: com o app aberto e uma sessão ativa, pare o banco (`docker compose stop`) e recarregue a página. Depois de 3 segundos aparece "Acordando o servidor…" e o app tenta de novo sozinho por até cerca de 90 segundos; suba o banco (`docker compose up -d`) para vê-lo concluir, ou espere o prazo para ver "Tentar de novo".

## Configuração de produção

| Chave | Valor |
|---|---|
| `App:Url` | Endereço HTTPS público do app, base dos links enviados por e-mail (nunca derivado da requisição) |
| `Email:Provedor` | `AzureCommunicationServices` (padrão em `appsettings.json`) |
| `Email:Endpoint` | Endpoint do recurso Azure Communication Services; autenticação pela Managed Identity do App Service |
| `Email:Remetente` | Endereço remetente do domínio de e-mail gerenciado pelo Azure |

A Api não sobe se alguma delas faltar.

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
