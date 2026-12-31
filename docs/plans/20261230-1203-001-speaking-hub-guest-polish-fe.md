---
feature: 001-speaking-hub
task_type: frontend
sop_step: step-4
status: completed
revision: 1
effort_budget: small
baseline_commit: "abe04dfbb0c5a3837b5d9fb33c869cb5166b91d5"
---

# Implementation Plan: Speaking Hub Guest Header Icon & Showcase Topic Count Polish (`001-speaking-hub`) (Step 4 — Frontend)

- **Feature Spec:** `docs/specs/001-speaking-hub/spec.md` (`v1.3`)
- **Visual Contract:** Approved Stitch Screens (`stitch_project_id: projects/8363484811479868116`, `stitch_screen_ids`: `node_8559872453195631133` Speaking Hub, `node_9421399004365725247` Speaking Hub — Guest Preview, `node_13842531399325448236` Login Modal, `node_1877210245208210542` Register Modal) + `docs/specs/_shared/DESIGN.md`
- **Canonical API Contract:** `contracts/openapi.yaml` (`apps/web/src/types/openapi.generated.ts`)
- **Created:** `2026-12-30 12:03`
- **Rollback Checkpoint (Stamped at Step 6):** `TBD (Git Commit Hash / Tag: checkpoint/001-speaking-hub-v1.0)`

## 1. Business Summary & Acceptance Gate

- **Summary:** Execute a focused Step 4 Frontend Polish Delta (`0` new files, `4` modified files) fixing two remaining Guest UI parity gaps against Stitch `node_9421399004365725247` ("Luyện nói (Khách) — DailySpeak"):
  1. Remove the `LogIn` icon from the top-header Guest `"Đăng nhập"` pill button in `apps/web/src/app/components/speaking-shell.tsx` so it renders text-only `"Đăng nhập"`, while preserving the `LogIn` icon in the left sidebar footer and right-rail Guest CTA card.
  2. Hide the progress bar and `0/80` ratio on disabled `B1`–`C2` showcase topic cards in `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` when `!isAuthenticated`, displaying `{card.totalLessons} bài` (e.g., `80 bài`) consistently with real A1/A2 Guest topic cards and Stitch `node_9421399004365725247` (preserving the progress bar + `0/80` in Authenticated mode).
- **Shared Tokens & Primitives Reused:** Existing `DESIGN.md` Tailwind tokens (`bg-teal-brand`, `text-ink-secondary`, `border-stone-border`), `SpeakingShell`, `TopicSelectorStrip`, and RTL/MSW test helpers (zero new dependencies or duplicate DTOs).
- **Acceptance Gate Commands (resolved from `apps/web/AGENTS.md` & `harness/checks.tsv`):**
  - Inside `apps/web/`: `yarn check-types`, `yarn lint`, `yarn test --run`, `yarn build` (all `exit 0`)
  - Repo root: `node harness/checks/run-all.mjs --phase pre-commit` (`exit 0`, zero `[BS-1]` suppressions)
  - Visual Parity Self-Check (Step 4.5): Playwright desktop (`1280×1024`) verification of Guest `/speaking` against `.work/001-speaking-hub/ref-node_9421399004365725247.png` confirming text-only `"Đăng nhập"` in the top header and `80 bài` (without progress bars) on `B1`–`C2` showcase cards.

## 2. Component Diagram (PlantUML) & Stitch Layout Anatomy

```plantuml
@startuml
package "apps/web/src" {
  component "app/components/speaking-shell.tsx [MODIFIED]" as Shell
  component "app/components/__tests__/speaking-shell.test.tsx [MODIFIED]" as ShellTest
  component "features/speaking-hub/components/speaking-hub-view.tsx [REUSED]" as HubView
  component "features/speaking-hub/components/topic-selector-strip.tsx [MODIFIED]" as TopicStrip
  component "features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx [MODIFIED]" as HubTest
}

Shell --> HubView : render prop context
HubView --> TopicStrip : isAuthenticated, topics, selectedSlug
ShellTest ..> Shell : verifies header login button has no icon
HubTest ..> HubView : verifies Guest B1-C2 cards show "80 bài"
@enduml
```

