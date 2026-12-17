# Session Working Context (`<###-feature>`)

> **Rules:** Ephemeral (`.work/` is gitignored). Keep **<= 60 lines**. Overwrite in place on each handoff/pause — never append endlessly. Never include secrets, tokens, or real connection strings.

## 1. Active State
- **Feature:** `<###-feature-slug>`
- **Branch:** `<feat/...>`
- **Active Station:** `<step-4-fe | step-5-be | step-6-e2e>`
- **Approved Plan:** `docs/plans/YYYYMMDD-HHMM-<feature>-<fe|be>.md` (`status: approved | completed`)
- **Baseline Commit:** `<git rev-parse HEAD>`
- **Updated:** `YYYY-MM-DD HH:MM`

## 2. Progress & Exact Resume Point
- **Completed Tasks:** `<none | FE-1, FE-2 | BE-1>`
- **Next Immediate Task:** `<FE-1 | BE-2 | Gate 4b verification>`
- **Working Tree / Blockers:** `<clean | list dirty files or active blocker>`

## 3. Codebase Anchors & Reuse Map (Do Not Re-Search)
- `<path/to/anchor-file>` — `<exact symbol/pattern to mirror or reuse>`
- `<path/to/shared-helper>` — `<what it already provides>`
- `<path/to/test-anchor>` — `<test setup / mock / fixture convention>`

## 4. Key Decisions & Rejected Approaches
- **Adopted:** `<concise decision and rationale>`
- **Rejected (Do Not Revisit):** `<approach rejected during planning/review and why>`

## 5. Environment & Template Gotchas
- `<e.g., FE uses React Router v7 ('react-router'), api-client auto-unwraps { code, data }>`
- `<e.g., BE Testing DB uses isolated Local MSSQL (LocalDB / Docker MSSQL), never remote MonsterASP or SQLite; manual DI in Program.cs>`
- `<e.g., Windows Sandbox dotnet build/test may require -m:1 -p:UseSharedCompilation=false>`

## 6. Next Session Bootstrap
- Read this file + approved plan above, verify `git status --short`, and resume immediately from **Next Immediate Task** without re-scanning unrelated directories.
