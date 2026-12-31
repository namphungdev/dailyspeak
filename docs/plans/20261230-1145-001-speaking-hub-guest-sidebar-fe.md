---
feature: 001-speaking-hub
task_type: frontend
sop_step: step-4
status: completed
revision: 1
effort_budget: medium
baseline_commit: "abe04dfbb0c5a3837b5d9fb33c869cb5166b91d5"
---

# Implementation Plan: Speaking Hub Guest Stitch Alignment & 3-Tier Viewport-Locked Sidebar (`001-speaking-hub`) (Step 4 — Frontend)

- **Feature Spec:** `docs/specs/001-speaking-hub/spec.md` (`v1.3`)
- **Visual Contract:** Approved Stitch Screens (`stitch_project_id: projects/8363484811479868116`, `stitch_screen_ids`: `node_8559872453195631133` Speaking Hub, `node_9421399004365725247` Speaking Hub — Guest Preview, `node_13842531399325448236` Login Modal, `node_1877210245208210542` Register Modal) + `docs/specs/_shared/DESIGN.md`
- **Canonical API Contract:** `contracts/openapi.yaml` (`apps/web/src/types/openapi.generated.ts`)
- **Created:** `2026-12-30 11:45`
- **Rollback Checkpoint (Stamped at Step 6):** `TBD (Git Commit Hash / Tag: checkpoint/001-speaking-hub-v1.0)`

## 1. Business Summary & Acceptance Gate

- **Summary:** Execute a targeted Step 4 Frontend Delta (`1` new test file, `3` modified files) aligning the live Speaking Hub UI with `docs/specs/001-speaking-hub/spec.md` (`v1.3`), Stitch Guest screen `node_9421399004365725247` ("Luyện nói (Khách) — DailySpeak"), and the updated `docs/specs/_shared/DESIGN.md` 13-screen Persistent App Shell invariant. Specifically: (1) lock the left sidebar to the viewport (`sticky top-0 h-screen overflow-hidden` on desktop; `h-full overflow-hidden` on mobile drawer) using a 3-tier flex-column layout (pinned logo header, `min-h-0 flex-1 overflow-y-auto` scrollable navigation body, pinned footer) so the footer never drifts to the bottom of tall pages; (2) update the Guest sidebar footer to hide the disabled `"Nâng cấp"` button and `"Khách"` box in favor of a full-width primary `#0F766E` `"Đăng nhập"` pill above `"Chính sách bảo mật · Điều khoản"`; (3) streamline the Guest right rail in `TopicSummaryRail` to the single Stitch `"Chế độ xem trước"` login CTA card with one primary `"Đăng nhập"` button (removing the extra Topic Overview Card and secondary `"Tạo tài khoản"` button); and (4) update/add unit tests covering both components.
- **Shared Tokens & Primitives Reused:** All existing `DESIGN.md` Tailwind tokens (`bg-surface-card`, `bg-teal-brand`, `border-stone-border`, `text-ink-primary`, `text-ink-secondary`), Lucide icons (`LogIn`, `Sparkles`, `Crown`, `LogOut`), `useUser` / `useLogout`, `useLearnerStreak`, and `AuthModal` (zero duplicate DTOs or new runtime dependencies).
- **Acceptance Gate Commands (resolved from `apps/web/AGENTS.md` & `harness/checks.tsv`):**
  - Inside `apps/web/`: `yarn check-types`, `yarn lint`, `yarn test --run`, `yarn build` (all `exit 0`)
  - Repo root: `node harness/checks/run-all.mjs --phase pre-commit` (`exit 0`, zero `[BS-1]` suppressions)
  - Visual Parity Self-Check (Step 4.5): Playwright desktop (`1280×1024`) and mobile (`390×844`) verification of Guest `/speaking` against Stitch `node_9421399004365725247` confirming pinned sidebar footer during page scroll, Guest sidebar footer without `"Nâng cấp"`, and single-card Guest right rail.