### 2.1 Stitch Layout Anatomy (`node_9421399004365725247` — "Luyện nói (Khách) — DailySpeak")
- **Top Header Bar (`h-14`, `sticky top-0 z-30`):**
  - Right cluster in Guest mode: `[EN → VI]` badge, `[Premium (disabled)]` pill, and text-only primary `#0F766E` (`bg-teal-brand`) `"Đăng nhập"` pill button (no leading icon).
  - Left sidebar footer and right-rail Guest CTA card retain their `LogIn` icon per Stitch.
- **Topic Selector Grid (`CHỌN CHỦ ĐỀ ĐỂ LUYỆN`):**
  - In Guest mode (`!isAuthenticated`), **all** topic cards (active `A1`/`A2` and disabled `B1`–`C2` showcase cards) omit progress bars and display `{totalLessons} bài` (`6 bài` for seeded `A1`/`A2`, `80 bài` for `B1`–`C2`).
  - In Authenticated mode (`isAuthenticated`), `A1`/`A2` cards display progress bar + `{completedLessons}/{totalLessons}`, and `B1`–`C2` showcase cards display progress bar + `0/80`.

## 3. Unit Contracts & Atomic Tasks (Approve Before Coding)

### - [x] FE-POLISH-1: Text-Only Top-Header Guest Login Pill
- **Target File(s):** `apps/web/src/app/components/speaking-shell.tsx`
- **Parameters / Props:** Unchanged `SpeakingShellProps`.
- **Returns / UI States:**
  - In the top `<header>` Guest branch, remove `<LogIn className="size-3.5" aria-hidden="true" />` from the `"Đăng nhập"` button so it renders text-only `Đăng nhập` inside the `#0F766E` (`bg-teal-brand`) pill.
  - Preserve `<LogIn className="size-4 shrink-0" aria-hidden="true" />` in the left sidebar footer `"Đăng nhập"` button.
- **Errors:** None; existing `AuthModal` trigger behavior unchanged.
- **Side Effects:** Clicking top-header `"Đăng nhập"` opens `AuthModal` in `login` mode.
- **Duplication Check:** Searched `apps/web/src/app/components/` — `speaking-shell.tsx` is the single persistent application shell rendering the top header.
- **Performance / Concurrency Notes:** Removes 1 SVG element from the Guest header; zero extra state or re-renders.
- **Verification:** `yarn check-types && yarn lint && yarn test --run`.

### - [x] FE-POLISH-2: Hide Progress Bars on Guest `B1`–`C2` Showcase Cards
- **Target File(s):** `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx`
- **Parameters / Props:** Unchanged `TopicSelectorStripProps` (`isAuthenticated: boolean` already passed by `SpeakingHubView`).
- **Returns / UI States:**
  - Add `totalLessons: 80` to each entry in `SHOWCASE_CARDS` (`B1`, `B2`, `C1`, `C2`).
  - In `SHOWCASE_CARDS.map(...)`, conditionally render the card footer:
    - When `isAuthenticated` is `true`: render the progress bar + `{card.count}` (`0/80`) unchanged.
    - When `isAuthenticated` is `false`: render `<span className="font-mono text-[11px] tabular-nums text-ink-secondary">{card.totalLessons} bài</span>` without any progress bar.
- **Errors:** None; disabled `aria-disabled="true"` state preserved.
- **Side Effects:** None.
- **Duplication Check:** Searched `apps/web/src/features/speaking-hub/components/` — `topic-selector-strip.tsx` is the sole component rendering the topic grid and `SHOWCASE_CARDS`.
- **Performance / Concurrency Notes:** Reduces DOM nodes in Guest mode (`4` fewer progress bar wrappers); zero extra state or re-renders.
- **Verification:** `yarn check-types && yarn lint && yarn test --run`.

### - [x] FE-POLISH-3: Update Shell & Hub Unit Tests for Header Icon & Guest Topic Count
- **Target File(s):** `apps/web/src/app/components/__tests__/speaking-shell.test.tsx` [MODIFIED], `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` [MODIFIED]
- **Parameters / Props:** Reuses `rtlRender`, `within`, `screen`, `createUser`, `loginAsUser` from `@/testing/test-utils` and `@testing-library/react`.
- **Returns / UI States:**
  - In `speaking-shell.test.tsx`: Locate the top header via `screen.getByRole('banner')`, assert `within(banner).getByRole('button', { name: 'Đăng nhập' })` does NOT contain an `<svg` (`expect(headerLoginBtn).not.toContainHTML('<svg')`), while the sidebar footer `"Đăng nhập"` button still renders an `<svg` (`expect(sidebarLoginBtn).toContainHTML('<svg')`). Uses `@testing-library/jest-dom` matchers to avoid `testing-library/no-node-access` lint errors.
  - In `speaking-hub-view.test.tsx`: In the Guest preview test, assert `80 bài` is rendered for `B1`–`C2` showcase cards (`screen.getAllByText('80 bài')` has length `4`) and `0/80` is NOT in the document (`expect(screen.queryByText('0/80')).not.toBeInTheDocument()`). In the Authenticated test, assert `0/80` IS rendered for showcase cards.
