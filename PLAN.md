# House Broker MVP — delivery plan

This document captures the phased plan used to satisfy the 2026 .NET assignment while keeping the codebase interview-ready and easy to extend.

## Goals (from the brief)

- Clean Architecture with .NET 8 and MSSQL.
- Identity-based authentication distinguishing **HouseSeeker** vs **Broker**.
- Listing CRUD with validation, integrity, caching, and a public API surface suitable for third parties.
- Commission engine with assignment slabs; **rates configurable in MSSQL**; commission persisted but **only returned to the owning broker**.
- Showcase search with filters and rich listing detail (images, description, broker contact).
- Automated tests for commission logic, listing service logic, and controller wiring with mocked dependencies.

## Phase 0 — solution shape

- Create a multi-project solution: `Domain`, `Application`, `Infrastructure`, `Api`, `Tests`.
- Enforce dependency direction: `Api → Infrastructure, Application` and `Infrastructure → Application, Domain`.

## Phase 1 — domain and persistence

- Model `PropertyListing`, `PropertyImage`, and `CommissionRateRule` with EF Core configurations (precision, lengths, indexes, cascade deletes).
- Integrate ASP.NET Identity with `ApplicationUser` and seed roles.
- Seed default commission rates (editable later in SQL).

## Phase 2 — application services

- Implement `CommissionEngine` in the application layer with explicit slab boundaries (50 lakh / 1 crore) and DB-driven percentages.
- Implement `ListingService` for CRUD/search, broker contact snapshotting, commission persistence, and cache invalidation strategy.
- Add FluentValidation validators for writes and search range rules.

## Phase 3 — API and cross-cutting

- Versioned routes under `/api/v1/...` and Swagger with JWT security scheme for third-party usage.
- JWT bearer authentication + role authorization for broker-only mutations.
- CORS policy for demo third-party consumption (tighten for production).

## Phase 4 — quality gates

- Unit tests: commission engine, listing service caching/commission side effects, listings controller happy-path with mocked collaborators.
- `dotnet build` / `dotnet test` clean.
- Document setup in `README.md` and operating conventions in `RULE.md`.

## Follow-ups (not required for MVP, but sensible next steps)

- Replace in-memory cache with distributed cache for multi-instance deployments.
- File upload pipeline for listing images instead of URL-only references.
- Admin API or portal to edit commission slabs safely (today: direct SQL / future UI).
- Integration tests with `WebApplicationFactory` against LocalDB or Testcontainers.
