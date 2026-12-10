# Infrastructure: Deployment

## Files

| Path | Role |
|---|---|
| `Dockerfile` | Multi-stage build: `sdk:10.0` → `aspnet:10.0`; listens on 8080 (HTTP) |
| `.dockerignore` | Excludes `bin/`, `obj/`, `.git`, `.env`, docs |
| `docker-compose.dev.yml` | Backing services only (PostgreSQL, Redis). API runs locally via `dotnet run` |
| `docker-compose.prod.yml` | `api` (built from `Dockerfile`) + `postgres` + `redis` |
| `.env.example` | Variables for both compose files |

## Dev

```bash
docker compose -f docker-compose.dev.yml up -d
dotnet run --project DotNetBase.WebAPI --launch-profile Dev   # http://localhost:5240/swagger
```

- Project name `dotnetbase-dev`; DB on host port `POSTGRES_PORT` (5432), volume `postgres-data`.
- Redis on host port `REDIS_PORT` (6379), no password, no volume.

## Prod

```bash
cp .env.example .env   # set POSTGRES_PASSWORD, REDIS_PASSWORD, JWT_SECRET
docker compose -f docker-compose.prod.yml up -d --build
```

- Project name `dotnetbase`. `api` starts after `postgres` (`pg_isready`) and `redis` (`redis-cli ping`) are healthy.
- Postgres has no published port; reachable only as `postgres:5432` inside the compose network.
- Redis: password-protected, no published port, no persistence (cache only), `maxmemory` = `REDIS_MAXMEMORY` with `allkeys-lru` eviction.
- Compose fails fast if `POSTGRES_PASSWORD`, `REDIS_PASSWORD` or `JWT_SECRET` is empty.
- Migrations applied on startup (`MIGRATE_ON_STARTUP=true`).
- HTTP only; TLS must be terminated by a reverse proxy in front of `api`. With a proxy, set `FORWARDED_HEADERS_ENABLED=true` and stop publishing `API_PORT` publicly, so rate limits see real client IPs and cannot be spoofed ([../components/rate-limiting.md](../components/rate-limiting.md)).
- Swagger disabled (`ASPNETCORE_ENVIRONMENT=Production`).
- SignalR (`/hubs/*`): the reverse proxy MUST forward WebSocket upgrades (`Upgrade` / `Connection` headers) and use a read timeout above `Realtime:ClientTimeoutIntervalSeconds`. Hub URLs carry `access_token` in the query: the proxy MUST NOT log query strings for `/hubs/*`. One API instance only until scale-out is set up ([../components/realtime.md](../components/realtime.md)).

All variables: [configuration.md](configuration.md).
