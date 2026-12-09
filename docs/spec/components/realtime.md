# Component: Realtime (SignalR)

ASP.NET Core SignalR hubs for server ↔ client messaging over WebSockets (fallback: SSE, long polling). Authenticated with the same JWT access token as the HTTP API. Rules for writing hubs: [../../rules/realtime.md](../../rules/realtime.md).

## Files

| Path | Role |
|---|---|
| `DotNetBase.WebAPI/Configurations/RealtimeConfiguration.cs` | `AddRealtime()` (SignalR options, filters, JSON protocol), `MapRealtimeHubs()` (maps every hub with common options) |
| `DotNetBase.WebAPI/Realtime/HubRoutes.cs` | Route constants; every hub lives under `HubRoutes.Prefix` (`/hubs`) |
| `DotNetBase.WebAPI/Realtime/SubClaimUserIdProvider.cs` | `IUserIdProvider`: `Context.UserIdentifier` / `Clients.User(id)` = `sub` claim (user id) |
| `DotNetBase.WebAPI/Realtime/Filters/HubUserContextFilter.cs` | Sets the connection's user into `ICurrentPrincipalAccessor` for every hub call / connect / disconnect |
| `DotNetBase.WebAPI/Realtime/Filters/HubExceptionFilter.cs` | App exceptions → `HubException` (hub counterpart of `GlobalExceptionHandler`) |
| `DotNetBase.WebAPI/Realtime/Hubs/AppHub.cs` | Default hub `/hubs/app`, `Hub<IAppClient>`; `GetCurrentUser()` (smoke test) |
| `DotNetBase.Application/Common/Realtime/IAppClient.cs` | Server → client event contract of `AppHub` (no SignalR types) |
| `DotNetBase.Persistence/Services/CurrentPrincipalAccessor.cs` | Scoped principal source behind `ICurrentUserService` (explicit principal, else `HttpContext.User`) |

## Hubs

| Hub | Route | Auth | Client → server | Server → client |
|---|---|---|---|---|
| `AppHub` | `/hubs/app` | authenticated | `GetCurrentUser(): UserResponse` | – (`IAppClient` is empty) |

## Behaviour

- **Authentication**: access token via `Authorization: Bearer` (negotiate, non-browser clients) or `?access_token=` query. The query token is accepted only for paths under `/hubs` (`AuthConfiguration.OnMessageReceived`); elsewhere it is ignored.
- **Session check**: with `JWT:ValidateSession=true` the session is checked once, when the connection is established. Logout does not close open connections.
- **Token expiry**: `CloseOnAuthenticationExpiration = true` on every hub. The server closes the connection when the access token expires (no error on the client). Clients MUST handle `onclose`: refresh the token, then `start()` again. Automatic reconnect does NOT cover a server-initiated close.
- **Current user in handlers**: `ICurrentUserService` works in Mediator handlers called from hubs (via `HubUserContextFilter`). `IHttpContextAccessor` MUST NOT be used in hub code paths.
- **User addressing**: `Clients.User(userId.ToString())` reaches all connections (tabs/devices) of that user.
- **Errors**: `ValidationException` → `Validation failed: <Property>: <message>; ...`; `NotFoundException`, `ConflictException`, `UnauthorizedAccessException` → their message. Client sees `An unexpected error occurred invoking '<Method>' on the server. HubException: <message>`. Other exceptions → generic message (details only in Development). SignalR logs every failed invocation (`DefaultHubDispatcher`, Error).
- **Serialization**: JSON protocol, camelCase, enums as strings (same as HTTP API).
- **Limits**: max incoming message size and parallel invocations per connection (see Configuration). Hub instances are transient: no state in hub fields.
- **Scale**: in-memory, single instance. Groups and `Clients.User` only reach connections on the same instance.

## Configuration

| Key | Required | Default |
|---|---|---|
| `Realtime:KeepAliveIntervalSeconds` | no | `15` |
| `Realtime:ClientTimeoutIntervalSeconds` | no | `30` (MUST be ≥ 2 × keep-alive, checked on startup) |
| `Realtime:MaximumReceiveMessageSizeBytes` | no | `32768` |
| `Realtime:MaximumParallelInvocationsPerClient` | no | `1` |

`EnableDetailedErrors` = Development only (not configurable).

## Extending

See [../../rules/realtime.md](../../rules/realtime.md). Update the Hubs table above when adding hubs or methods.

## Open questions

- Logout / logout-all do not close live connections (only token expiry does).
- No CORS policy: browser clients on another origin cannot call `/negotiate`.
- No rate limiting on negotiate or hub invocations.
- Scale-out (Redis backplane + sticky sessions) not configured.
- `HubException` carries only a string; validation errors are not structured like ProblemDetails.
