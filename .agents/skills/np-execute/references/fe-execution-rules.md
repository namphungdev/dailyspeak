# Frontend Execution Rules (`np-execute`, `task_type: frontend`)

Apply these rules strictly when executing an approved Step 4 Frontend plan (`sop_step: step-4`).

## 1. Write Scope & Architecture Enforcement
- Confine all production source and test edits strictly to `apps/web/` (plus plan checkboxes and `.work/<###-feature>/`).
- Follow unidirectional module flow declared in `apps/web/AGENTS.md` (`shared -> features -> app`); never import across sibling features or from `src/app` into `src/features`.
- Never create barrel `index.ts` files inside `apps/web/src/features/<feature>/`.
- When adding a new feature folder under `apps/web/src/features/<feature>/`, register its `import/no-restricted-paths` zone in `apps/web/.eslintrc.cjs`.
- Keep browser/hardware APIs (Web Speech API, Microphone/MediaRecorder, AudioContext) inside `apps/web/src/lib/` or `apps/web/src/hooks/`, never inside feature `api/` modules.

## 2. Faithful Production Translation & Contract Hygiene
- **Mandatory Stitch Visual Ground Truth (Before Coding):** When `docs/specs/<###-feature>/spec.md` declares `stitch_screen_ids`, call `stitch:get_screen` + `stitch:download_file` for **every** screen ID, save HTML to `.work/<###-feature>/stitch-<screenId>.html`, render `.work/<###-feature>/ref-<screenId>.png` via Playwright, inspect it with `read_file` (`MediaResolution: "high"`), and inventory `apps/web/public/` brand assets (`logo-light.svg`, `favicon.svg`, etc.) before authoring or editing any UI component.
- **Visual Parity Self-Check Loop (Before Gate 4b):** Capture `.work/<###-feature>/live-<screenId>.png` from local Vite dev server (`VITE_APP_ENABLE_API_MOCKING=true`) at Stitch's exact viewport — capturing **both** Guest and Authenticated states when the route is dual-mode — compare against `ref-<screenId>.png` via `read_file` (`MediaResolution: "high"`), and complete all visual fixes in one batch before running the final verification suite. Record `stitch_screens_verified` and `visual_parity_checked: true` in `.work/<###-feature>/verification-status.json`.
- **Windows & Token Hygiene:** Save Stitch HTML with explicit UTF-8 encoding (`-Encoding UTF8` in PowerShell 5.1) so Vietnamese renders cleanly; strip `data:image/[^"]+` base64 URIs before printing/reading HTML; launch Playwright with `{ channel: 'msedge' }` fallback if bundled Chromium is absent.
- Translate the approved Stitch screens into idiomatic React + Tailwind components adhering to `docs/specs/_shared/DESIGN.md`, repository architecture, and shared UI primitives, and implement all UI states specified in `docs/specs/<###-feature>/spec.md`.
- **NEVER** raw copy-paste exported Stitch HTML markup or inline `<style>` blobs into production source files.
- Import API request/response types directly from the generated OpenAPI module (`apps/web/src/types/openapi.generated.ts`). **NEVER** hand-write duplicate API DTO interfaces.
- Wire MSW mock handlers/fixtures strictly conforming to `contracts/openapi.yaml` and isolate mock-to-real switching behind the shared API client (`VITE_APP_API_URL`) so Step 6 (`np-e2e-verify`) switches cleanly.
- If any required field, enum, status code, or error envelope is missing from `contracts/openapi.yaml`, **HARD PAUSE** immediately and instruct the Human to run `np-contract-change`.

## 3. Verification Commands (Resolve Dynamically From `apps/web/AGENTS.md`)
Always resolve and run the exact FE verification commands declared in `apps/web/AGENTS.md` inside `apps/web/`:
- Typecheck (e.g., `yarn check-types`)
- Lint & architectural boundary check (e.g., `yarn lint`)
- Unit & component test suite covering happy, empty, loading, validation, and error states (e.g., `yarn test --run`)
- Production bundle build (e.g., `yarn build`)

Confirm `exit 0` across every command with zero `[BS-1]` inline disables (`eslint-disable`, `@ts-ignore`, `@ts-expect-error`).
