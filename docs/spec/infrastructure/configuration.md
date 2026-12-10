# Infrastructure: Configuration

Sources (later wins): `appsettings.json` → `appsettings.{Environment}.json` → user-secrets (Development) → environment variables (`:` → `__`).

## Keys

| Key | Required | Default | Used by |
|---|---|---|---|
| `ConnectionStrings:DefaultConnection` | yes | local placeholder | `Program.cs` → `UseNpgsql` |
| `ConnectionStrings:Redis` | no (prod: yes) | `localhost:6379,abortConnect=false` | Redis L2 cache; empty = in-process cache only ([../components/caching.md](../components/caching.md)) |
| `Caching:KeyPrefix` | no | `dotnetbase:` | Prefix of every Redis key |
| `Caching:MaximumPayloadBytes` | no | `1048576` | Larger values are not cached |
| `JWT:Secret` | yes | – (throws on use) | `JwtAuthOptions`; ≥32 bytes |
| `JWT:Issuer` | no | `DotNetBase` | `JwtAuthOptions` |
| `JWT:AccessTokenMinutes` | no | `15` | Access token lifetime |
| `JWT:RefreshTokenDays` | no | `14` | Refresh token lifetime |
| `JWT:ValidateSession` | no | `false` | Check session revocation on every request (1 DB query) |
| `RateLimiting:Login:PermitLimit` / `:WindowSeconds` | no | `10` / `60` | Login attempts per client IP per sliding window |
| `RateLimiting:Register:PermitLimit` / `:WindowSeconds` | no | `5` / `300` | Registrations per client IP per sliding window |
| `Realtime:KeepAliveIntervalSeconds` / `:ClientTimeoutIntervalSeconds` | no | `15` / `30` | SignalR ping interval / client timeout; timeout MUST be ≥ 2 × keep-alive |
| `Realtime:MaximumReceiveMessageSizeBytes` | no | `32768` | Max incoming hub message |
| `Realtime:MaximumParallelInvocationsPerClient` | no | `1` | Concurrent hub calls per connection |
| `ForwardedHeaders:Enabled` | no | `false` | Use `X-Forwarded-For`/`-Proto` for client IP. Enable ONLY behind a reverse proxy |
| `AutoMapper:Key` | prod | empty (license warning) | `AutoMapperConfiguration` |
| `Database:MigrateOnStartup` | no | `false` | `Program.cs`, applies EF migrations on start |
| `ASPNETCORE_ENVIRONMENT` | no | `Production` | Swagger + EF detailed errors only in `Development` |

## Compose `.env` variables

Defined in `.env.example`, consumed by `docker-compose.*.yml`.

| Variable | Maps to | Compose file |
|---|---|---|
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | Postgres container + connection string | dev, prod |
| `POSTGRES_PORT` | host port of DB | dev |
| `REDIS_PORT` | host port of Redis | dev |
| `REDIS_PASSWORD` | Redis `requirepass` + `ConnectionStrings__Redis` | prod (required) |
| `REDIS_MAXMEMORY` | Redis `maxmemory` (`allkeys-lru`) | prod (default `256mb`) |
| `CACHE_KEY_PREFIX` | `Caching__KeyPrefix` | prod (default `dotnetbase:`) |
| `API_PORT` | host port of API | prod |
| `JWT_SECRET` | `JWT__Secret` | prod (required) |
| `JWT_ISSUER` | `JWT__Issuer` | prod |
| `JWT_ACCESS_TOKEN_MINUTES` | `JWT__AccessTokenMinutes` | prod (default `15`) |
| `JWT_REFRESH_TOKEN_DAYS` | `JWT__RefreshTokenDays` | prod (default `14`) |
| `JWT_VALIDATE_SESSION` | `JWT__ValidateSession` | prod (default `false`) |
| `RATE_LIMIT_LOGIN_PERMITS`, `RATE_LIMIT_LOGIN_WINDOW_SECONDS` | `RateLimiting__Login__*` | prod (default `10` / `60`) |
| `RATE_LIMIT_REGISTER_PERMITS`, `RATE_LIMIT_REGISTER_WINDOW_SECONDS` | `RateLimiting__Register__*` | prod (default `5` / `300`) |
| `FORWARDED_HEADERS_ENABLED` | `ForwardedHeaders__Enabled` | prod (default `false`) |
| `AUTOMAPPER_KEY` | `AutoMapper__Key` | prod |
| `MIGRATE_ON_STARTUP` | `Database__MigrateOnStartup` | prod (default `true`) |
