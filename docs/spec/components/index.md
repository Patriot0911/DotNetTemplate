# Components Index

Cross-cutting code used by many modules. New file: [../../templates/component.md](../../templates/component.md).

| Component | File | Read when |
|---|---|---|
| Auth | [auth.md](auth.md) | Access/refresh token mechanics, rotation, revocation, roles, `SysAuthorize`, current user |
| Error handling | [error-handling.md](error-handling.md) | Exception → HTTP status mapping, ProblemDetails format |
| Validation pipeline | [validation-pipeline.md](validation-pipeline.md) | Mediator setup, FluentValidation pre-processor, new pipeline steps |
| Rate limiting | [rate-limiting.md](rate-limiting.md) | Per-IP limits on login/register, 429 format, forwarded headers, adding policies |
| Realtime | [realtime.md](realtime.md) | SignalR hubs, hub auth (query token, expiry), hub filters, `IUserIdProvider`, `Realtime:*` options |
| Caching | [caching.md](caching.md) | `ICacheService` (HybridCache: memory L1 + Redis L2), typed keys, groups, policies, invalidation |
| Repository | [repository.md](repository.md) | `IRepository<T>` / `RepositoryBase<T>` contract, tracking behaviour |
