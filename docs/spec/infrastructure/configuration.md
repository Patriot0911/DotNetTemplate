# Infrastructure: Configuration

Sources (later wins): `appsettings.json` → `appsettings.{Environment}.json` → user-secrets (Development) → environment variables (`:` → `__`).

## Keys

| Key | Required | Default | Used by |
|---|---|---|---|
| `ConnectionStrings:DefaultConnection` | yes | local placeholder | `Program.cs` → `UseNpgsql` |
| `JWT:Secret` | yes | – (throws on use) | `JwtAuthOptions`; ≥32 bytes |
| `JWT:Issuer` | no | `DotNetBase` | `JwtAuthOptions` |
| `JWT:AccessTokenMinutes` | no | `15` | Access token lifetime |
| `JWT:RefreshTokenDays` | no | `14` | Refresh token lifetime |
| `JWT:ValidateSession` | no | `false` | Check session revocation on every request (1 DB query) |
| `AutoMapper:Key` | prod | empty (license warning) | `AutoMapperConfiguration` |
| `Database:MigrateOnStartup` | no | `false` | `Program.cs`, applies EF migrations on start |
| `ASPNETCORE_ENVIRONMENT` | no | `Production` | Swagger + EF detailed errors only in `Development` |

## Compose `.env` variables

Defined in `.env.example`, consumed by `docker-compose.*.yml`.

| Variable | Maps to | Compose file |
|---|---|---|
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | Postgres container + connection string | dev, prod |
| `POSTGRES_PORT` | host port of DB | dev |
| `API_PORT` | host port of API | prod |
| `JWT_SECRET` | `JWT__Secret` | prod (required) |
| `JWT_ISSUER` | `JWT__Issuer` | prod |
| `JWT_ACCESS_TOKEN_MINUTES` | `JWT__AccessTokenMinutes` | prod (default `15`) |
| `JWT_REFRESH_TOKEN_DAYS` | `JWT__RefreshTokenDays` | prod (default `14`) |
| `JWT_VALIDATE_SESSION` | `JWT__ValidateSession` | prod (default `false`) |
| `AUTOMAPPER_KEY` | `AutoMapper__Key` | prod |
| `MIGRATE_ON_STARTUP` | `Database__MigrateOnStartup` | prod (default `true`) |