## 2. Component Diagram (PlantUML) & Stitch Layout Anatomy

```plantuml
@startuml
package "apps/web/src" {
  component "app/components/speaking-shell.tsx [MODIFIED]" as Shell
  component "app/components/__tests__/speaking-shell.test.tsx [NEW]" as ShellTest
  component "app/components/auth-modal.tsx [REUSED]" as AuthModal
  component "features/speaking-hub/components/speaking-hub-view.tsx [REUSED]" as HubView
  component "features/speaking-hub/components/topic-summary-rail.tsx [MODIFIED]" as SummaryRail
  component "features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx [MODIFIED]" as HubTest
}

Shell --> AuthModal : openAuthModal('login')
Shell --> HubView : render prop context
HubView --> SummaryRail : isAuthenticated, onRequireAuth
ShellTest ..> Shell : verifies 3-tier layout & guest/auth footer
HubTest ..> HubView : verifies single-card guest rail
@enduml
```

### 2.1 Stitch Layout Anatomy (`node_9421399004365725247` — "Luyện nói (Khách) — DailySpeak")
- **Left Sidebar (`224px` / `w-56`, `#FFFFFF`, `border-r border-stone-border`, `px-3 py-4`):**
  - *Viewport Lock:* Desktop `<aside>` uses `sticky top-0 h-screen overflow-hidden`; Mobile drawer `<aside>` uses `h-full overflow-hidden` with `navContent` wrapped in `min-h-0 flex-1`.
  - *Tier 1 — Logo Header (`shrink-0 pb-4`):* DailySpeak logo + disabled collapse chevron (`ChevronLeft`).
  - *Tier 2 — Scrollable Nav (`min-h-0 flex-1 overflow-y-auto`):* 4 nav groups (`Kỹ năng`, `Thực hành`, `Kho ký ức`, `Của bạn`) with `"Luyện nói"` active pill (`bg-teal-tint/35 border-teal-brand/30 text-teal-ink`) and disabled showcase items.
  - *Tier 3 — Pinned Footer (`shrink-0 flex flex-col gap-3 border-t border-stone-border pt-4 mt-3`):*
    - **Guest (`!isAuthenticated`):** Full-width primary pill button (`w-full rounded-full bg-teal-brand px-4 py-2 text-xs font-semibold text-white`, `LogIn` icon + `"Đăng nhập"`, calls `openAuthModal('login')`) + legal text (`"Chính sách bảo mật · Điều khoản"`). Hides `"Nâng cấp"` and `"Khách"` box.
    - **Authenticated (`isAuthenticated`):** Preserves disabled `"Nâng cấp"` pill + user card (`initials`, `displayName`, `"Chuỗi X ngày"`, logout button) + `"Chính sách bảo mật · Điều khoản"`.
- **Top Header Bar (`h-14`, `sticky top-0 z-30`):** Unchanged — already matches `node_9421399004365725247` (`[Search (disabled)]`, `EN → VI`, `[Premium (disabled)]`, `"Đăng nhập"` pill in Guest mode; Streak pill + user menu in Authenticated mode).
- **Right 4-Col Rail (`lg:col-span-4`) in Guest Mode:**
  - Single card (`data-testid="guest-onboarding-card"`, `rounded-xl border border-stone-border bg-surface-card p-5 flex flex-col gap-3`):
    - Eyebrow (`Sparkles` icon + `"Chế độ xem trước"`, `text-teal-brand uppercase tracking-wider`).
    - Headline (`"Đăng nhập để lưu tiến độ & giữ chuỗi"`, `font-display text-lg font-bold text-ink-primary`).
    - Body (`"Theo dõi số bài đã hoàn thành, giữ chuỗi luyện nói mỗi ngày và trò chuyện trực tiếp cùng gia sư AI Luka."`, `text-xs leading-relaxed text-ink-secondary`).
    - Single full-width primary CTA (`LogIn` icon + `"Đăng nhập"`, `rounded-full bg-teal-brand px-4 py-2.5 text-xs font-semibold text-white shadow-sm`, calls `onRequireAuth('login')`). No Topic Overview Card above it; no secondary `"Tạo tài khoản"` button.

