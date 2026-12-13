---
system: speaking-matrix
version: "1.0"
last_updated: "2026-12-10"
status: active
---

# Speaking Matrix — System Architecture

## 1. Monorepo Topology & Module Ownership

```text
speaking-matrix/
├── apps/web/                        # React 18 + Vite 5 + TypeScript SPA (Bulletproof React)
│   ├── .eslintrc.cjs                # Enforces import/no-restricted-paths & kebab-case naming
│   ├── src/
│   │   ├── app/                     # App shell (index.tsx, provider.tsx, router.tsx) & routes/ (app/, auth/, landing, not-found)
│   │   ├── features/                # Vertical feature modules (auth/ active; new features added per spec)
│   │   ├── components/              # Shared UI primitives (ui/), page shells (layouts/), errors/, seo/
│   │   ├── lib/                     # Client infra (api-client.ts, auth.tsx, authorization.tsx, react-query.ts)
│   │   ├── hooks/                   # Shared reusable hooks (e.g., use-disclosure.ts) & browser/hardware wrappers
│   │   ├── config/                  # Runtime env & route path constants (env.ts, paths.ts)
│   │   ├── types/                   # openapi.generated.ts (codegen output) & shared api.ts types
│   │   ├── utils/                   # Pure helpers (cn.ts, format.ts)
│   │   ├── testing/                 # MSW v2 mocks (mocks/), data-generators.ts, test-utils.tsx, setup-tests.ts
│   │   └── assets/                  # Static assets (logo.svg)
│   ├── public/                      # Static public assets & MSW service worker
│   ├── generators/                  # Plop code generators (`yarn generate`)
│   ├── e2e/                         # Playwright end-to-end tests
│   └── docs/                        # Read-only template reference (root /docs/ always wins)
├── services/api/SpeakingMatrix/     # .NET 10 Clean Architecture + MediatR Web API
│   ├── SpeakingMatrix.sln
│   ├── src/
│   │   ├── SpeakingMatrix.Shared/             # Cross-layer constants (UtilConstant)
│   │   ├── SpeakingMatrix.Domain/             # Entities, AggregateRoot, Exceptions, Interfaces, Services, Facades
│   │   ├── SpeakingMatrix.Application/        # CQRS Commands/Queries, Handlers, Validators, Behaviors, DTOs
│   │   ├── SpeakingMatrix.Infra/              # ApplicationDbContext, Migrations, *Entity, AutoMapper, Repositories, Auth, Serilog
│   │   ├── SpeakingMatrix.PersistenceFactory/ # DatabaseFactory (MSSQL / PostgreSQL / SQLite) + EF HealthChecks
│   │   └── SpeakingMatrix.Api/                # Program.cs, Controllers, Middlewares, Swagger, RateLimiter
│   └── tests/
│       └── SpeakingMatrix.Application.Tests/  # xUnit + Moq handler unit tests
├── contracts/
│   └── openapi.yaml                 # Single Canonical API Contract (Living Truth)
├── harness/                         # checks/, fixtures/, hooks/, scripts/, checks.tsv, policy.yaml
├── .agents/
│   └── skills/                      # Canonical Agent Skills (mirrored to .claude/skills/)
└── docs/                            # PRD.md, architecture.md, sop.md, _templates/, decisions/, specs/, plans/, log/
```

| Area | Owner / Purpose | Boundary Rule | Local Guide |
| :--- | :--- | :--- | :--- |
| `apps/web/` | Consumer UI, client state, MSW contract mocks | Imports generated OpenAPI types; no hand-written API DTOs | [apps/web/AGENTS.md](../apps/web/AGENTS.md) |
| `services/api/SpeakingMatrix/` | Domain logic, EF Core persistence, HTTP API | Internal Domain/Application decoupled from API schema | [services/api/AGENTS.md](../services/api/AGENTS.md) |
| `contracts/` | Authoritative REST contract ([openapi.yaml](../contracts/openapi.yaml)) | Frozen in Step 3 before FE/BE coding | [AGENTS.md](../AGENTS.md) |
| `harness/` | Deterministic 0-token checks & Layer 2 hooks | Immutable protected path for agents | [AGENTS.md](../AGENTS.md) |
| `.agents/skills/` | Canonical `np-*` & workflow skills | Synced via `harness/scripts/sync-adapters.mjs` | [AGENTS.md](../AGENTS.md) |
| `docs/` | Living truth (`specs/`, `decisions/`) & audit (`plans/`, `log/`) | Root `/docs/` overrides stack sub-`docs/` | [AGENTS.md](../AGENTS.md) |

