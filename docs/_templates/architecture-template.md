---
system: "<system-slug>"
version: "1.0"
last_updated: "YYYY-MM-DD"
status: active
---

<!-- AGENT GENERATION PROTOCOL:
1. Before authoring or updating docs/architecture.md, inspect the ACTUAL codebase:
   - Frontend: apps/<web-app>/src/, package.json, .eslintrc.* / eslint.config.*
   - Backend: *.sln, all *.csproj (<ProjectReference>), Program.cs, Controllers, Middlewares, DbContext
   - Tests & Contracts: tests/, contracts/openapi.yaml, harness/, .agents/
2. Replace every <placeholder> with verified paths, commands, and statuses (never guess).
3. Strip ALL HTML comments (including this protocol and every AGENT: comment) from the generated docs/architecture.md.
4. Keep the output concise (typically 120–300 lines): no raw SQL DDL, no OpenAPI payload dumps, and no duplication of root AGENTS.md invariants.
-->

# <System Name> — System Architecture

## 1. Monorepo Topology & Module Ownership

<!-- AGENT: Inspect root directories, FE src/*, BE *.sln + *.csproj + tests/, contracts/, harness/, .agents/, and docs/.
RULES:
- FORBID collapsing apps/<web-app>/, apps/<web-app>/src/*, or services/<api-app>/ into a single horizontal comment line.
- MUST expand down to architectural boundaries: every subfolder of FE src/ as a tree branch with its role, key FE root dirs (public/, generators/, e2e/, linter config), all BE src/ + tests/ projects, contracts/, harness/, .agents/, docs/.
- EXCLUDE build/cache folders (node_modules, bin, obj, dist, .logs).
- Ownership table MUST include a "Local Guide" column linking to nested AGENTS.md files. -->

```text
<repo-root>/
├── apps/<web-app>/
│   ├── <linter-config>              # Boundary & naming lint rules (e.g., .eslintrc.cjs)
│   ├── src/                         # Expand EVERY subfolder (app/, features/, components/, lib/, hooks/, config/, types/, utils/, testing/, assets/) as individual branches with roles
│   │   ├── <app/>                   # <role>
│   │   └── <...>                    # <role>
│   ├── <public/>                    # <static assets / mock service worker>
│   ├── <generators/>                # <code generators if present>
│   └── e2e/                         # End-to-end browser tests
├── services/<api-app>/
│   ├── <Solution>.sln
│   ├── src/                         # List every <Project> explicitly (Shared, Domain, Application, Infra, Persistence, Api...)
│   └── tests/                       # List every <TestProject> explicitly
├── contracts/
│   └── openapi.yaml                 # Single Canonical API Contract (Living Truth)
├── harness/                         # checks/, fixtures/, hooks/, scripts/, checks.tsv, policy.yaml
├── .agents/                         # skills/, agents/, rules/, workflows/
└── docs/                            # PRD.md, architecture.md, sop.md, _templates/, decisions/, specs/, plans/, log/
```

| Area | Owner / Purpose | Boundary Rule | Local Guide |
| :--- | :--- | :--- | :--- |
| `apps/<web-app>/` | Consumer UI, client state, contract-typed mocks | Imports generated types; zero hand-written API DTOs | `<../apps/web/AGENTS.md>` |
| `services/<api-app>/` | Domain logic, persistence, HTTP API | Internal Domain/Application decoupled from API schema | `<../services/api/AGENTS.md>` |
| `contracts/` | Authoritative API contract (`openapi.yaml`) | Frozen in Step 3 before FE/BE coding | `<../AGENTS.md>` |
| `harness/` | Deterministic 0-token checks & Layer 2 hooks | Immutable protected path for agents | `<../AGENTS.md>` |
| `.agents/` | Canonical Agent Skills & adapters | Synced via harness adapter script | `<../AGENTS.md>` |
| `docs/` | Living truth (`specs/`, `decisions/`) & history (`plans/`, `log/`) | Root `/docs/` overrides stack sub-docs | `<../AGENTS.md>` |

## 2. System Data Flow & Contract/Codegen Boundary

<!-- AGENT: Inspect package.json (contract:lint, contract:gen), FE api-client, BE Program.cs/Middlewares, and tests/ to verify actual commands, paths, and test status.
RULES:
- MUST state exact generated file path and CLI commands.
- MUST state actual status of Runtime Serialization Verification (Implemented vs. Planned — never claim unbuilt tests exist).
- MUST enforce the rule that runtime Swagger/OpenAPI is read-only and NEVER overwrites contracts/openapi.yaml. -->

```text
[Frontend SPA] ──HTTP/JSON (<generated-types>)──▶ [API Boundary / Middlewares] ──▶ [Application] ──▶ [Infra / DB]
```

- **Contract-First Pipeline:** `<contracts/openapi.yaml>` -> schema lint (`<lint-cmd>`) -> typegen (`<gen-cmd>` -> `<generated-types-path>`) -> Step 4 mock fixtures (`<mock-path>`) -> Step 5 BE API boundary mapping (`Controllers` + `Application/DTOs`).
- **Runtime Serialization Verification:** `<Implemented in <TestProject> | Planned (Step 5 — not yet created; currently only <ExistingTestProject> exists)>`.
- **No Reverse Overwrite:** Code-first Swagger/OpenAPI (`<AddOpenApi / Swashbuckle>`) is strictly read-only runtime docs and MUST NEVER overwrite `<contracts/openapi.yaml>`.

## 3. Frontend Architecture & Boundaries (`apps/<web-app>/`)

<!-- AGENT: Inspect apps/<web-app>/src/ and .eslintrc.* / eslint.config.*.
RULES:
- Do NOT repeat the src/ folder list already expanded in Section 1.
- MUST include a "Frontend Golden Reference" naming 1 real feature folder and its actual subfolder tree.
- MUST document styling/testing baseline and concrete boundary bans. -->

- **Golden Reference (`<apps/web/src/features/<feature>/>`):**
  ```text
  <apps/web/src/features/<feature>/>
  └── <actual subfolders & representative files>
  ```
- **State, API Client & Error Handling:** Specify server-state library, UI store, form/schema validation, and shared HTTP client (auth header, envelope unwrap, global error & `401` handling).
- **Styling & Testing Baseline:** Specify CSS framework + shared design system doc (`<docs/specs/_shared/DESIGN.md>`) and test runners (unit/component/E2E).
- **Boundary Rules:**
  - Unidirectional flow: `shared -> features -> app`.
  - No cross-feature imports (enforced by `<eslint rule>`); no barrel `index.ts` in `features/*`.
  - Keep browser/hardware API wrappers in `src/lib/` or `src/hooks/`, outside `features/<name>/api/`.
  - Never hand-write duplicate API DTOs; import generated contract types directly.

## 4. Backend Architecture & Layer Dependency Rules (`services/<api-app>/`)

<!-- AGENT: Read EVERY *.csproj (<ProjectReference>) and trace 1 complete vertical slice from Controller to Repository/Test.
RULES:
- MUST populate the Layer Dependency Matrix from actual *.csproj files (do not assume references).
- MUST include a "Backend Golden Reference" naming 1 real vertical slice (Controller -> Command/Query -> Validator -> Handler -> Domain Service -> Repository -> Test).
- FORBID listing timestamped migration filenames or SQL column DDL. -->

| Layer | Responsibility | Actual / Allowed Dependencies | Forbidden |
| :--- | :--- | :--- | :--- |
| `<Shared>` | Cross-layer constants & primitives | None | Framework, DB, Web packages |
| `<Domain>` | Entities, aggregates, domain exceptions, interfaces | None (or `<Shared>`) | EF Core, AspNetCore, `Infra`, `Application` |
| `<Application>` | CQRS commands/queries/handlers, validators, DTOs | `<Domain>`, `<Shared>` | `<Infra>`, `<Persistence>`, `<Api>`, MVC |
| `<Infra>` | `DbContext`, `Migrations/`, repositories, external adapters | `<Domain>`, `<Shared>` *(verify exact `.csproj`)* | `<Api>` |
| `<Persistence>` | Provider factory (`MSSQL`/`PostgreSQL`/`SQLite`), health | `<Infra>`, `<Shared>` | `<Api>` |
| `<Api>` | `Program.cs`, controllers, middlewares, DI composition | `<Application>`, `<Infra>`, `<Domain>`, `<Shared>`, `<Persistence>` | Direct `DbContext` queries in controllers |
| `<Tests>` | Unit / Integration / Serialization tests | `<Api>`, `<Application>`, `<Domain>`, `<Infra>` | Production secrets or remote DBs |

- **Domain Modules / Bounded Contexts:** List conceptual contexts (e.g., `Identity & Auth`, `<Core Domain>`) and point to `<DbContext-path>` and `<Migrations-dir>` (never list individual migration filenames or SQL DDL).
- **Golden Reference (`<Slice Name — e.g. POST /api/Auth/register>`):**
  - `<Controller>` -> `<Command/Query>` -> `<Validator>` -> `<Handler>` -> `<Domain Service / Entity>` -> `<Repository / DbContext>` -> `<Unit Test>`

## 5. Cross-Cutting Concerns & External Integrations

<!-- AGENT: Inspect Program.cs, Middlewares/, Behaviors/, Auth/, Logging/, and Infra/ adapters.
RULES:
- MUST include External Integrations Boundary defining where third-party interfaces vs. adapters live. -->

- **AuthN / AuthZ:** Token/session mechanism, default `[Authorize]` posture, and mandatory resource-ownership checks (anti-IDOR) on every endpoint.
- **Error Handling & Envelope:** Request-metadata middleware, global exception mapping, validation pipeline, and canonical response envelope.
- **Observability & Security:** Structured logging (never log PII/secrets), rate limiting, and `/health` endpoint.
- **Database Migration Policy:** Startup runs `MigrateAsync()` (never `EnsureCreated()`); destructive changes use Two-Step Migration; AI runs migrations only against isolated local `Testing` DBs.
- **External Integrations Boundary:** All third-party services (AI/LLM, TTS/STT, Email, Storage, Payments) MUST define their ports/interfaces in `<Domain>` or `<Application>` and place concrete HTTP/SDK adapters in `<Infra>`.

## 6. Runtime Environments & ADR Pointers

<!-- AGENT: Inspect appsettings*.json, .env.test / .env.example, and docs/decisions/INDEX.md. -->

| Environment | DB Provider | Config Source | Safety Notes |
| :--- | :--- | :--- | :--- |
| `Local Dev` | `<Primary DB>` | `<user-secrets / local env>` | Never commit real keys or connection strings |
| `Isolated Testing (Step 5/6)` | `<SQLite / Docker DB>` | `<.env.test>` | Disposable local data; zero real secrets |
| `Production` | `<Managed DB>` | `<Host env / secret store>` | Human-only migrations and deployments |

- **ADR Index:** See `<docs/decisions/INDEX.md>` (`status: accepted` ADRs are immutable).
- **Operational Invariants & Commands:** Governed by root `<AGENTS.md>` and stack-local `<AGENTS.md>` guides.