## 3. Unit Contracts & Atomic Tasks (Approve Before Coding)

### - [x] FE-GUEST-1: Viewport-Locked 3-Tier Left Sidebar & Guest Sidebar Footer Alignment
- **Target File(s):** `apps/web/src/app/components/speaking-shell.tsx`
- **Parameters / Props:** Unchanged `SpeakingShellProps = { children: (ctx: SpeakingShellContext) => React.ReactNode }`.
- **Returns / UI States:**
  - Restructures `navContent` root from `flex h-full flex-col justify-between` to `flex h-full min-h-0 flex-col` with 3 explicit tiers:
    1. Logo header row (`shrink-0 pb-4`)
    2. `<nav aria-label="Điều hướng chính" className="min-h-0 flex-1 overflow-y-auto pr-1 flex flex-col gap-5">`
    3. Sidebar footer (`shrink-0 mt-3 flex flex-col gap-3 border-t border-stone-border pt-4`)
  - Updates Desktop `<aside>` classes from `min-h-screen` to `sticky top-0 h-screen overflow-hidden`.
  - Updates Mobile drawer `<aside>` to include `h-full overflow-hidden` and wraps `{navContent}` inside `<div className="min-h-0 flex-1">{navContent}</div>` so the drawer nav scrolls cleanly below the close button while pinning the footer.
  - Moves the disabled `"Nâng cấp"` button strictly inside the `isAuthenticated && userQuery.data` branch of the sidebar footer; in Guest mode, renders only the full-width primary `#0F766E` `"Đăng nhập"` pill button (calling `openAuthModal('login')` and closing mobile menu if open) above `"Chính sách bảo mật · Điều khoản"`.
- **Errors:** Preserves existing `streakQuery` error/retry handling and `AuthModal` error display unchanged.
- **Side Effects:** Clicking Guest sidebar `"Đăng nhập"` opens `AuthModal` in `login` mode (and sets `mobileMenuOpen(false)` on mobile).
- **Duplication Check:** Searched `apps/web/src/app/components/` — `speaking-shell.tsx` is the single persistent shell component across all Speaking routes; no duplicate sidebar/shell exists.
- **Performance / Concurrency Notes:** Pure CSS layout refactor (`sticky top-0 h-screen` + flex scroll container); zero new state, effects, or re-renders.
- **Verification:** `yarn check-types && yarn lint && yarn test --run` (including new `speaking-shell.test.tsx`).

### - [x] FE-GUEST-2: Single-Card Guest Right Rail Alignment
- **Target File(s):** `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx`
- **Parameters / Props:** Unchanged `TopicSummaryRailProps` (`onRequireAuth: (mode?: 'login' | 'register') => void` kept compatible with `SpeakingHubView`).
- **Returns / UI States:**
  - In `!isAuthenticated` branch, removes `guest-topic-overview-card` and the secondary `"Tạo tài khoản"` button (and drops unused `UserPlus` import from `lucide-react`).
  - Renders solely `<aside className="flex flex-col gap-4">` containing `<article data-testid="guest-onboarding-card">` matching Stitch `node_9421399004365725247` (`"Chế độ xem trước"`, `"Đăng nhập để lưu tiến độ & giữ chuỗi"`, body text, and single full-width primary `"Đăng nhập"` pill calling `onRequireAuth('login')`).
  - Preserves Authenticated `Topic Progress` + `Next Up` / `Topic Completed` cards and Loading skeletons 100% unchanged.
- **Errors:** Returns `null` when `!topic` (unchanged); error banners remain handled by parent `SpeakingHubView`.
- **Side Effects:** Clicking `"Đăng nhập"` invokes `onRequireAuth('login')`.
- **Duplication Check:** Searched `apps/web/src/features/speaking-hub/components/` — `topic-summary-rail.tsx` is the sole component rendering the right 4-col rail.
- **Performance / Concurrency Notes:** Reduces DOM node count in Guest mode; zero extra renders or hooks.
- **Verification:** `yarn check-types && yarn lint && yarn test --run`.