## 2. System Data Flow & Contract/Codegen Boundary

```text
[React 18 SPA (apps/web)]
   │  HTTP/JSON (Axios + openapi.generated.ts)
   ▼
[SpeakingMatrix.Api]  (MetaFilling -> ExceptionHandling -> JwtBearer + RateLimiter -> Controller)
   │  IMediator.Send(Command/Query)
   ▼
[SpeakingMatrix.Application]  (ValidationBehavior -> Handler -> Domain Services/Interfaces)
   │  Repository Interfaces
   ▼
[SpeakingMatrix.Infra + PersistenceFactory]  (AutoMapper EntityMappingProfile -> ApplicationDbContext -> DB)
```

- **Contract-First Pipeline:** [contracts/openapi.yaml](../contracts/openapi.yaml) -> offline lint (`yarn contract:lint` via `@redocly/cli`) -> typegen (`yarn contract:gen` via `openapi-typescript` -> `apps/web/src/types/openapi.generated.ts`) -> Step 4 MSW v2 mocks (`apps/web/src/testing/mocks/`) -> Step 5 BE API boundary mapping (`Controllers` + `Application/DTOs`).
- **Runtime Serialization Verification:** **Planned (Step 5)** — no Integration or Runtime Contract Serialization test project exists yet (`services/api/SpeakingMatrix/tests/` currently contains only `SpeakingMatrix.Application.Tests` unit tests).
- **No Reverse Overwrite:** Runtime Swagger/OpenAPI (`AddOpenApi()` / `Swashbuckle.AspNetCore`) is strictly read-only documentation and MUST NEVER overwrite [contracts/openapi.yaml](../contracts/openapi.yaml).

## 3. Frontend Architecture & Boundaries (`apps/web/`)

- **Golden Reference (`apps/web/src/features/auth/`):**
  ```text
  apps/web/src/features/auth/
  └── components/
      ├── __tests__/
      │   ├── login-form.test.tsx
      │   └── register-form.test.tsx
      ├── login-form.tsx
      └── register-form.tsx
  ```
  *(Auth query/session hooks reside in `src/lib/auth.tsx` and `src/lib/authorization.tsx`; new vertical features may add `api/` and `types/` subfolders as needed.)*
- **State, API Client & Error Handling:** Server state uses TanStack Query v5; UI/notification state uses Zustand; forms use React Hook Form + Zod. All HTTP calls flow through the shared Axios `api` client (`src/lib/api-client.ts`), which attaches `Authorization: Bearer`, unwraps `BaseResponse` (`{ code, data }`), dispatches error notifications, and redirects on `401`.
- **Styling & Testing Baseline:** Tailwind CSS + Radix UI primitives (aligned with `docs/specs/_shared/DESIGN.md` and `docs/specs/_shared/design-tokens.md`); unit/component tests run with Vitest + React Testing Library + MSW v2, and E2E tests live in `apps/web/e2e/` (Playwright).
- **Boundary Rules:**
  - Unidirectional flow: `shared -> features -> app` (shared modules never import from `features/` or `app/`).
  - No cross-feature imports (enforced by `import/no-restricted-paths` in `apps/web/.eslintrc.cjs`) and no barrel `index.ts` files inside `features/*`.
  - Browser/hardware API hooks (Web Speech, MediaRecorder, AudioContext) MUST live in `src/lib/` or `src/hooks/`, never in `features/<name>/api/`.
  - Never hand-write duplicate API DTOs; import directly from `src/types/openapi.generated.ts`.

## 4. Backend Architecture & Layer Dependency Rules (`services/api/SpeakingMatrix/`)

| Layer | Responsibility | Actual / Allowed Dependencies | Forbidden |
| :--- | :--- | :--- | :--- |
| `SpeakingMatrix.Shared` | Cross-layer constants (`UtilConstant`) | None | EF Core, AspNetCore, other projects |
| `SpeakingMatrix.Domain` | `AggregateRoot<T>`, entities, `Result`, domain exceptions, interfaces, domain services/facades | None currently *(Clean Arch allows `Shared`)* | EF Core, AspNetCore, `Infra`, `Application` |
| `SpeakingMatrix.Application` | MediatR (`12.5.0`) commands/queries/handlers, `ValidationBehavior`, FluentValidation, `DTOs`, `ResponseHelper` | `Domain`, `Shared` | `Infra`, `PersistenceFactory`, `Api`, `Microsoft.AspNetCore.Mvc` |
| `SpeakingMatrix.Infra` | `ApplicationDbContext`, `Migrations/`, `*Entity`, AutoMapper (`14.0.0`) `EntityMappingProfile`, repositories, `JwtTokenGenerator`, Serilog | `Domain`, `Shared` | `Api` |
| `SpeakingMatrix.PersistenceFactory` | `DatabaseFactory` (`MSSQL` / `PostgreSQL` / `SQLite`) & EF HealthChecks | `Infra`, `Shared` | `Api` |
| `SpeakingMatrix.Api` | `Program.cs`, `Controllers`, `Middlewares`, Swagger, `RateLimiter`, `/health` | `Application`, `Infra`, `Domain`, `Shared`, `PersistenceFactory` | Direct `DbContext` queries in controllers |
| `SpeakingMatrix.Application.Tests` | xUnit + Moq handler unit tests *(only test project currently; Integration/Serialization tests are Planned)* | `Api`, `Application`, `Domain`, `Infra` | Production secrets or remote DBs |

