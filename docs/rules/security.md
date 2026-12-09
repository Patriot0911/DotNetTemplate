# Rules: Security

- Secrets (JWT secret, DB passwords, license keys, API keys) MUST NOT be committed. `appsettings*.json` holds placeholders only.
  - Local: `dotnet user-secrets` (WebAPI project).
  - Docker/prod: env vars from `.env` (git-ignored). Template: `.env.example`.
- New config keys MUST be documented in [../spec/infrastructure/configuration.md](../spec/infrastructure/configuration.md) and, if used in prod, added to `.env.example` and `docker-compose.prod.yml`.
- Every non-public endpoint MUST have `[SysAuthorize]` (with roles where needed). Public endpoints SHOULD be explicitly reviewed.
- Every SignalR hub MUST have `[Authorize]` (roles via `[Authorize(Roles = ...)]`, not `[SysAuthorize]`). See [realtime.md](realtime.md).
- Get the current user via `ICurrentUserService`, never from request body/query.
- MUST NOT log secrets, tokens or personal data. `EnableSensitiveDataLogging` stays Development-only.
- MUST NOT return stack traces or internal exception details for 5xx outside Development.
- Validate all external input with FluentValidation.
- Use parameterised queries only (EF LINQ / `FromSqlInterpolated`); never concatenate SQL.

Auth details: [../spec/components/auth.md](../spec/components/auth.md).
