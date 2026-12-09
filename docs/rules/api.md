# Rules: HTTP API

## Controllers

- Inherit `ControllerBase`, mark `[ApiController]`, inject `ISender` only.
- Route: `[Route("api/<kebab-case-plural>")]`, e.g. `api/examples`, `api/order-items`.
- Action body = build message + `sender.Send(message, cancellationToken)`. No logic, no try/catch.
- Route constraints for ids: `{id:int}`.
- Body via `[FromBody]`, filters/paging via `[FromQuery]`.

## Status codes

| Operation | Success |
|---|---|
| GET | 200 + body |
| POST (create) | 201 + body + `Location` via `CreatedAtAction` |
| PUT (update) | 200 + updated body |
| DELETE | 204, no body |
| POST (action, not a resource create, e.g. `login`, `refresh`) | 200 + body, or 204 if no body |

Errors are produced by `GlobalExceptionHandler` as ProblemDetails (400/401/404/409/500). Missing role → 403 from `[SysAuthorize]`. See [../spec/components/error-handling.md](../spec/components/error-handling.md).

## Contracts

- Request/response DTOs live in `Domain/Models/<Feature>/`. MUST NOT expose entities directly.
- JSON: camelCase properties, enums as strings (`JsonStringEnumConverter`).
- Dates: UTC.
- Protected endpoints use `[SysAuthorize]` / `[SysAuthorize(AuthRole.X)]`. See [../spec/components/auth.md](../spec/components/auth.md).
- Add sample requests for new endpoints to `DotNetBase.WebAPI/DotNetBase.WebAPI.http`.
