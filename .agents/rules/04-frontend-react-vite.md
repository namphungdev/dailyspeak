---
trigger: glob
globs: apps/web/**
description: React 18 + Vite + TypeScript (Bulletproof React) architecture, ESLint feature boundaries, OpenAPI Contract-First layer, and quality gates.
---

# Frontend React + Vite + TypeScript Rules (`apps/web`)

## Stack & Language Discipline
- Stack: React 18, **React Router v7** (import from `'react-router'` / `'react-router/dom'`, NEVER `'react-router-dom'`), Vite 5, **TypeScript (strict)**, Tailwind CSS (`apps/web/tailwind.config.cjs`, `apps/web/src/index.css`), Radix UI, Lucide React, TanStack Query v5, `react-query-auth`, Axios, React Hook Form + Zod, Zustand, Vitest + MSW v2, Playwright.
- Always use **`yarn`** (never `npm` or `pnpm`) and LF line endings (`linebreak-style: unix`). If Corepack `yarn` hits `EPERM` inside the Windows sandbox, invoke `apps/web/node_modules/.bin/*` via Node.js (as `harness/checks/run-all.mjs` does).
- Reference `apps/web/docs/` as **read-only**; Root `/docs/` (`docs/sop.md`, `docs/specs/###-feature/`, `docs/specs/_shared/DESIGN.md`, `docs/plans/`, legacy `design-tokens.md`) and `contracts/openapi.yaml` always take precedence.

## Bulletproof React Boundaries & Lint Rules
- **Unidirectional flow (`shared -> features -> app`):**
  - `src/components`, `src/hooks`, `src/lib`, `src/types`, `src/utils` NEVER import from `src/features` or `src/app`.
  - `src/features/*` NEVER import from `src/app` or sibling features.
  - No barrel files (`index.ts`) inside `src/features/*`; import target files directly using `@/` alias.
- **ESLint Boundary & Style Rules (`apps/web/.eslintrc.cjs`):**
  - Every new feature under `apps/web/src/features/<feature>/` MUST register its `import/no-restricted-paths` zone in `apps/web/.eslintrc.cjs`.
  - Obey `import/order` (builtin/external/internal/parent/sibling/index/object, alphabetized with newlines between groups), `import/no-cycle`, `plugin:tailwindcss/recommended` (avoid unconfigured custom classnames), and Prettier (`apps/web/.prettierrc`).
- **Browser / Hardware Hooks:** Place Web Speech API, Microphone, MediaRecorder, or Audio hooks in `apps/web/src/lib/` or `apps/web/src/hooks/`, NEVER inside `src/features/<feature>/api/`.
- **Naming:** `kebab-case` for files/folders (`eslint-plugin-check-file`), `PascalCase` for React components.

## Contract-First API & Styling
- Import generated API types from `apps/web/src/types/openapi.generated.ts` (generated from `contracts/openapi.yaml` via `yarn contract:gen` in Step 3; does not exist until generated); never hand-write duplicate API DTOs.
- Use shared `api` client (`apps/web/src/lib/api-client.ts`, reading `VITE_APP_API_URL`) + Zod schemas + TanStack Query hooks in `apps/web/src/features/<feature>/api/`. Note that `api-client.ts` attaches `Authorization: Bearer` from `localStorage.access_token`, **auto-unwraps `{ code, data }` envelopes to `payload.data`**, dispatches error notifications, and redirects to `/auth/login` on `401`.
- Translate the approved Stitch visual contract (`stitch_project_id` / `stitch_screen_ids` in `docs/specs/###-feature/spec.md`) cleanly into React components using `docs/specs/_shared/DESIGN.md` (or `docs/specs/_shared/design-tokens.md` fallback); never copy-paste raw generated HTML.
- Explicitly handle all required UI states: **Populated / Empty / Loading / Error / Validation**. Zero inline lint disables (`[BS-1]`).

## Verification Commands & Service Guide
- Run inside `apps/web/` (see `apps/web/AGENTS.md` for full details):
  - `yarn check-types` | `yarn lint` | `yarn test --run` | `yarn build`
  - Contract sync: `yarn contract:lint` | `yarn contract:gen`