### - [x] FE-GUEST-3: Guest Rail & Shell Unit Tests
- **Target File(s):** `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` [MODIFIED], `apps/web/src/app/components/__tests__/speaking-shell.test.tsx` [NEW]
- **Parameters / Props:** Uses existing `rtlRender`, `QueryClientProvider`, `MemoryRouter`, and MSW handlers (`createUser`, `loginAsUser`) from `@/testing/test-utils`.
- **Returns / UI States:**
  - In `speaking-hub-view.test.tsx`: Updates the Guest preview test to assert `guest-topic-overview-card` is NOT rendered, `"Tạo tài khoản"` button is NOT rendered, `guest-onboarding-card` renders with `"Chế độ xem trước"` + `"Đăng nhập"`, and clicking `"Đăng nhập"` inside `guest-onboarding-card` calls `onRequireAuth('login')`.
  - In `speaking-shell.test.tsx` [NEW]:
    1. Verifies desktop `<aside>` has viewport-locked classes (`sticky`, `top-0`, `h-screen`, `overflow-hidden`) and `<nav>` has independent scroll classes (`flex-1`, `overflow-y-auto`, `min-h-0`).
    2. Verifies Guest sidebar footer renders full-width `"Đăng nhập"` + `"Chính sách bảo mật · Điều khoản"`, does NOT render `"Nâng cấp"` or `"Khách"`, and clicking `"Đăng nhập"` opens `AuthModal`.
    3. Verifies Authenticated sidebar footer renders `"Nâng cấp"`, user display name/streak, and logout button.
- **Errors:** Runs cleanly with MSW `onUnhandledRequest: 'error'` and zero console warnings.
- **Side Effects:** Isolated per-test `QueryClient` and `localStorage` cleanup.
- **Duplication Check:** Checked `apps/web/src/app/components/__tests__/` — directory does not yet exist; `speaking-hub-view.test.tsx` only tests `SpeakingHubView` (cannot import `SpeakingShell` due to Bulletproof React `features -> app` boundary). Placing `speaking-shell.test.tsx` under `app/components/__tests__/` preserves strict unidirectional boundaries.
- **Performance / Concurrency Notes:** Lightweight RTL tests (< 200ms); mocks/MSW reuse existing handlers.
- **Verification:** `yarn check-types && yarn lint && yarn test --run && yarn build` + `node harness/checks/run-all.mjs --phase pre-commit`.

## 4. Affected Files & File Budget (Granularity Gate)

- **Anchor Comparison:** `1` new file (`speaking-shell.test.tsx`) and `3` modified files (`4` total) vs. `13` modified files in the prior Delta plan (`20261230-1040-001-speaking-hub-cache-guest-fe.md`) and `17` new files in the baseline plan (`20261229-2338-001-speaking-hub-fe.md`). Strictly minimal scope.

| Action | File Path | Justification |
| :--- | :--- | :--- |
| MODIFIED | `apps/web/src/app/components/speaking-shell.tsx` | Lock desktop/mobile sidebar to viewport (3-tier flex layout) and align Guest sidebar footer to Stitch `node_9421399004365725247` |
| MODIFIED | `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx` | Simplify Guest right rail to single `"Chế độ xem trước"` login card matching Stitch `node_9421399004365725247` |
| MODIFIED | `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` | Update Guest preview assertions to match single-card rail (`v1.3`) |
| NEW | `apps/web/src/app/components/__tests__/speaking-shell.test.tsx` | Unit test verifying 3-tier viewport-locked sidebar layout and Guest vs. Authenticated footer states without violating `features -> app` lint rules |