- **Errors:** Runs cleanly with MSW `onUnhandledRequest: 'error'` and zero ESLint warnings.
- **Side Effects:** Isolated per-test `QueryClient` and `localStorage` cleanup.
- **Duplication Check:** Updates existing test suites in place; zero new test files.
- **Performance / Concurrency Notes:** Adds <10ms to existing RTL runs.
- **Verification:** `yarn check-types && yarn lint && yarn test --run && yarn build` + `node harness/checks/run-all.mjs --phase pre-commit`.

## 4. Affected Files & File Budget (Granularity Gate)

- **Anchor Comparison:** `0` new files, `4` modified files (`4` total) vs. `1` new and `3` modified in the prior delta plan (`20261230-1145-001-speaking-hub-guest-sidebar-fe.md`). Strictly minimal scope.

| Action | File Path | Justification |
| :--- | :--- | :--- |
| MODIFIED | `apps/web/src/app/components/speaking-shell.tsx` | Remove `LogIn` icon from top-header Guest `"Đăng nhập"` button per Stitch `node_9421399004365725247` |
| MODIFIED | `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` | Render `{totalLessons} bài` (`80 bài`) without progress bar on `B1`–`C2` showcase cards in Guest mode |
| MODIFIED | `apps/web/src/app/components/__tests__/speaking-shell.test.tsx` | Assert top-header Guest `"Đăng nhập"` has no `<svg>` icon while sidebar footer retains its icon |
| MODIFIED | `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` | Assert `B1`–`C2` showcase cards show `80 bài` (no `0/80`) in Guest mode and `0/80` in Authenticated mode |

- **Not Changing:**
  - `contracts/openapi.yaml`, `apps/web/src/types/openapi.generated.ts`, `services/api/**`, `harness/**`
  - `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx`, `lesson-roadmap.tsx`, `speaking-hub-view.tsx`, `streak-pill.tsx`
  - `apps/web/src/app/components/auth-modal.tsx`, `apps/web/src/features/auth/**`, `apps/web/src/lib/**`, `apps/web/src/testing/mocks/**`

## 5. Codebase Context & Reuse Anchors

- `apps/web/src/app/components/speaking-shell.tsx` — Top header Guest `"Đăng nhập"` button (`L381-L388`) and sidebar footer `"Đăng nhập"` button (`L248-L259`).
- `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` — `SHOWCASE_CARDS` (`L17-L38`) and showcase card rendering (`L251-L276`).
- `apps/web/src/app/components/__tests__/speaking-shell.test.tsx` — Existing `SpeakingShell` RTL + MSW test suite.
- `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` — Existing `SpeakingHubView` RTL + MSW test suite.

## 6. UI States & Test / Edge-Case Data Matrix

| Scenario | Mock / Input State | Expected UI / Assertion |
| :--- | :--- | :--- |
| Guest Top Header Login Pill | Unauthenticated `SpeakingShell` | `within(banner).getByRole('button', { name: 'Đăng nhập' })` renders text-only (no `<svg>`); sidebar footer `"Đăng nhập"` retains `<svg>` |
| Guest Showcase Topic Cards (`B1`–`C2`) | Unauthenticated `SpeakingHubView` | `B1`–`C2` cards render `80 bài` (4 matches) without progress bars; `0/80` is absent |
| Authenticated Showcase Topic Cards (`B1`–`C2`) | Authenticated `SpeakingHubView` (`loginAsUser`) | `B1`–`C2` cards render progress bar + `0/80` |

## 7. Revision History

| Revision | Date | Summary of Human Feedback & Changes |
| :--- | :--- | :--- |
| 1 | `2026-12-30` | Initial Step 4 Frontend Polish Plan removing the top-header Guest `"Đăng nhập"` icon and hiding progress bars on Guest `B1`–`C2` showcase cards (`80 bài`). |
