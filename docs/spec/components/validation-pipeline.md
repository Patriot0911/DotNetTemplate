# Component: Mediator & Validation Pipeline

## Files

| Path | Role |
|---|---|
| `DotNetBase.Application/DependencyInjection.cs` | `AddApplication()` |
| `DotNetBase.Application/Common/Processors/ValidationPreProcessor.cs` | Runs the validator before each handler |

## Behaviour

- `AddMediator` with `ServiceLifetime.Scoped`; handlers discovered by the Mediator source generator (only in the Application project; do not add the generator to other projects).
- Validators: `AddValidatorsFromAssembly(Application, includeInternalTypes: true)`.
- `ValidationPreProcessor<TRequest, TResponse>` is registered as `IPipelineBehavior<,>`. If an `IValidator<TRequest>` exists, it calls `ValidateAndThrowAsync`; the resulting `ValidationException` becomes 400 (see [error-handling.md](error-handling.md)).
- Messages without a validator pass through unchanged.
- Validation messages are localised by FluentValidation according to the current culture.

## Extending

New pipeline step (logging, transactions, caching): implement `MessagePreProcessor<,>` / `IPipelineBehavior<,>` in `Application/Common/`, register in `AddApplication()`, document here.
