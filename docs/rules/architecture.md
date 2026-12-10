# Rules: Architecture

## Layers

| Project | Contains | May reference |
|---|---|---|
| `DotNetBase.Domain` | Entities, enums, request/response models, `BaseEntity` | nothing |
| `DotNetBase.Persistence` | `ApplicationDbContext`, EF configurations, repositories, infrastructure services (JWT, current user, HTTP clients) | Domain |
| `DotNetBase.Application` | Features (CQRS), validators, AutoMapper profiles, app exceptions | Domain, Persistence |
| `DotNetBase.WebAPI` | Controllers, SignalR hubs + hub filters, auth/Swagger setup, exception handler, `Program.cs` | Application, Persistence |

- MUST NOT add references against this direction.
- Domain MUST stay free of NuGet dependencies (BCL only).
- Application MUST NOT depend on ASP.NET Core types (`HttpContext`, `IActionResult`). Use `ICurrentUserService` etc.
- WebAPI MUST NOT contain business logic or query the DbContext directly.

## Where code goes

| Thing | Location |
|---|---|
| Entity | `Domain/Entities/` |
| API request/response DTO | `Domain/Models/<Feature>/` |
| Enum | `Domain/Enums/` |
| EF configuration | `Persistence/Configurations/<Entity>Configuration.cs` |
| Repository interface / impl | `Persistence/Interfaces/Repositories/` / `Persistence/Repositories/` |
| External API client | `Persistence/Interfaces/Api/` + `Persistence/Services/Api/` (typed `HttpClient`) |
| Use case | `Application/Features/<Feature>/{Commands,Queries}/<Name>/` |
| Mapping profile | `Application/Mappers/<Feature>MappingProfile.cs` |
| App exception | `Application/Common/Exceptions/` |
| Controller | `WebAPI/Controllers/<Feature>Controller.cs` |
| SignalR hub / hub filter | `WebAPI/Realtime/Hubs/<Name>Hub.cs` / `WebAPI/Realtime/Filters/` ([realtime.md](realtime.md)) |
| Hub client contract (server → client events) | `Application/Common/Realtime/I<Name>Client.cs` |
| Cache key / group | `Application/Common/Caching/CacheKeys.<Group>.cs` ([../spec/components/caching.md](../spec/components/caching.md)) |
| Host config (auth, swagger, ...) | `WebAPI/Configurations/` |

## Dependency injection

- Persistence: register in `Persistence/DependencyInjection.cs` (`AddRepositories` / `AddServices`).
- Application: `AddApplication()`; handlers are source-generated, validators and profiles are assembly-scanned. Do not register them manually.
- Lifetimes: repositories and anything using `DbContext` → `Scoped`; stateless helpers → `Singleton`.
- MUST NOT call `BuildServiceProvider()` during registration.
