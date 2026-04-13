# House Broker MVP (.NET 8 + MSSQL)

Minimum Viable Product for a **House Broker Application** built with **.NET 8**, **MSSQL**, and **Clean Architecture**. Brokers create and manage listings. House seekers search and view public listings. Estimated broker **commission** is persisted but only visible to the **broker who owns** a listing.

Engineering conventions and constraints for this assignment are captured in `RULE.md`.

## Assignment coverage

| Requirement | Implementation |
|---|---|
| Clean Architecture | `Domain` (entities), `Application` (use-cases), `Infrastructure` (EF/Identity/cache), `Api` (thin HTTP edge) |
| Authentication | ASP.NET Core Identity + JWT bearer |
| Roles (seeker vs broker) | Identity roles + `[Authorize(Roles = ...)]` |
| Listings CRUD | EF Core repositories + `ListingService` orchestration |
| Expose API for third party | Versioned endpoints under `/api/v1` + permissive demo CORS policy |
| Validation | FluentValidation; invalid input returns RFC7807 `ValidationProblemDetails` |
| Caching | In-memory caching of search + public detail with short TTLs; invalidation on writes |
| Rate limiting | ASP.NET Core rate limiter middleware (global sliding window + stricter auth fixed window policy) |
| Commission engine | Slab boundaries match assignment; percentages come from DB (`CommissionRateRules`) |
| Commission visibility | Public listing DTO excludes commission; broker DTO includes commission only for owner |
| Search / filters | `GET /api/v1/listings/search` with query filters |
| Unit testing | Commission + listing orchestration + controller tests with mocked abstractions |

## Architecture (high level)

```mermaid
flowchart TB
  Client[Client / third party] --> Api[HouseBroker.Api]
  Api --> App[HouseBroker.Application]
  App --> Domain[HouseBroker.Domain]
  Infra[HouseBroker.Infrastructure] --> App
  Infra --> Domain
  Infra --> Sql[(MSSQL)]
```

## Prerequisites

- [.NET SDK 8.x](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB works with the default connection string in `src/HouseBroker.Api/appsettings.json`)

## Quick start (local)

From the repository root:

```powershell
cd C:\path\to\HouseBroker
dotnet restore HouseBroker.slnx
dotnet build HouseBroker.slnx
dotnet test HouseBroker.slnx
dotnet run --project src/HouseBroker.Api/HouseBroker.Api.csproj
```

On first run the API:

1. Applies EF Core migrations (`MigrateAsync`).
2. Seeds roles and default commission rate rules.
3. Seeds demo users only in **Development**.

Swagger UI (Development): `https://localhost:<port>/swagger`

## Quick start (Docker Compose)

From the repository root:

1. Create an env file from the template:

```powershell
copy .env.example .env
```

2. Update `.env` with strong values for:
   - `SA_PASSWORD` (SQL Server complexity rules apply)
   - `JWT_SIGNING_KEY` (at least 32 chars)

3. Build and run:

```powershell
docker compose up --build
```

4. Open:
   - API: `http://localhost:8080`
   - Swagger: `http://localhost:8080/swagger`

To stop:

```powershell
docker compose down
```

To stop and remove DB volume:

```powershell
docker compose down -v
```

### Demo accounts (Development only)

| Email | Password | Role |
|---|---|---|
| `broker@demo.local` | `Broker!234` | `Broker` |
| `seeker@demo.local` | `Seeker!234` | `HouseSeeker` |

## Health check

- Endpoint: `GET /health`
- Purpose: lightweight service liveness signal for containers, orchestrators, and uptime probes.
- Response example:

```json
{
  "status": "Healthy",
  "totalDurationMs": 0.4
}
```

## Configuration

### Database

- `ConnectionStrings:DefaultConnection` (API project `appsettings.json`)

### JWT

| Key | Purpose |
|---|---|
| `Jwt:Issuer` | Token issuer |
| `Jwt:Audience` | Token audience |
| `Jwt:SigningKey` | Symmetric key (keep in secrets for anything beyond local demos) |
| `Jwt:ExpiryMinutes` | Token lifetime |
| `Jwt:RefreshTokenExpiryDays` | Refresh token lifetime in days |

For local overrides, prefer user secrets:

```powershell
cd src\HouseBroker.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:SigningKey" "<a long random secret (32+ chars)>"
```

## Logging (Serilog)

Serilog is wired in `src/HouseBroker.Api/Program.cs` and configured via:

