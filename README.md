# Legal Document RAG Analyzer

Matter-scoped legal section search and citation-backed demand-letter drafts. ASP.NET Core 8 API with an Angular 19 counsel workspace. Embeddings run locally via a hash-based adapter (no external API key).

## Solution layout

| Project | Role |
| --- | --- |
| `src/LegalRag.Domain` | MatterId, DocumentSection, Citation, GeneratedReport |
| `src/LegalRag.Application` | Commands/queries, Result types, store/embedding/report abstractions |
| `src/LegalRag.Infrastructure` | In-memory store (seeded), local embeddings, template report generator |
| `src/LegalRag.Api` | Versioned HTTP API on port **5088** |
| `tests/LegalRag.UnitTests` | Search ranking and citation coverage tests |
| `web/` | Angular 19 UI |

## Run the API

```bash
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$HOME/.dotnet:$PATH
export DOTNET_CLI_TELEMETRY_OPTOUT=1

dotnet restore LegalRag.sln
dotnet build LegalRag.sln
dotnet test LegalRag.sln
dotnet run --project src/LegalRag.Api
```

API listens on `http://0.0.0.0:5088` (Swagger at `/swagger`, health at `/health`).

Seeded matter id: `3f2a9c1e-7b84-4d6a-9e21-8c0f5a4b1d90`

| Method | Path |
| --- | --- |
| `GET` | `/api/v1/matters` |
| `POST` | `/api/v1/matters/{matterId}/search` |
| `POST` | `/api/v1/matters/{matterId}/reports` |
| `POST` | `/api/v1/matters/{matterId}/documents` |

## Run the Angular client

```bash
cd web
npm install
npx ng serve --host 0.0.0.0 --port 4200
```

`environment.apiBaseUrl` points at `http://localhost:5088`. CORS allows localhost and 127.0.0.1 Angular origins.

## Configuration

`Ai` options in `src/LegalRag.Api/appsettings.json`:

```json
{
  "Ai": {
    "Provider": "DeterministicLocal",
    "ApiKey": "",
    "Model": "local-hash-v1"
  }
}
```

Swap `IEmbeddingService` / `IReportGenerator` implementations when wiring a hosted model; the application layer stays unchanged.

## Testing

- **xUnit** — `dotnet test` (see `tests/`)
- **Jasmine + Karma** — `cd web && npm run test:ci`

Details: [TESTING.md](./TESTING.md)

## Docker

```bash
docker compose up --build
```

- API: `Dockerfile` (ASP.NET Core 8)
- Web: `Dockerfile.web` (Angular build + nginx)
