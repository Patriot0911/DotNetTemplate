# Module: Examples

Status: placeholder. Reference implementation of a full CRUD feature through all layers; copy it for new modules, delete it when no longer needed.

## Files

| Layer | Path |
|---|---|
| Entity | `DotNetBase.Domain/Entities/Example.cs` |
| DTOs | `DotNetBase.Domain/Models/Examples/` (`CreateExampleRequest`, `UpdateExampleRequest`, `ExampleResponse`) |
| EF config | `DotNetBase.Persistence/Configurations/ExampleConfiguration.cs` |
| Repository | `DotNetBase.Persistence/Interfaces/Repositories/IExampleRepository.cs`, `DotNetBase.Persistence/Repositories/ExampleRepository.cs` |
| Mapping | `DotNetBase.Application/Mappers/ExampleMappingProfile.cs` |
| Use cases | `DotNetBase.Application/Features/Examples/` |
| Controller | `DotNetBase.WebAPI/Controllers/ExamplesController.cs` |

## Data model

Table `Examples`, entity `Example : BaseEntity`.

| Field | Type | Rules |
|---|---|---|
| `Id` | int | PK, identity |
| `Name` | string | required, max 200, indexed |
| `Description` | string? | max 2000 |
| `IsActive` | bool | default `true` |
| `CreatedAt` | DateTime (UTC) | set on create |
| `UpdatedAt` | DateTime? (UTC) | set on update |

## Use cases

| Message | Type | Validation | Behaviour |
|---|---|---|---|
| `GetAllExamplesQuery` | Query → `ExampleResponse[]` | none | All rows ordered by `Id`, projected with `ProjectTo`; cached (`CacheKeys.Examples.All`) |
| `GetExampleByIdQuery(Id)` | Query → `ExampleResponse` | `Id > 0` | 404 if missing (not cached); cached (`CacheKeys.Examples.ById`) |
| `CreateExampleCommand(Model)` | Command → `ExampleResponse` | `Name` required ≤200, `Description` ≤2000 | `IsActive = true` |
| `UpdateExampleCommand(Id, Model)` | Command → `ExampleResponse` | `Id > 0` + same as create | Overwrites `Name`, `Description`, `IsActive`; sets `UpdatedAt`; 404 if missing |
| `DeleteExampleCommand(Id)` | Command → `Unit` | `Id > 0` | Hard delete; 404 if missing |

Caching: group `CacheKeys.Examples` (`CachePolicies.Default`), keys in `DotNetBase.Application/Common/Caching/CacheKeys.Examples.cs`. Create / update / delete invalidate the whole group after `SaveChangesAsync`. See [../components/caching.md](../components/caching.md).

## API

Base route: `api/examples`. Auth: none (placeholder).

| Method | Route | Body | Success |
|---|---|---|---|
| GET | `/` | – | 200 `ExampleResponse[]` |
| GET | `/{id:int}` | – | 200 `ExampleResponse` |
| POST | `/` | `CreateExampleRequest` | 201 `ExampleResponse` + `Location` |
| PUT | `/{id:int}` | `UpdateExampleRequest` | 200 `ExampleResponse` |
| DELETE | `/{id:int}` | – | 204 |

Errors: 400 validation, 404 not found (see [../components/error-handling.md](../components/error-handling.md)).
