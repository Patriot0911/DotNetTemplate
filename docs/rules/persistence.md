# Rules: Persistence

## Entities

- MUST inherit `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`) unless there is a stated reason not to.
- Use `required` for mandatory non-key properties; nullable types for optional ones.
- Navigation collections: initialise to `new List<T>()`, mark `[JsonIgnore]` if the entity could be serialised.
- Set `UpdatedAt = DateTime.UtcNow` in the handler on every update.

## EF configuration

- One `IEntityTypeConfiguration<T>` per entity in `Persistence/Configurations/`. Picked up automatically by `ApplyConfigurationsFromAssembly`.
- MUST define: table name (`ToTable`, plural), key, max length for every string, required flags, indexes for lookup/FK columns, delete behaviour for relations.
- MUST NOT use data annotations for mapping; Fluent API only.
- Add `DbSet<T>` to `ApplicationDbContext`.

## Repositories

- One interface + implementation per aggregate root: `IXRepository : IRepository<X>`, `XRepository : RepositoryBase<X>`. Register in `Persistence/DependencyInjection.cs`.
- Tracking contract: see [../spec/components/repository.md](../spec/components/repository.md). Use `GetFirst` (tracked) before modifying; `GetAll`/`GetAsync` (no tracking) for reads.
- Custom queries go as methods on the specific repository, not in controllers.
- Multi-repository writes SHOULD use `BeginTransactionAsync`.

## Migrations

- Create: `dotnet ef migrations add <PascalCaseName> --project DotNetBase.Persistence --startup-project DotNetBase.WebAPI`.
- Names describe the change: `AddProducts`, `AddIndexOnProductSku`.
- MUST review generated migration before committing. MUST NOT edit already applied migrations; add a new one.
- Commit migration files together with the entity/configuration change.

Details: [../spec/infrastructure/database.md](../spec/infrastructure/database.md).
