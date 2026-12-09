# Infrastructure: Database

- Engine: PostgreSQL 16 (image `postgres:16-alpine`), provider `Npgsql.EntityFrameworkCore.PostgreSQL` 10.x, EF Core 10.
- Context: `DotNetBase.Persistence/Contexts/ApplicationDbContext.cs`, registered in `Program.cs` (scoped).
- Configurations: auto-applied from the Persistence assembly (`ApplyConfigurationsFromAssembly`).
- Seed data: `ApplicationDbContext.SeedData` (`HasData`), currently empty.
- Migrations: `DotNetBase.Persistence/Migrations/` (none shipped in the template).

## Conventions

- Table names: plural PascalCase (`Examples`); column names = property names (quoted PascalCase in SQL).
- `Npgsql.EnableLegacyTimestampBehavior = true` → `DateTime` maps to `timestamp without time zone`. Store UTC values only.
- `EnableDetailedErrors` / `EnableSensitiveDataLogging` only in Development.

## Commands

```bash
dotnet ef migrations add <Name> --project DotNetBase.Persistence --startup-project DotNetBase.WebAPI
dotnet ef database update      --project DotNetBase.Persistence --startup-project DotNetBase.WebAPI
dotnet ef migrations remove    --project DotNetBase.Persistence --startup-project DotNetBase.WebAPI
```

In Docker prod, migrations are applied on API startup when `Database:MigrateOnStartup=true` (see [deployment.md](deployment.md)).
