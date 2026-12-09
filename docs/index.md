# Project Docs Index

Entry point for project rules and specifications. Read this file first, then open **only** the files relevant to the task (see Reference Map).

Keywords: **MUST** = mandatory, **SHOULD** = default unless there is a stated reason, **MAY** = optional.

## Core Rules (always apply)

1. Layering: `WebAPI → Application → Persistence → Domain`. Never reference upward. → [rules/architecture.md](rules/architecture.md)
2. Business logic lives in Application handlers only. Controllers MUST stay thin (`sender.Send(...)`).
3. One use case = one folder with Command/Query + Validator + Handler. → [rules/cqrs.md](rules/cqrs.md)
4. Signal failures with exceptions; never return error objects from handlers. → [spec/components/error-handling.md](spec/components/error-handling.md)
5. Secrets MUST NOT be committed. Use user-secrets / env vars. → [rules/security.md](rules/security.md)
6. Every schema change MUST come with an EF Core migration. → [rules/persistence.md](rules/persistence.md)
7. Code, identifiers, comments and docs MUST be in English.
8. When code changes behaviour described in a spec, update that spec in the same change. → [rules/docs.md](rules/docs.md)

## Reference Map

### Rules (how to write code)

| File | Read when |
|---|---|
| [rules/architecture.md](rules/architecture.md) | Adding projects, references, DI registrations, deciding where code goes |
| [rules/coding-style.md](rules/coding-style.md) | Writing any C# code |
| [rules/cqrs.md](rules/cqrs.md) | Adding/changing commands, queries, validators, handlers |
| [rules/persistence.md](rules/persistence.md) | Entities, EF configurations, repositories, migrations |
| [rules/api.md](rules/api.md) | Controllers, routes, HTTP status codes, DTOs |
| [rules/security.md](rules/security.md) | Auth, roles, secrets, config values |
| [rules/realtime.md](rules/realtime.md) | SignalR hubs, hub methods, server → client events |
| [rules/docs.md](rules/docs.md) | Creating or updating files in `docs/` |

### Specifications (what exists)

Open [spec/index.md](spec/index.md) only when the task needs knowledge of existing modules, components or infrastructure.

### Templates

Open [templates/index.md](templates/index.md) only when creating a new spec file.
