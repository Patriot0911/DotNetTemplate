# Rules: Realtime (SignalR)

Component spec: [../spec/components/realtime.md](../spec/components/realtime.md).

## Hubs

- Location: `WebAPI/Realtime/Hubs/<Name>Hub.cs`. Strongly typed: `Hub<I<Name>Client>`.
- Route: constant in `HubRoutes`, MUST start with `HubRoutes.Prefix` (`/hubs/...`, kebab-case). Map it in `RealtimeConfiguration.MapRealtimeHubs()` via `MapAppHub<T>` (enforces prefix + common options). MUST NOT call `MapHub` directly.
- Every hub MUST have `[Authorize]`. Roles: `[Authorize(Roles = nameof(AuthRole.Admin))]` on the hub or method. MUST NOT use `[SysAuthorize]` on hubs: its role check is an MVC filter and is ignored there.
- Methods stay thin like controller actions: build message + `sender.Send(message, Context.ConnectionAborted)`. No business logic, no try/catch, no DbContext/repositories.
- Hubs are transient: MUST NOT keep state in fields. Shared state goes into a service (scoped/singleton) or the DB.
- Current user: `ICurrentUserService` in handlers; `Context.UserIdentifier` in the hub. MUST NOT use `IHttpContextAccessor`.
- Method input: primitives or request DTOs from `Domain/Models/<Feature>/`; validated by the Mediator pipeline like HTTP input.

## Client contracts (server → client)

- Interface `I<Name>Client` in `Application/Common/Realtime/`; methods return `Task`, one DTO payload, named `<Verb/Event>` (e.g. `ReceiveNotification`).
- Payloads: DTOs from `Domain/Models/<Feature>/`. MUST NOT reference SignalR types or entities.

## Errors

- Throw the usual app exceptions; `HubExceptionFilter` maps them. New exception type → add it to both `GlobalExceptionHandler` and `HubExceptionFilter`.
- Throw `HubException` directly only for hub-specific errors whose message is safe for clients.
