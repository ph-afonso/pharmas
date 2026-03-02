# Nexus.Automacao.Pharmas

Sistema de automacao RPA e geracao de relatorios para operacoes logisticas.

## Tecnologias

- **.NET 10.0** - Framework principal
- **ASP.NET Core Minimal API** - APIs REST
- **Playwright** - Automacao web
- **Dapper** - Data access (RPA)
- **SQL Server** - Banco de dados
- **Serilog + Seq** - Logging estruturado
- **Docker** - Containerizacao

## Solutions

### Nexus.ReportGen.sln
API para geracao de relatorios usando Nexus Framework com stored procedures.

### Nexus.Automacao.Pharmas.sln
Sistema de automacao robotica para agendamento de entregas em portais de clientes.

| Projeto | Descricao |
|---------|-----------|
| `Nexus.Automacao.Pharmas.MinimalApi` | API REST para gerenciamento de solicitacoes |
| `Nexus.Automacao.Pharmas.Library` | Business logic, services e repositories |
| `Nexus.Automacao.Pharmas.Worker` | Worker Service para processamento da fila |
| `Nexus.Automacao.Pharmas.Automation` | Playwright + implementacoes dos robos |
| `Nexus.Automacao.Pharmas.Shared` | DTOs e tipos compartilhados |

## Robos Implementados

| Robo | Portal | Descricao |
|------|--------|-----------|
| **EPM** | Pague Menos | Agendamento de entregas via portal do fornecedor |
| **PROFARMA** | eSales | Agendamento via plataforma eSales |
| **RAIA** | Portal Logistica RD | Agendamento de entregas Droga Raia/Drogasil |

## Requisitos

- .NET 10.0 SDK
- SQL Server 2019+
- Node.js (para Playwright)
- Acesso ao Azure DevOps Feed (pacotes Nexus.Framework)

## Configuracao

### 1. Banco de Dados

Execute os scripts na ordem:
```
Database/Tables/001_TB_ROBO_TIPO.sql
Database/Tables/002_TB_ROBO_CONFIGURACAO.sql
Database/Tables/003_TB_AGENDAMENTO_STATUS.sql
Database/Tables/004_TB_AGENDAMENTO_SOLICITACAO.sql
Database/Tables/005_TB_AGENDAMENTO_ITEM.sql
Database/Tables/006_TB_AGENDAMENTO_EXECUCAO.sql
Database/Tables/007_TB_AGENDAMENTO_LOG.sql
Database/Tables/008_TB_AGENDAMENTO_SCREENSHOT.sql
Database/SeedData/004_SEED_TB_ROBO_CONFIGURACAO.sql
```

### 2. Credenciais

Atualize `TB_ROBO_CONFIGURACAO` com as credenciais reais dos portais.

### 3. appsettings.json

Configure as connection strings e parametros:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=NexusRPA;...",
    "NewsitexConnection": "Server=...;Database=Newsitex;..."
  },
  "Worker": {
    "Enabled": true,
    "PollIntervalMs": 5000,
    "MaxConcurrentExecutions": 3
  },
  "Screenshots": {
    "BasePath": "C:\\RPA\\Screenshots"
  }
}
```

### 4. Playwright

Instale os browsers:
```bash
pwsh -Command "playwright install chromium"
```

## Execucao

### Desenvolvimento

```bash
# API
dotnet run --project Nexus.Automacao.Pharmas.MinimalApi

# Worker
dotnet run --project Nexus.Automacao.Pharmas.Worker
```

### Producao (Windows Service)

```powershell
# Publicar
.\Nexus.Automacao.Pharmas.Worker\Scripts\Publish-Worker.ps1 -InstallPlaywright

# Instalar servico (como Administrador)
.\Nexus.Automacao.Pharmas.Worker\Scripts\Install-WindowsService.ps1
```

### Docker

```bash
# Copiar e configurar .env
cp .env.example .env

# Iniciar stack
docker-compose up -d
```

## API Endpoints

| Method | Endpoint | Descricao |
|--------|----------|-----------|
| GET | `/v1/RoboTipo` | Lista tipos de robo |
| GET | `/v1/RoboConfiguracao` | Lista configuracoes |
| POST | `/v1/RoboConfiguracao` | Cria configuracao |
| POST | `/v1/AgendamentoSolicitacao` | Cria solicitacao (adiciona a fila) |
| GET | `/v1/AgendamentoSolicitacao` | Lista solicitacoes |
| GET | `/v1/AgendamentoSolicitacao/{id}` | Detalhes da solicitacao |
| POST | `/v1/AgendamentoSolicitacao/{id}/retry` | Reprocessar solicitacao |
| POST | `/v1/AgendamentoSolicitacao/{id}/cancel` | Cancelar solicitacao |
| GET | `/v1/AgendamentoExecucao/{id}` | Detalhes da execucao |
| GET | `/v1/AgendamentoLog/execucao/{id}` | Logs por execucao |

### Documentacao

- Scalar UI: `http://localhost:5200/scalar`
- OpenAPI: `http://localhost:5200/openapi/v1.json`
- Health: `http://localhost:5200/health`

## Arquitetura

```
┌─────────────────┐     ┌─────────────────┐
│  Minimal API    │────▶│    SQL Server   │
└────────┬────────┘     └────────▲────────┘
         │                       │
         ▼                       │
┌─────────────────┐              │
│  Worker Service │──────────────┤
└────────┬────────┘              │
         │                       │
         ▼                       │
┌─────────────────┐              │
│   RoboFactory   │              │
└────────┬────────┘              │
         │                       │
    ┌────┴────┐                  │
    ▼    ▼    ▼                  │
  EPM PROFARMA RAIA              │
    │    │    │                  │
    └────┴────┴──────────────────┘
         │
         ▼
    ┌─────────┐
    │ Portais │
    │  Web    │
    └─────────┘
```

## Logging

- **Console**: Desenvolvimento
- **File**: `logs/rpa-worker-{date}.txt`
- **Seq**: Logging estruturado centralizado

## Estrutura de Pastas

```
Nexus.Automacao.Pharmas/
├── Database/
│   ├── Tables/           # Scripts de criacao de tabelas
│   └── SeedData/         # Dados iniciais
├── Framework Instructions/
│   └── *.md              # Documentacao do Nexus Framework
├── Nexus.Automacao.Pharmas.MinimalApi/
├── Nexus.Automacao.Pharmas.Library/
├── Nexus.Automacao.Pharmas.Worker/
│   └── Scripts/          # Scripts de deploy
├── Nexus.Automacao.Pharmas.Automation/
│   └── Robos/            # Implementacoes dos robos
├── Nexus.Automacao.Pharmas.Shared/
├── docker-compose.yml
└── README.md
```

## Contribuicao

1. Siga os padroes do Nexus Framework
2. Use convencoes de nomenclatura do banco (`TB_`, `COD_`, `DS_`, etc.)
3. Implemente robos herdando de `RoboBase`
4. Registre novos robos em `ServiceCollectionExtensions.cs`

## Licenca

Proprietario - Tragetta Transportes
