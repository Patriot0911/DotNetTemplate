# Component: Error Handling

File: `DotNetBase.WebAPI/GlobalExceptionHandler.cs` (`IExceptionHandler`, registered with `AddExceptionHandler` + `UseExceptionHandler`).

Every unhandled exception is logged (`LogError`) and returned as RFC 9110 ProblemDetails.

## Mapping

| Exception | Status | `title` | Extensions |
|---|---|---|---|
| `FluentValidation.ValidationException` | 400 | `Validation failed` | `errors: [{ property, message, severity }]` |
| `NotFoundException` (`Application/Common/Exceptions`) | 404 | exception message | – |
| `UnauthorizedAccessException` | 401 | `Unauthorized` | – |
| any other | 500 | exception message | – |

Note: requests rejected by ASP.NET model binding (`[ApiController]`, e.g. missing required query param) return the framework's 400 `ValidationProblemDetails` (`errors` is an object keyed by field), not the format above.

## Extending

1. Add exception class to `Application/Common/Exceptions/`.
2. Add a case to `MapException` before the default `_` branch.
3. Update the table above.

## Open questions

- 500 responses expose `exception.Message`; consider a generic title outside Development.
