# Component: Generic Repository

Files: `DotNetBase.Persistence/Interfaces/IRepository.cs`, `DotNetBase.Persistence/Repositories/RepositoryBase.cs`.

## Contract

| Method | Tracking | Notes |
|---|---|---|
| `GetAll()` | no | `IQueryable<T>`; compose LINQ, then materialise async |
| `GetAsync(predicate)` | no | First match or null; read-only |
| `GetFirst(predicate)` | **yes** | First match or null; use before modify/delete |
| `GetById(int/long/decimal/string)` | yes | `DbSet.FindAsync` |
| `AddAsync` / `AddRange` | – | Not persisted until `SaveChangesAsync` |
| `Attach` / `AttachRange` | – | Start tracking a detached entity |
| `Delete(entity)` / `Delete(predicate)` / `DeleteRange` / `RemoveRange<TEntity>` | – | Marks for deletion |
| `SaveChangesAsync()` | – | Saves the whole `DbContext` (shared by all repositories in the scope) |
| `BeginTransactionAsync(ct)` | – | Explicit transaction across repositories |

## Notes

- All repositories in one request share the same scoped `ApplicationDbContext`; one `SaveChangesAsync` commits changes from all of them.
- Modifying an entity from `GetAll`/`GetAsync` has no effect unless it is `Attach`ed first.
- `SaveChangesAsync` and `AddAsync` do not take `CancellationToken` yet.
