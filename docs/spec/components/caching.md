# Component: Caching

Generic two-level cache behind `ICacheService`: in-process L1 + Redis L2 (`HybridCache`), addressed by typed keys grouped into invalidation groups.

## Files

| Path | Role |
|---|---|
| `DotNetBase.Persistence/Interfaces/ICacheService.cs` | Contract used by handlers |
| `DotNetBase.Persistence/Services/CacheService.cs` | Implementation over `HybridCache` (singleton) |
| `DotNetBase.Persistence/Caching/CacheKey.cs` | `CacheKey<T>`: key string + value type + policy + group tag |
| `DotNetBase.Persistence/Caching/CacheGroup.cs` | Key prefix + default policy + invalidation tag; creates keys via `Key<T>(name[, policy])` |
| `DotNetBase.Persistence/Caching/CachePolicy.cs` | `Expiration` (Redis) + `LocalExpiration` (L1) |
| `DotNetBase.Persistence/Caching/CachePolicies.cs` | Presets: `Static`, `Default`, `Short` |
| `DotNetBase.Persistence/DependencyInjection.cs` | `AddCaching()`: Redis L2 (if configured) + `AddHybridCache` |
| `DotNetBase.Application/Common/Caching/CacheKeys*.cs` | Key catalog: `partial class CacheKeys`, one nested class per group, one file per group |

## Contract

| Member | Description |
|---|---|
| `GetOrCreateAsync(key, factory, ct)` | Cached value or factory result. Factory runs once per key per instance on concurrent misses. Factory exceptions propagate and are not cached |
| `SetAsync(key, value, ct)` | Overwrite entry |
| `RemoveAsync(key, ct)` | Remove one entry |
| `RemoveGroupAsync(group, ct)` | Invalidate all keys of a group (tag `group:<name>`) |
| `ClearAsync(ct)` | Invalidate everything (tag `*`) |

Key string: `<Caching:KeyPrefix><group>:<name>`, e.g. `dotnetbase:examples:id:5`.

| Policy | Redis | L1 | Use for |
|---|---|---|---|
| `CachePolicies.Static` | 24 h | 5 min | Static dictionaries / reference data |
| `CachePolicies.Default` | 10 min | 1 min | Entity reads invalidated on write |
| `CachePolicies.Short` | 1 min | 15 s | Volatile data, aggregates |

## Behaviour

- Values are serialized with System.Text.Json; L1 deserializes a fresh copy per call (mutating a result does not affect the cache).
- Group invalidation is logical: HybridCache stores a tag timestamp in Redis (`<prefix>__MSFT_HCT__group:<name>`), and older entries are rejected on read, including by other instances reading from Redis. Data is removed from Redis only on expiry.
- Another instance's L1 copy can stay stale after a remove for up to the policy's `LocalExpiration`.
- Payloads over `Caching:MaximumPayloadBytes` are not cached (logged, factory result still returned).
- Redis unavailable: reads/writes are logged (`HybridCache`, "Cache backend read failure") and the factory result is returned. Each L1 miss waits for the StackExchange.Redis timeout first (5 s by default).
- `ConnectionStrings:Redis` empty → L1 only (per instance), no error.
- Invalidate **after** `SaveChangesAsync`, so a concurrent read cannot re-cache old data after the remove.

## Configuration

| Key | Required | Default |
|---|---|---|
| `ConnectionStrings:Redis` | no (prod: yes) | `localhost:6379,abortConnect=false` |
| `Caching:KeyPrefix` | no | `dotnetbase:` |
| `Caching:MaximumPayloadBytes` | no | `1048576` |

## Extending

1. New group: add `DotNetBase.Application/Common/Caching/CacheKeys.<Group>.cs` with `public static partial class CacheKeys { public static class <Group> { ... } }`.
2. Declare `public static readonly CacheGroup Group = new("<name>", CachePolicies.X);` and keys: fixed `Group.Key<T>("all")`, parameterized `public static CacheKey<T> ById(int id) => Group.Key<T>($"id:{id}");`.
3. Static dictionary example: group `new("dict", CachePolicies.Static)`, one key per dictionary (`Group.Key<CountryResponse[]>("countries")`); invalidate with `RemoveAsync(CacheKeys.Dictionaries.Countries, ct)` when it is edited.
4. Read in query handlers via `GetOrCreateAsync`; invalidate in command handlers after `SaveChangesAsync`. Cache response DTOs, never tracked EF entities.
5. Group names and key parts MUST NOT contain user-supplied free text (use ids).
6. New lifetime: add a preset to `CachePolicies` instead of creating policies inline.

Reference usage: Examples handlers ([../modules/examples.md](../modules/examples.md)).

## Open questions

- No cache metrics / health check for Redis.
- Remove/invalidation is not pushed to other instances' L1 (no Redis pub/sub); bounded by `LocalExpiration`.
- No per-user key helper; build per-user keys from `ICurrentUserService.UserId` in the handler.
