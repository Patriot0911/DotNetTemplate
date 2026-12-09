# Module: <Name>

Status: <draft | active | deprecated>. <One line: what the module does.>

## Files

| Layer | Path |
|---|---|
| Entity | `DotNetBase.Domain/Entities/<Entity>.cs` |
| DTOs | `DotNetBase.Domain/Models/<Feature>/` |
| EF config | `DotNetBase.Persistence/Configurations/<Entity>Configuration.cs` |
| Repository | `DotNetBase.Persistence/Repositories/<Entity>Repository.cs` |
| Mapping | `DotNetBase.Application/Mappers/<Entity>MappingProfile.cs` |
| Use cases | `DotNetBase.Application/Features/<Feature>/` |
| Controller | `DotNetBase.WebAPI/Controllers/<Feature>Controller.cs` |

## Data model

Table `<Table>`, entity `<Entity> : BaseEntity`.

| Field | Type | Rules |
|---|---|---|
| | | |

Relations: <entity → entity, cardinality, delete behaviour>.

## Business rules

- <Invariant / rule. Where it is enforced (validator / handler).>

## Use cases

| Message | Type | Validation | Behaviour |
|---|---|---|---|
| | | | |

## API

Base route: `api/<route>`. Auth: <roles>.

| Method | Route | Body | Success |
|---|---|---|---|
| | | | |

## Dependencies

- <Other modules/components/external systems, with links.>

## Open questions

- <Unresolved decisions.>