- **Not Changing:**
  - `contracts/openapi.yaml`, `apps/web/src/types/openapi.generated.ts`, `services/api/**`, `harness/**`
  - `apps/web/src/features/speaking-hub/components/speaking-hub-view.tsx` (mobile Step 1 compact `"Đăng nhập"` banner already matches `spec.md` `v1.3`)
  - `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx`, `lesson-roadmap.tsx`, `streak-pill.tsx`
  - `apps/web/src/app/components/auth-modal.tsx`, `apps/web/src/features/auth/**`, `apps/web/src/lib/**`, `apps/web/src/testing/mocks/**`

## 5. Codebase Context & Reuse Anchors

- `apps/web/src/app/components/speaking-shell.tsx` — Current persistent sidebar (`L90-L296`) using `min-h-screen` and `justify-between`; holds Guest/Authenticated footer branches (`L202-L266`).
- `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx` — Current Guest rail (`L52-L115`) rendering 2 cards and 2 buttons; Authenticated rail (`L117-L193`) stays untouched.
- `apps/web/src/features/speaking-hub/components/speaking-hub-view.tsx` — Composes `TopicSelectorStrip`, `LessonRoadmap`, and `TopicSummaryRail` with mobile 2-step flow (`L165-L243`).
- `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` — Existing RTL + MSW suite (`L55-L99` covers Guest preview).
- `apps/web/src/testing/test-utils.tsx` — Provides `rtlRender`, `createUser`, `loginAsUser`, `screen`, `userEvent`, `waitFor`.

## 6. UI States & Test / Edge-Case Data Matrix

| Scenario | Mock / Input State | Expected UI / Assertion |
| :--- | :--- | :--- |
| Guest Sidebar Footer & 3-Tier Scroll Lock | Unauthenticated `SpeakingShell` | Desktop `<aside>` has `sticky top-0 h-screen overflow-hidden`; `<nav>` has `min-h-0 flex-1 overflow-y-auto`; footer shows full-width `"Đăng nhập"` + `"Chính sách bảo mật · Điều khoản"`, hides `"Nâng cấp"` & `"Khách"`; clicking `"Đăng nhập"` opens `AuthModal` |
| Authenticated Sidebar Footer | Authenticated `SpeakingShell` (`loginAsUser`) | Footer renders disabled `"Nâng cấp"`, user card (`initials`, `displayName`, `"Chuỗi X ngày"`), logout button, and `"Chính sách bảo mật · Điều khoản"` |
| Guest Right Rail (`spec.md` `v1.3`) | Unauthenticated `SpeakingHubView` | `guest-topic-overview-card` absent; `"Tạo tài khoản"` absent; `guest-onboarding-card` renders `"Chế độ xem trước"` + `"Đăng nhập"` calling `onRequireAuth('login')` |
| Authenticated Hub & Error/Empty States | Authenticated `SpeakingHubView` / HTTP `500` | Existing sequential unlock, Topic Completed, cache/prefetch, and error-retry assertions remain green |

## 7. Architectural Decisions

- **Decision 1 — Keep `SpeakingShell` Test in `app/components/__tests__/speaking-shell.test.tsx`:** Add `1` focused test file in `app/` `(Recommended, High reversibility)` vs. testing `SpeakingShell` from `features/speaking-hub/` (forbidden by ESLint `import/no-restricted-paths`).
- **Decision 2 — Preserve `onRequireAuth(mode?: 'login' | 'register')` Prop Signature:** Keep the optional `mode` parameter in `TopicSummaryRailProps` `(Recommended, High reversibility)` so `SpeakingHubView` and `SpeakingHubRoute` require zero signature churn while Guest CTAs pass `'login'`.

## 8. Revision History

| Revision | Date | Summary of Human Feedback & Changes |
| :--- | :--- | :--- |
| 1 | `2026-12-30` | Initial Step 4 Frontend Delta Plan aligning `SpeakingShell` (3-tier viewport-locked sidebar + Guest footer) and `TopicSummaryRail` (single Guest card) with `spec.md` `v1.3`, `DESIGN.md`, and Stitch `node_9421399004365725247`. |
