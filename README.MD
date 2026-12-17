# NoteService

NoteService is a .NET 11 controller-based REST API for creating and managing notes. The solution contains the API, unit tests, and SQLite-backed integration tests.

## Design

- `src/NoteService.Api` contains version-ready HTTP controllers, request/response API models, business services, repository abstractions, Entity Framework Core data models, and database configuration.
- `tests/NoteService.UnitTests` covers business and mapping behavior.
- `tests/NoteService.IntegrationTests` exercises the HTTP endpoints using a real SQLite database.
- Notes reference `NoteType` and `NoteGroup` lookups by code in the API. Database lookup rows use short identifiers and include code, name, description, and audit metadata.
- The database is initialized and seeded with lookup values and at least five example notes when the service starts.
- In Development, OpenAPI JSON and Scalar UI are enabled. Browse to the service root to open Scalar.

## Run locally

```powershell
dotnet run --project src/NoteService.Api
```

The API listens on the URLs shown by ASP.NET Core. In Development, use the base URL for Scalar, `/openapi/v1.json` for OpenAPI, and `/api/notes` for note operations.

## API endpoints

| Method | Path | Purpose |
|---|---|---|
| GET | `/api/notes` | List notes |
| GET | `/api/notes/{id}` | Get one note |
| POST | `/api/notes` | Create a note |
| PUT | `/api/notes/{id}` | Replace a note |
| PATCH | `/api/notes/{id}` | Partially update a note |
| DELETE | `/api/notes/{id}` | Delete a note |
| GET | `/api/note-types` | List note type codes |
| GET | `/api/note-groups` | List note group codes |

## Planned future enhancements

- Add API versioning and richer OpenAPI examples.
- Enable OAuth 2.0 authentication and authorization with Microsoft Entra ID.
- Add FluentValidation, structured Serilog logging, and health monitoring.
- Add paging for large result sets, stronger audit identity, team ownership, OpenTelemetry integration (for example Azure Application Insights), and caching/performance improvements.
