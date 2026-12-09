# Rules: Maintaining docs/

Purpose: give humans and AI agents precise context while reading as few tokens as possible.

## Structure

- `index.md`: core rules + rules table + links to `spec/index.md` and `templates/index.md`. Read on every task; keep it short and MUST NOT list individual specs or templates.
- `rules/`: how to write code (prescriptive, MUST/SHOULD). Listed directly in `index.md`.
- `spec/`: what exists (descriptive). Entry: `spec/index.md` → section indexes.
  - `modules/`: business features, one file per feature. Index: `modules/index.md`.
  - `components/`: cross-cutting code (auth, errors, pipelines, base classes). Index: `components/index.md`.
  - `infrastructure/`: config, database, deployment, external systems. Index: `infrastructure/index.md`.
- `templates/`: skeletons for new spec files. Index: `templates/index.md`.

Navigation is hierarchical: `index.md` → section `index.md` → file. Every folder MUST have an `index.md` listing its files with a one-line "read when"/summary column.

## Writing rules

- English only. Terse: bullets and tables, no prose intros, no filler.
- One topic per file. If a file grows past ~150 lines, split it and link the parts.
- Reference code by repo path (`DotNetBase.Persistence/Repositories/RepositoryBase.cs`), not by pasting code. Short snippets only when a signature is the point.
- Link related files with relative links instead of repeating content.
- Spec files describe current state, not plans. Plans/ideas go in a `## Open questions` section.

## Update rules

- New module/component/service → create file from `templates/`, add a row to the index of its folder (not to the root `index.md`).
- New spec section (folder) → create its `index.md`, add a row to `spec/index.md`.
- Behaviour change → update the matching spec in the same change; update the index row if the summary changed.
- Removed code → delete its spec file and its row in the folder index.
- New convention → add it to the matching `rules/` file; add to Core Rules in `index.md` only if it applies to almost every task.
