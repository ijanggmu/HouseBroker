# House Broker — engineering rules (for humans and agents)

These rules keep the assignment implementation consistent, safe by default, and easy to review in an interview setting.

## Architecture

- **Domain** has entities and stable constants only. No infrastructure references.
- **Application** contains use-cases, validators, interfaces (`Abstractions`), and orchestration logic.
- **Infrastructure** contains EF Core, Identity, JWT implementation, and cache implementations.
- **Api** is a thin edge: HTTP concerns, auth attributes, and model binding only.

## Security and privacy

- **Never expose commission fields** on public listing responses. Broker-only responses may include persisted commission fields.
- JWT signing keys must come from **configuration** (`Jwt:SigningKey`). For real deployments, use user secrets, environment variables, or a secret manager — not committed values.
- Password policy is intentionally strict (length + complexity). Keep it aligned with organisational standards if this graduates beyond a demo.

## Data and migrations

- Schema changes must go through **EF Core migrations** checked into source control.
- On startup, the app applies migrations (`MigrateAsync`) and seeds **non-user** reference data (roles + default commission rates).
- Demo users are seeded **only in Development** to avoid accidental production accounts.

## API conventions

- Public HTTP surface is versioned under `/api/v1`.
- Use `[Authorize(Roles = ...)]` for broker mutations; anonymous read is allowed for showcase endpoints where appropriate.
- Validation failures return **RFC7807**-style problem details (`ValidationProblem`).

## Caching rules

- Search results and public detail reads may be cached with short TTLs.
- Any listing mutation must **invalidate** listing search cache entries and relevant detail cache keys.

## Testing expectations

- Commission tests must cover slab boundaries explicitly (assignment currency semantics).
- Listing service tests should assert side effects that matter (commission persistence, cache invalidation).
- Controller tests should mock **non-virtual** dependencies via small application abstractions (for example `IBrokerProfileProvider`), not `UserManager` directly.

## Git hygiene

- Prefer small, narrative commits with complete sentences in the message body when behaviour is non-trivial.
- Do not commit secrets, local connection strings with credentials, or machine-specific absolute paths.
