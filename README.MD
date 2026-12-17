> [!IMPORTANT]
> **NOTE — Run the self-contained Windows executable**
>
> The published executable defaults to the Production environment when no environment is specified. Run it from the repository root:
>
> ```powershell
> .\PublishedProject\NoteService.Api.exe
> ```
>
> To enable the Development-only OpenAPI document and Scalar UI, set the environment explicitly:
>
> ```powershell
> .\PublishedProject\NoteService.Api.exe --environment Development
> ```
>
> The launcher defaults to Development; pass `Production` to use Production:
>
> ```powershell
> .\RunWebApi.ps1
> .\RunWebApi.ps1 Production
> ```
>
> Keep the adjacent `appsettings.json` files with the executable. SQLite data is stored in `PublishedProject\notes.db` when using the launcher.

# NoteService

NoteService is a .NET 11 controller-based REST service for a simple notes application. `NoteService.slnx` contains the API and separate xUnit projects for business logic and HTTP-to-SQLite integration tests.

## Solution features

- **Layered API:** `src/NoteService.Api` separates controllers, API request/response DTOs, data models, mapping, business services, and repository-based data access.
- **REST and versioning:** Version 1 is in the URI (`/api/v1`). Notes support create (`POST`), replace (`PUT`), partial update (`PATCH`), list/read (`GET`), and delete (`DELETE`). IDs appear in the URI only, not duplicated in create/update JSON.
- **Lookups:** `/api/v1/note-types` and `/api/v1/note-groups` return lookup codes. Note JSON uses `noteTypeCode` and `noteGroupCode` strings; OpenAPI lists the supported codes and request/response examples.
- **Persistence and audit:** EF Core with SQLite stores notes, note types, and note groups. Tables carry create/update timestamps and actor fields. Startup initializes the database and seeds lookup values and at least five notes. Anonymous requests use `system` as the audit actor until identity is enabled.
- **Validation and errors:** FluentValidation runs through an MVC action filter for request DTOs. Invalid requests return `ValidationProblemDetails`; unhandled exceptions return `ProblemDetails` with a trace ID that correlates to console logs.
- **OpenAPI and Scalar:** The base URL redirects to Scalar in Development. OpenAPI JSON and Scalar are not mapped in Production.
- **Health:** `/health/live` reports process liveness, while `/health/ready` checks the database.
- **Logging:** Serilog writes structured request and exception logs to the console. Minimum levels are configured in `src/NoteService.Api/appsettings.json`.
- **OAuth scaffold:** Entra ID JWT bearer authentication and authorization configuration is included but intentionally commented out; all endpoints are currently anonymous.
- **Publishing:** `PublishedProject/NoteService.Api.exe` is a self-contained, single-file win-x64 executable. Trimming is disabled because the controller-based MVC and EF Core reflection paths are not trim-safe; single-file compression and symbol removal reduce the artifact without breaking runtime behavior.

## Run from source

```powershell
dotnet run --project src/NoteService.Api
```

The development base URL opens Scalar. The OpenAPI document is `/openapi/v1.json`; note operations use `/api/v1/notes`.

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

## Security note

Entra ID authentication and authorization are intentionally disabled, and every API endpoint is currently anonymous. Do not expose this service to an untrusted or public network until authentication and authorization are enabled; restrict access with a private network or trusted API gateway in the meantime.

## Tests

```powershell
dotnet test NoteService.slnx
```

## Future enhancements

- Add assembly versioning.
- Enable the commented Entra ID OAuth 2.0 authentication and authorization, including per-user or per-team ownership policies.
- Add paging for large result sets.
- Expand audit fields to identify the people and processes making changes.
- Add teams and corresponding note ownership.
- Add OpenTelemetry integration, for example Azure Application Insights.
- Add caching and further performance improvements.
