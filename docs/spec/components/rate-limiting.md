# Component: Rate Limiting

Built-in ASP.NET Core rate limiter. Partition key = client IP; sliding window (6 segments), no queue. In-memory, per API instance.

## Files

| Path | Role |
|---|---|
| `DotNetBase.WebAPI/Configurations/RateLimitingConfiguration.cs` | `AddRateLimiting()`, policy names in `RateLimitPolicies`, 429 response |
| `DotNetBase.WebAPI/Configurations/ForwardedHeadersConfiguration.cs` | Optional `X-Forwarded-For` handling for real client IP |
| `DotNetBase.WebAPI/Program.cs` | `UseForwardedHeadersSupport()` first in pipeline, `UseRateLimiter()` after auth |

## Policies

| Policy | Applied to | Default |
|---|---|---|
| `RateLimitPolicies.Login` | `POST api/auth/login` | 10 requests / 60 s per IP |
| `RateLimitPolicies.Register` | `POST api/auth/register` | 5 requests / 300 s per IP |

Every request counts (successful or not). Limits: [../infrastructure/configuration.md](../infrastructure/configuration.md) (`RateLimiting:*`).

## Rejection

429 ProblemDetails `title: "Too many requests. Try again later."` + `Retry-After` header (seconds). Sliding window limiters do not report retry time, so `Retry-After` = one segment of the policy window (window / 6, e.g. 10 s for login): the longest wait until the oldest segment frees permits; the client may still be limited if that segment held few requests.

## Client IP behind a proxy

- `ForwardedHeaders:Enabled=false` (default): IP = TCP peer. Behind a reverse proxy all clients share the proxy's bucket.
- `ForwardedHeaders:Enabled=true`: IP from `X-Forwarded-For` (nearest hop, `ForwardLimit = 1`). MUST be enabled only when the API is reachable exclusively via a proxy that sets the header; otherwise clients can spoof IPs and bypass limits.

## Extending

1. Add a constant to `RateLimitPolicies` and an `AddIpPolicy(...)` call (or a custom partition) in `AddRateLimiting`.
2. Put `[EnableRateLimiting(RateLimitPolicies.X)]` on the action.
3. Add config keys to [../infrastructure/configuration.md](../infrastructure/configuration.md), `.env.example`, `docker-compose.prod.yml`; update the table above.

## Open questions

- In-memory: with N API replicas the effective limit is N×. Use a distributed limiter (e.g. Redis) when scaling out.
- IP-only partitioning does not stop credential stuffing spread across many IPs; consider an additional per-email limit on login.