- `src/HouseBroker.Api/appsettings.json` → `Serilog` (console sink by default)
- `src/HouseBroker.Api/appsettings.Development.json` → overrides for development verbosity

HTTP request logging is enabled via `UseSerilogRequestLogging()`.

## Centralized error handling (RFC 7807)

- Validation failures return `ValidationProblemDetails` (`400 Bad Request`).
- Unhandled exceptions are handled centrally and returned as `ProblemDetails` with:
  - `Content-Type: application/problem+json`
  - `traceId` included in `extensions` for correlation
  - Generic message for `500` in non-development environments

## HTTP API (v1)

Base path: `/api/v1`

Pagination defaults for listing search:

- `page` default: `1` (must be `>= 1`)
- `pageSize` default: `20` (allowed range: `1..100`)

| Method | Route | Auth | Notes |
|---|---|---|---|
| POST | `/auth/register` | Anonymous | Register as `HouseSeeker` or `Broker` |
| POST | `/auth/login` | Anonymous | Returns JWT |
| POST | `/auth/refresh` | Anonymous | Rotates refresh token and issues a new access token |
| POST | `/auth/revoke` | Bearer | Revokes the current user refresh token |
| GET | `/auth/me` | Bearer | Returns id/email/roles |
| GET | `/health` | Anonymous | Service liveness probe |
| GET | `/listings/search` | Anonymous | Filter by `city`, `location`, `minPrice`, `maxPrice`, `propertyType`, `page`, `pageSize` |
| GET | `/listings/{id}` | Anonymous | Public detail; broker gets broker DTO only for own listing |
| POST | `/listings` | Broker | Create listing |
| PUT | `/listings/{id}` | Broker | Update listing (owner) |
| DELETE | `/listings/{id}` | Broker | Delete listing (owner) |

### Listing images

The listing write APIs accept `ImageUrls` (absolute URLs), and this MVP intentionally stores URL references instead of binary uploads.

If assignment scope later requires first-party file uploads, add a dedicated upload API backed by MinIO/S3-compatible object storage and persist the returned object URLs in `ImageUrls`.

## Commission rules (DB configurable)

Commission slab boundaries (assignment):

- If price < 5,000,000 → slab `BelowFiftyLakh`
- If 5,000,000 ≤ price ≤ 10,000,000 → slab `BetweenFiftyLakhAndOneCrore`
- If price > 10,000,000 → slab `AboveOneCrore`

Commission percentages are stored in MSSQL table `CommissionRateRules` (`SlabKey` → `RatePercent`).

## Refresh token flow

- `POST /api/v1/auth/login` and `POST /api/v1/auth/register` now return:
  - short-lived `accessToken`
  - long-lived `refreshToken`
  - `refreshTokenExpiresAtUtc`
- `POST /api/v1/auth/refresh` accepts `refreshToken` and rotates it (old token becomes invalid).
- `POST /api/v1/auth/revoke` clears the current user's refresh token (logout-style revoke).
- Refresh tokens are stored as SHA-256 hashes in the user table (not plain text).

## Notes on the Domain model

Entities inherit `BaseEntity<TKey>` in `HouseBroker.Domain.Common` to standardize identity:

- `PropertyListing` / `PropertyImage`: `Guid`
- `CommissionRateRule`: `int`

## Troubleshooting

| Symptom | What to check |
|---|---|
| SQL connection fails | LocalDB installed/running, or update `DefaultConnection` to a real SQL Server instance |
| 401 after login | JWT signing key mismatch, wrong issuer/audience, key too short |
| Demo users missing | Ensure `ASPNETCORE_ENVIRONMENT=Development` |
| Docker SQL never becomes healthy | Check `SA_PASSWORD` complexity and avoid special characters that need extra shell escaping |

## Recommended production enhancements

- **Object storage for listing media**: move from URL-only images to managed uploads with MinIO/S3-compatible buckets, presigned upload URLs, virus scan hooks, and lifecycle policies.
- **Secret management**: use HashiCorp Vault (or cloud secret manager) for `Jwt:SigningKey`, database credentials, and third-party keys; avoid long-lived secrets in env files.
- **Health/readiness checks**: extend `/health` with dependency checks (SQL, cache, object storage) and expose separate readiness/liveness endpoints for orchestrators.
- **Observability**: add OpenTelemetry traces/metrics, centralized log shipping, and alerting on auth failures, 5xx rates, and latency SLAs.
- **Resilience patterns**: introduce retry/circuit-breaker policies (Polly) for external dependencies and idempotency keys for critical mutation endpoints.