- **Domain Modules / Bounded Contexts:** Currently active: `Identity & Auth` (`AuthController`, `UsersController`, `User` aggregate). Upcoming Speaking Matrix learning contexts will be added vertically per [docs/PRD.md](PRD.md). Persistence is anchored at `src/SpeakingMatrix.Infra/Data/ApplicationDbContext.cs` with EF Core migrations under `src/SpeakingMatrix.Infra/Migrations/`.
- **Golden Reference (`Register` — `POST /api/Auth/register`):**
  - `Api/Controllers/AuthController.cs` (`Register`) -> `Application/Commands/Auth/RegisterCommand.cs` -> `Application/Validators/Auth/RegisterUserValidator.cs` (via `ValidationBehavior`) -> `Application/Handlers/Auth/RegisterHandler.cs` -> `Domain/Services/UserService.cs` -> `Infra/Repositories/UserRepository.cs` (`EntityMappingProfile` + `ApplicationDbContext`) -> `tests/SpeakingMatrix.Application.Tests/Handlers/Auth/`.

## 5. Cross-Cutting Concerns & External Integrations

- **AuthN / AuthZ:** Custom JWT Bearer (`JwtTokenGenerator`) with `BCrypt.Net-Next` password hashing. `BaseApiController` enforces `[Authorize]` by default (`[AllowAnonymous]` restricted to auth register/login). Every endpoint accessing user-scoped resources MUST enforce resource ownership checks (anti-IDOR).
- **Error Handling & Envelope:** `MetaFillingMiddleware` attaches `requestId`, `clientIp`, `userAgent`, and `locale`; `ExceptionHandlingMiddleware` maps `DomainException` to `BaseResponse<object>` and unhandled exceptions to `500`; `ValidationBehavior<TRequest, TResponse>` runs FluentValidation into `DomainException` (`400`); `ResponseHelper` standardizes `BaseResponse<T>` (`camelCase`).
- **Observability & Security:** Structured logging via Serilog (`SerilogConfigurator`, `SerilogLoggerService`); never log secrets or PII. `RateLimiter` (`PerIpPolicy`) protects API ingress alongside `/health`.
- **Database Migration Policy:** Startup executes `await dbContext.Database.MigrateAsync();` (never `EnsureCreated()`). Destructive schema changes use Two-Step Migration; AI agents run migrations exclusively against isolated local `Testing` DBs.
- **External Integrations Boundary:** All third-party services (AI/LLM, TTS/STT, Email, Storage) MUST define their ports/interfaces in `SpeakingMatrix.Domain` or `SpeakingMatrix.Application` and place concrete HTTP/SDK adapters in `SpeakingMatrix.Infra`.

## 6. Runtime Environments & ADR Pointers

| Environment | DB Provider | Config Source | Safety Notes |
| :--- | :--- | :--- | :--- |
| `Local Dev` | `MSSQL` (SQL Server) | `dotnet user-secrets` / local env vars (`appsettings*.json` keep `""`) | Never commit real keys or connection strings |
| `Isolated Testing (Step 5/6)` | `SQLite` (default) or local Docker `MSSQL` | `.env.test` (`ASPNETCORE_ENVIRONMENT=Testing`) | Disposable local data; zero real secrets |
| `Production` | `MSSQL` (Managed) | Host environment / secret store | Human-only migrations and deployments |

- **ADR Index:** Durable architectural decisions are indexed in [docs/decisions/INDEX.md](decisions/INDEX.md) (`status: accepted` ADRs are immutable).
- **Operational Invariants & Commands:** See root [AGENTS.md](../AGENTS.md), [apps/web/AGENTS.md](../apps/web/AGENTS.md), and [services/api/AGENTS.md](../services/api/AGENTS.md).
