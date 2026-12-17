# NoteService

NoteService is a .NET 11 controller-based REST API for creating and managing notes. The solution contains the API, unit tests, and SQLite-backed integration tests.

## Design

- `src/NoteService.Api` contains version-ready HTTP controllers, request/response API models, business services, repository abstractions, Entity Framework Core data models, and database configuration.
- `tests/NoteService.UnitTests` covers business and mapping behavior.
- `tests/NoteService.IntegrationTests` exercises the HTTP endpoints using a real SQLite database.
- Notes reference `NoteType` and `NoteGroup` lookups by code in the API. Database lookup rows use short identifiers and include code, name, description, and audit metadata.
- The database is initialized and seeded with lookup values and at least five example notes when the service starts.
- FluentValidation runs through an MVC action filter; invalid create/update/patch requests return `ValidationProblemDetails`.
- Serilog writes structured request and exception events to the console; levels are configurable in `appsettings.json`. Error responses include a trace ID for log correlation.
- In Development, OpenAPI JSON and Scalar UI are enabled. Browse to the service root to open Scalar.

## Security note

Entra ID authentication and authorization are intentionally disabled, and every API endpoint is currently anonymous. Do not expose this service to an untrusted or public network until authentication and authorization are enabled; restrict access with a private network or trusted API gateway in the meantime.

## Run locally

```powershell
dotnet run --project src/NoteService.Api
```

The API listens on the URLs shown by ASP.NET Core. In Development, use the base URL for Scalar, `/openapi/v1.json` for OpenAPI, and `/api/v1/notes` for version 1 note operations.

## API endpoints

| Method | Path | Purpose |
|---|---|---|
| GET | `/api/v1/notes` | List notes |
| GET | `/api/v1/notes/{id}` | Get one note |
| POST | `/api/v1/notes` | Create a note |
| PUT | `/api/v1/notes/{id}` | Replace a note |
| PATCH | `/api/v1/notes/{id}` | Partially update a note |
| DELETE | `/api/v1/notes/{id}` | Delete a note |
| GET | `/api/v1/note-types` | List note type codes |
| GET | `/api/v1/note-groups` | List note group codes |
| GET | `/health/live` | Process liveness check |
| GET | `/health/ready` | Database readiness check |

## Planned future enhancements

- Add assembly versioning and additional OpenAPI examples.
- Enable the commented OAuth 2.0 authentication and authorization wiring with Microsoft Entra ID after provisioning a tenant and API registration; endpoints are currently anonymous.
- Add paging for large result sets, stronger audit identity, team ownership, OpenTelemetry integration (for example Azure Application Insights), and caching/performance improvements.
