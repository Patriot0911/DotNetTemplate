# Component: Error Handling

File: `DotNetBase.WebAPI/GlobalExceptionHandler.cs` (`IExceptionHandler`, registered with `AddExceptionHandler` + `UseExceptionHandler`).

Every unhandled exception is logged (`LogError`) and returned as RFC 9110 ProblemDetails.

## Mapping

| Exception | Status | `title` | Extensions |
|---|---|---|---|
| `FluentValidation.ValidationException` | 400 | `Validation failed` | `errors: [{ property, message, severity }]` |
| `NotFoundException` (`Application/Common/Exceptions`) | 404 | exception message | – |
| `ConflictException` (`Application/Common/Exceptions`) | 409 | exception message | – |
| `UnauthorizedAccessException` | 401 | exception message (keep it generic, e.g. `Invalid email or password.`) | – |
| any other | 500 | exception message | – |

401/403 produced by the auth middleware or `[SysAuthorize]` (missing/invalid token, missing role) do not pass through this handler and have an empty body.

Note: requests rejected by ASP.NET model binding (`[ApiController]`, e.g. missing required query param) return the framework's 400 `ValidationProblemDetails` (`errors` is an object keyed by field), not the format above.

SignalR hub methods use the same mapping via `HubExceptionFilter` (message only, no status): [realtime.md](realtime.md).

## Extending

1. Add exception class to `Application/Common/Exceptions/`.
2. Add a case to `MapException` before the default `_` branch (in `GlobalExceptionHandler` and `Realtime/Filters/HubExceptionFilter.cs`).
3. Update the table above.

## Open questions

- 500 responses expose `exception.Message`; consider a generic title outside Development.
