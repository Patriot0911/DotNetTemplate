# Rules: Coding Style

- Target: .NET 10, C# latest, `Nullable` and `ImplicitUsings` enabled. Code MUST build without warnings.
- Namespaces: block-scoped (`namespace X { ... }`), matching the folder path.
- Prefer primary constructors for DI (`public class Handler(IRepo repo) : ...`).
- Use `record` for commands, queries and immutable messages; `class` for entities and DTOs.
- Async methods MUST accept and forward `CancellationToken`.
- MUST NOT use `Console.WriteLine`; inject `ILogger<T>`.
- MUST NOT swallow exceptions; let them reach `GlobalExceptionHandler`.
- Use `DateTime.UtcNow`, never `DateTime.Now`.
- Use `nameof(...)` instead of string literals for member/type names.
- One public type per file; file name = type name.

## Naming

| Kind | Pattern | Example |
|---|---|---|
| Command | `<Verb><Entity>Command` | `CreateExampleCommand` |
| Query | `Get<Entity|Entities><By...>Query` | `GetExampleByIdQuery` |
| Handler / Validator | `<Message>Handler` / `<Message>Validator` | `CreateExampleCommandHandler` |
| Request DTO | `<Verb><Entity>Request` | `UpdateExampleRequest` |
| Response DTO | `<Entity>Response` | `ExampleResponse` |
| Repository | `I<Entity>Repository` / `<Entity>Repository` | `IExampleRepository` |
| Controller | `<Entities>Controller` (plural) | `ExamplesController` |
| DB table | plural entity name | `Examples` |
