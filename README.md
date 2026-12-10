# DotNetBase

A starter template for ASP.NET Core Web APIs on .NET 10. It is split into layers (Domain, Application, Persistence, WebAPI) and comes with the usual infrastructure already set up: CQRS through Mediator, request validation, EF Core with PostgreSQL, JWT authentication, Redis caching, AutoMapper, Swagger and Docker.

It has no business logic of its own. It ships with two features:

- **Auth** is ready to use. It covers users, registration, login, refresh-token rotation and logout.
- **Example** is a placeholder CRUD that shows how a feature passes through every layer. Copy it when you add your own features, then delete it.

## Stack

| Concern | Library |
|---|---|
| Runtime | .NET 10 / ASP.NET Core |
| CQRS / messaging | [Mediator](https://github.com/martinothamar/Mediator) (source-generated) |
| Validation | FluentValidation (runs as a Mediator pre-processor) |
| ORM / database | EF Core 10 + Npgsql (PostgreSQL) |
| Caching | HybridCache: in-memory L1 + Redis L2, typed keys and invalidation groups |
| Mapping | AutoMapper |
| Auth | Short-lived JWT access tokens. Opaque refresh tokens, stored as hashes and rotated on every use, with reuse detection. Role-based attribute. |
| API docs | Swashbuckle (Swagger UI, Development only) |
| Errors | `IExceptionHandler` that returns RFC 9110 ProblemDetails |

## Project structure

```
DotNetBase.Domain/          Entities, enums, request/response models. No dependencies.
  Common/BaseEntity.cs        Id, CreatedAt, UpdatedAt
  Entities/                   EF entities
  Models/                     DTOs used by the API (requests / responses)
  Enums/AuthRole.cs           Roles used in JWT claims

DotNetBase.Persistence/     Data access and infrastructure services
  Contexts/                   ApplicationDbContext
  Configurations/             IEntityTypeConfiguration<T> (picked up automatically)
  Interfaces/                 IRepository<T>, repository interfaces, ICurrentUserService, ICacheService
  Repositories/               RepositoryBase<T> and concrete repositories
  Caching/                    CacheKey<T>, CacheGroup, CachePolicy / CachePolicies
  Services/                   JwtTokenService, PasswordHasher, CurrentUserService, CacheService
  Helpers/                    JwtAuthOptions, AuthClaims, RefreshTokenHelper
  DependencyInjection.cs      AddInfrastructure()

DotNetBase.Application/     Use cases (CQRS)
  Features/<Feature>/
    Commands/<Name>/          Command, CommandValidator, CommandHandler
    Queries/<Name>/           Query, QueryValidator, QueryHandler
  Mappers/                    AutoMapper profiles (picked up automatically)
  Common/Caching/             CacheKeys catalog (one file per group)
  Common/Exceptions/          NotFoundException, ...
  Common/Processors/          ValidationPreProcessor
  DependencyInjection.cs      AddApplication()

DotNetBase.WebAPI/          HTTP host
  Controllers/                Thin controllers that only call ISender.Send(...)
  Configurations/             Auth and AutoMapper registration
  Attributes/                 [SysAuthorize(AuthRole...)]
  GlobalExceptionHandler.cs   Maps exceptions to HTTP status codes
  Program.cs
  DotNetBase.WebAPI.sln       Solution file
  DotNetBase.WebAPI.http      Ready-made requests for the Example endpoints

Dockerfile                  Multi-stage build of the API image
docker-compose.dev.yml      Development: backing services only (PostgreSQL, Redis)
docker-compose.prod.yml     Production: API + PostgreSQL + Redis
.env.example                Variables for both compose files (copy to .env)
```

Dependency direction: `WebAPI → Application → Persistence → Domain`.

## Project rules and specifications

The rules and specifications for this project are in `docs/`. Each file covers one topic, and the files are short so that people and AI agents can read only what a task needs.

- [docs/index.md](docs/index.md) is the entry point. It lists the core rules and links to every other file.
- `docs/rules/` explains how to write code: architecture, CQRS, persistence, API, security, coding style.
- `docs/spec/` describes what already exists: modules, cross-cutting components, infrastructure.
- `docs/templates/` contains skeletons for new module and component specs.

`CLAUDE.md` tells AI agents to start from `docs/index.md`. When you start a new project from the template, fill in `docs/spec/overview.md`.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL 14+ (or Docker)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Starting a new project from the template

### 1. Copy the template

```bash
cp -R DotNetBase MyApp      # or clone the repository into a new folder
cd MyApp
rm -rf .git && git init     # if you copied a git checkout
```

### 2. Rename `DotNetBase` to your project name

Run this from the repository root. It replaces the name inside every file, renames files and folders, and generates a new `UserSecretsId` so the new project does not share secrets with the template. It works with both macOS (BSD) and GNU `sed`.

```bash
OLD=DotNetBase
NEW=MyApp

# 1. Replace the name inside files
grep -rlI "$OLD" --exclude-dir=bin --exclude-dir=obj --exclude-dir=.git . \
  | xargs sed -i.bak "s/$OLD/$NEW/g"
find . -name '*.bak' -delete

# 2. Rename files and folders (deepest first)
find . -depth -name "*$OLD*" -not -path './.git/*' | while read -r p; do
  mv "$p" "$(dirname "$p")/$(basename "$p" | sed "s/$OLD/$NEW/g")"
done

# 3. Give the new project its own user-secrets id
NEWID=$(uuidgen | tr 'A-Z' 'a-z')
sed -i.bak "s#<UserSecretsId>.*</UserSecretsId>#<UserSecretsId>$NEWID</UserSecretsId>#" \
  "$NEW.WebAPI/$NEW.WebAPI.csproj" && rm "$NEW.WebAPI/$NEW.WebAPI.csproj.bak"

dotnet build "$NEW.WebAPI/$NEW.WebAPI.sln"
```

The examples below use the original `DotNetBase` name. Replace it with yours.

### 3. Configure secrets

`appsettings.json` contains only placeholders. Set real values with user-secrets locally, or with environment variables in other environments (`JWT__Secret`, `ConnectionStrings__DefaultConnection`, ...).

```bash
cd DotNetBase.WebAPI
dotnet user-secrets set "JWT:Secret" "$(openssl rand -base64 48)"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=dotnetbase;Username=postgres;Password=postgres"
dotnet user-secrets set "AutoMapper:Key" "<your AutoMapper license key>"   # optional in development
cd ..
```

| Key | Required | Notes |
|---|---|---|
| `JWT:Secret` | yes | HMAC-SHA256 signing key, at least 32 bytes. |
| `JWT:Issuer` | no | Defaults to `DotNetBase`. |
| `ConnectionStrings:DefaultConnection` | yes | PostgreSQL connection string. |
| `ConnectionStrings:Redis` | no | Redis for the L2 cache. Defaults to `localhost:6379`; empty means in-process cache only. |
| `AutoMapper:Key` | production | Without it AutoMapper logs a license warning at startup. Development and testing are allowed. |

### 4. Start PostgreSQL and Redis

The dev compose file runs only the backing services. The API itself runs on your machine (`dotnet run` or your IDE), so you keep hot reload and the debugger.

```bash
docker compose -f docker-compose.dev.yml up -d
```

With no `.env` file the database uses `postgres` / `postgres` on port `5432`, which matches the connection string in step 3. Redis listens on port `6379` without a password (`REDIS_PORT` to change it). If port 5432 is already taken, set `POSTGRES_PORT` in `.env` and change the port in the connection string to match.

Stop it with `docker compose -f docker-compose.dev.yml down`. Add `-v` to also delete the database volume.

### 5. Create and apply the first migration

The template ships without migrations. Create the first one after you have added your own entities, or straight away to try out `Example`.

```bash
dotnet ef migrations add InitialCreate \
  --project DotNetBase.Persistence --startup-project DotNetBase.WebAPI

dotnet ef database update \
  --project DotNetBase.Persistence --startup-project DotNetBase.WebAPI
```

### 6. Run

```bash
dotnet run --project DotNetBase.WebAPI --launch-profile Dev
```

- Swagger UI: http://localhost:5240/swagger
- Sample requests: open `DotNetBase.WebAPI/DotNetBase.WebAPI.http` in VS Code (REST Client) or Rider / Visual Studio.

## Adding a feature

Use the `Example` feature as the reference. For a new entity called `Product`:

1. **Entity:** create `Domain/Entities/Product.cs` and inherit from `BaseEntity`.
2. **Models:** add request and response DTOs in `Domain/Models/Products/`.
3. **EF configuration:** create `Persistence/Configurations/ProductConfiguration.cs` that implements `IEntityTypeConfiguration<Product>`. `ApplicationDbContext` picks it up automatically.
4. **DbSet:** add `public DbSet<Product> Products { get; set; }` to `ApplicationDbContext`.
5. **Repository:** add `IProductRepository : IRepository<Product>` and `ProductRepository : RepositoryBase<Product>`, then register them in `Persistence/DependencyInjection.cs → AddRepositories()`.
6. **Mapping:** add `Application/Mappers/ProductMappingProfile.cs`. Profiles in the Application assembly are registered automatically.
7. **Use cases:** in `Application/Features/Products/`, add one folder per command or query. Each folder holds:
   - `XxxCommand` / `XxxQuery`: a `record` implementing `ICommand<T>` / `IQuery<T>`.
   - `XxxValidator`: an `AbstractValidator<T>`. It is optional and runs automatically before the handler.
   - `XxxHandler`: an `ICommandHandler<,>` / `IQueryHandler<,>`. Handlers are found by the source generator.
8. **Controller:** add `WebAPI/Controllers/ProductsController.cs`. Keep it thin: build the command or query and call `sender.Send(...)`.
9. **Migration:** `dotnet ef migrations add AddProducts --project DotNetBase.Persistence --startup-project DotNetBase.WebAPI`.

When you no longer need the placeholder, delete everything named `Example` / `Examples`:

- the entity, the models, the configuration, the repository and its interface;
- the mapping profile, the feature folder and the controller;
- the `DbSet` and the DI registration;
- the requests in the `.http` file.

## Conventions and built-in behaviour

### Errors

Throw exceptions from handlers. `GlobalExceptionHandler` turns them into ProblemDetails responses:

| Exception | Status |
|---|---|
| `FluentValidation.ValidationException` | 400, with an `errors[]` list (property, message, severity) |
| `NotFoundException` | 404 |
| `UnauthorizedAccessException` | 401 |
| anything else | 500 |

To map a new exception type, add a case to `MapException`.

### Repositories

`RepositoryBase<T>` provides the common CRUD methods. Some of them return entities that EF does not track, so changes to those entities are not saved:

- `GetAll()` and `GetAsync(...)` use `AsNoTracking`. Use them for reads.
- `GetFirst(...)` returns a tracked entity. Use it when you modify the entity and then call `SaveChangesAsync()`.
- `BeginTransactionAsync(...)` is available for operations that span several repositories.

### Caching

Inject `ICacheService` into a handler and use the typed keys from `Application/Common/Caching/CacheKeys.*.cs`:

```csharp
return await cache.GetOrCreateAsync(CacheKeys.Examples.ById(id), async ct => /* load */, cancellationToken);
await cache.RemoveGroupAsync(CacheKeys.Examples.Group, cancellationToken); // after SaveChangesAsync
```

Keys belong to a `CacheGroup` with a lifetime preset (`CachePolicies.Static` for static dictionaries, `Default`, `Short`). Add a group as a new `CacheKeys.<Group>.cs` file. Details: [docs/spec/components/caching.md](docs/spec/components/caching.md).

### Authentication and authorization

The `api/auth` endpoints are ready to use:

| Endpoint | What it does |
|---|---|
| `POST /register` | Creates a user and returns a token pair. |
| `POST /login` | Returns a token pair. |
| `POST /refresh` | Exchanges a refresh token for a new pair. |
| `POST /logout` | Ends the current session. |
| `POST /logout-all` | Ends all of the user's sessions. |
| `GET /me` | Returns the current user. |

**How the tokens work.** After login or registration the client gets two tokens:

- The **access token** is a short-lived JWT, valid for 15 minutes by default. Send it as `Authorization: Bearer <token>`.
- The **refresh token** is a random string, valid for 14 days by default. The database stores only its SHA-256 hash.

When the access token expires, the client calls `/refresh` with the refresh token. The response contains a new pair, and the old refresh token stops working. Keep the newest refresh token after every refresh.

If an already-used refresh token is presented again, the API treats it as stolen and ends the whole session.

**Logout and session validation.** By default an access token stays valid after logout until it expires. Set `JWT:ValidateSession=true` to reject it straight away. This costs one database query per authenticated request.

**Rate limits.** `login` and `register` are limited per client IP:

- `login`: 10 requests per minute by default.
- `register`: 5 requests per 5 minutes by default.

When a client goes over the limit, the API returns `429` with a `Retry-After` header. To change the limits, set `RateLimiting:Login` and `RateLimiting:Register`.

If the API runs behind a reverse proxy, also set `ForwardedHeaders:Enabled=true`. Without it the API sees the proxy's IP, so all clients share one limit. Turn it on only when clients cannot reach the API directly. Otherwise they can fake their IP in the `X-Forwarded-For` header and get around the limits.

Details: [docs/spec/components/rate-limiting.md](docs/spec/components/rate-limiting.md).

To protect an endpoint:

- `[SysAuthorize]` requires an authenticated user. Otherwise the request gets 401.
- `[SysAuthorize(AuthRole.Admin)]` also requires one of the listed roles. Otherwise the request gets 403.

Other notes:

- To read the current user in a handler, inject `ICurrentUserService` (`UserId`, `Email`, `DisplayName`, `SessionId`).
- Add roles to `Domain/Enums/AuthRole.cs`.
- New users always get the `User` role. To make the first admin, update the `Role` column in the `Users` table.

Full details: [docs/spec/modules/auth.md](docs/spec/modules/auth.md) and [docs/spec/components/auth.md](docs/spec/components/auth.md).

### Registering services

- Infrastructure services, repositories and typed `HttpClient`s go in `Persistence/DependencyInjection.cs`.
- Application-level services go in `Application/DependencyInjection.cs`.
- Host and web concerns go in `WebAPI/Program.cs` or `WebAPI/Configurations/`.

## Production deployment (Docker Compose)

`docker-compose.prod.yml` builds the API image from the `Dockerfile` and runs it together with PostgreSQL and Redis.

```bash
cp .env.example .env
# Fill in at least POSTGRES_PASSWORD, REDIS_PASSWORD and JWT_SECRET (e.g. `openssl rand -base64 48`)

docker compose -f docker-compose.prod.yml up -d --build
```

How the stack behaves:

- **Startup order:** the API waits until PostgreSQL and Redis pass their health checks.
- **Required secrets:** Compose refuses to start if `POSTGRES_PASSWORD`, `REDIS_PASSWORD` or `JWT_SECRET` is empty.
- **Database access:** the database and Redis have no published ports, so only the API can reach them, over the compose network. The API listens on `API_PORT` (default `8080`).
- **Migrations:** when `MIGRATE_ON_STARTUP=true` (the default), the API applies pending EF Core migrations on startup. This is controlled by the `Database:MigrateOnStartup` setting. Set it to `false` if you run migrations from a CI/CD step instead.
- **HTTPS:** the container serves plain HTTP. Put a reverse proxy (nginx, Traefik, Caddy, ...) in front of it to terminate TLS.
- **Swagger:** it is disabled, because the environment is `Production`.

Useful commands:

```bash
docker compose -f docker-compose.prod.yml logs -f api
docker compose -f docker-compose.prod.yml down        # keeps the database volume
```

To build only the image: `docker build -t dotnetbase-api .` (run it from the repository root).

## License

See [LICENSE.txt](LICENSE.txt).
