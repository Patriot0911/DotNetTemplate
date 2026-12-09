# Rules: CQRS (Mediator)

Library: `Mediator` (source-generated, by martinothamar). NOT MediatR: interfaces differ.

## Structure

```
Application/Features/<Feature>/
  Commands/<Name>/  <Name>Command.cs, <Name>CommandValidator.cs, <Name>CommandHandler.cs
  Queries/<Name>/   <Name>Query.cs,   <Name>QueryValidator.cs,   <Name>QueryHandler.cs
```

## Rules

- Query = read only, MUST NOT change state. Command = changes state.
- Messages: `record` implementing `IQuery<TResponse>`, `ICommand<TResponse>` or `ICommand` (no result → `Unit`).
- Handlers: `IQueryHandler<TQuery, TResponse>` / `ICommandHandler<TCommand, TResponse>`; return `ValueTask<T>`.
- Commands carrying a body SHOULD wrap the request DTO: `record CreateXCommand(CreateXRequest Model)`. Route params go as separate fields: `record UpdateXCommand(int Id, UpdateXRequest Model)`.
- Handlers return response DTOs (`<Entity>Response`), never entities.
- Mapping via injected `IMapper`; for lists use `ProjectTo<T>(mapper.ConfigurationProvider)`.
- Not found → `throw new NotFoundException(nameof(Entity), id)`.
- A validator SHOULD exist for every message with input. It runs automatically before the handler (see [../spec/components/validation-pipeline.md](../spec/components/validation-pipeline.md)).
- Validators check shape/format only (required, length, ranges). Checks needing the DB (uniqueness, existence) belong in the handler.
- Handlers MUST NOT call other handlers via `ISender`; extract shared logic into a service.

Reference implementation: [../spec/modules/examples.md](../spec/modules/examples.md).
