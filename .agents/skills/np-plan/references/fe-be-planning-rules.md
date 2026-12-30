# Frontend & Backend Planning Rules (`np-plan`)

Apply ONLY the section matching the active `task_type` (`frontend` or `backend`). Never combine both into a single plan.

## A. Frontend Planning Rules (`task_type: frontend`, `sop_step: step-4`)

1. **Authoritative Inputs:**
   - Read `apps/web/AGENTS.md`, `docs/specs/<###-feature>/spec.md`, `contracts/openapi.yaml`, `docs/specs/_shared/DESIGN.md` (or `docs/specs/_shared/design-tokens.md` fallback), and invoke Stitch MCP (`get_screen` + `download_file`) for every `stitch_screen_id` declared in `spec.md`.
   - Confirm generated TypeScript types and mock fixtures from Step 3 exist and are current.
   - **Spec-vs-Stitch Reconciliation:** Compare `spec.md` controls against the downloaded Stitch screens (stripping `data:image/...` base64 before reading HTML); escalate any mismatch or unlocked technical choice via `ask_question` before writing the plan.
2. **Architecture & Boundary Compliance:**
   - Enforce unidirectional flow (`shared -> features -> app`); zero cross-feature imports and zero barrel `index.ts` files inside feature folders.
   - If creating a new feature folder under `apps/web/src/features/<feature-name>/`, include an explicit task to register its `import/no-restricted-paths` zone in `apps/web/.eslintrc.cjs`.
   - Isolate browser/hardware APIs (Web Speech API, MediaRecorder, AudioContext, storage) inside `apps/web/src/lib/` or `apps/web/src/hooks/`, never inside feature `api/` modules.
3. **Contract-First & Visual Fidelity:**
   - Plan direct imports from the generated OpenAPI types module; forbid hand-written duplicate API DTO interfaces.
   - Plan idiomatic production components translating the Stitch MCP layout using `docs/specs/_shared/DESIGN.md` (or `docs/specs/_shared/design-tokens.md` fallback), repository design tokens, and shared UI primitives (forbid raw Stitch HTML or inline style copy-paste), and record a concrete **Stitch Layout Anatomy** summary (grid columns, section order, card/badge/icon layout) in the plan.
   - Plan all 5 required UI states (Populated Data, Empty, Loading skeletons, Error with retry mapped to contract error envelope, Validation/Modals/Forms) plus MSW mock handlers and component tests covering every state.
   - **Lock Cache, Client State & Dual-Mode Matrix Upfront:** Explicitly specify TanStack Query scopes (`publicScope`/`learnerScope`), `staleTime`/`keepPreviousData`/prefetching, `URL` vs. `localStorage` state ownership, logout/`401` cache reset, and every Guest vs. Authenticated UI region in the first FE plan.
4. **Verification Commands:**
   - Resolve exact typecheck, lint, test, and build commands from `apps/web/AGENTS.md` (plus `harness/checks/run-all.mjs`).

## B. Backend & Database Planning Rules (`task_type: backend`, `sop_step: step-5`)

1. **Authoritative Inputs:**
   - Read `services/api/AGENTS.md`, `docs/architecture.md`, `docs/decisions/INDEX.md`, `contracts/openapi.yaml`, and `.work/<###-feature>/db-design.md`.
   - If `.work/<###-feature>/db-design.md` is missing, **HALT** and ask the Human to confirm or reconstruct the approved DB design before planning migrations.
2. **Persist Ephemeral DB Design Summary:**
   - Copy a concise, permanent summary of `.work/<###-feature>/db-design.md` (tables, columns, types/lengths, indexes, constraints, backfill defaults, Two-Step Migration wave status) directly into the plan file so schema intent survives `.work/` cleanup in Step 6.
3. **Clean Architecture & Contract Decoupling:**
   - Enforce 6-layer dependency direction verified by `arch-boundaries` (`Shared -> Domain -> Application -> Infra / PersistenceFactory -> Api`).
   - Keep internal Domain Entities and Application Models decoupled from generated/wire API DTOs, with explicit mapping in `DailySpeak.Infra/Mapping/EntityMappingProfile.cs` and manual DI registration (`AddScoped<...>`) in `DailySpeak.Api/Program.cs` for every new repository, domain service, and facade.
   - Keep code-first Swagger/OpenAPI strictly read-only (never overwrite `contracts/openapi.yaml`).
   - Respect pinned free library versions (`MediatR 12.5.0`, `AutoMapper 14.0.0`).
4. **Database Safety, Security & Runtime Serialization:**
   - Plan migrations in `DailySpeak.Infra/Data/Migrations/` applied via `MigrateAsync()` and tested exclusively on an **isolated local MSSQL `Testing` DB** (`ASPNETCORE_ENVIRONMENT=Testing`, `Database__Provider=MSSQL` using Windows LocalDB `(localdb)\mssqllocaldb`, a dedicated local SQL Server test DB, or Docker MSSQL `services/api/docker-compose.mssql.yml`). Never plan `EnsureCreated()`, SQLite execution of SQL Server migrations, or remote MonsterASP/dev/prod updates.
   - For destructive removals, plan **Two-Step Migration** (`Wave 1`: nullable + remove validation; `Wave 2`: separate post-soak drop PR).
   - Plan explicit AuthN/AuthZ attributes, server-side ownership checks (anti-IDOR), FluentValidation boundary rules, structured logging (zero secrets/PII), and **Runtime Contract Serialization Tests** asserting serialized HTTP JSON responses match `contracts/openapi.yaml` 100%.
5. **Verification Commands:**
   - Resolve exact build, test, and migration commands from `services/api/AGENTS.md` (plus `harness/checks/run-all.mjs`).
