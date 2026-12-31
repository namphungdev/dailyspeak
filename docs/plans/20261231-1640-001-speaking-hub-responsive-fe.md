---
feature: 001-speaking-hub
task_type: frontend
sop_step: step-4
status: completed
revision: 1
effort_budget: medium
baseline_commit: "d8d88d45b4659f41ca8a84326dde0efa222f2f4e"
---

# Implementation Plan: Speaking Hub Desktop Surface & Mobile Responsive Alignment (`001-speaking-hub`) (Step 4 — Frontend)

- **Feature Spec:** `docs/specs/001-speaking-hub/spec.md` (v1.4)
- **Visual Contract (Verified via Stitch MCP — `projects/8363484811479868116`):**
  - Desktop: `node_8559872453195631133` (*"Luyện nói — DailySpeak"*), `node_9421399004365725247` (*"Luyện nói (Khách) — DailySpeak"*), `node_13842531399325448236` (*"Đăng nhập — DailySpeak"*), `node_1877210245208210542` (*"Đăng ký — DailySpeak"*)
  - Mobile: `node_10399285475417023217` (*"Luyện nói (Mobile) — DailySpeak"*), `node_839016989882767482` (*"4 Kỹ năng (Mobile) — DailySpeak"*), `node_14682445135170961976` (*"Luyện nói (Khách · Mobile) — DailySpeak"*), `node_6323169296233394346` (*"Đăng nhập (Mobile) — DailySpeak"*), `node_15870154226620121281` (*"Đăng ký (Mobile) — DailySpeak"*)
- **Design System:** `docs/specs/_shared/DESIGN.md`
- **Canonical API Contract:** `contracts/openapi.yaml` (`apps/web/src/types/openapi.generated.ts` — unchanged)
- **Created:** `2026-12-31 16:40`
- **Rollback Checkpoint (Stamped at Step 6):** `TBD (Git Commit Hash / Tag: checkpoint/001-speaking-hub-v1.1)`

## 1. Business Summary & Acceptance Gate

- **Summary:** Align the existing `001-speaking-hub` Frontend UI (`SpeakingShell`, `SpeakingHubView`, `TopicSelectorStrip`, `LessonRoadmap`, `TopicSummaryRail`, and Tailwind tokens) to the updated Google Stitch visual contract across both Desktop (`>= 768px`) and Mobile (`< 768px`). Desktop adopts the `#F3F4F6` (`surface-workspace`) canvas with `soft-card` shadows, solid `#FFFFFF` top header, simplified left sidebar (`"Trang chủ"`, `"Kỹ năng"`, `"Thực hành"`), compact `"VI"` language pill, and sidebar-only logout card. Mobile replaces the legacy hamburger drawer and 2-step drill-down with a single combined scrollable page inside the Mobile Shell (Sticky Top Header, `3`-column compact mode tabs, `3×2` square CEFR cards, Sticky 3-tab Bottom Navigation Bar, and `"4 Kỹ năng"` Bottom Sheet). Zero API, MSW, or backend changes.
- **Shared Tokens & Primitives Reused:** `apps/web/tailwind.config.cjs`, `apps/web/src/index.css`, `apps/web/src/utils/cn.ts`, `lucide-react`, existing `@/app/components/auth-modal`, `@/features/speaking-hub/components/streak-pill`, and `@/features/speaking-hub/api/*`.
- **Generated Contract Types & Mocks Imported:** `apps/web/src/types/openapi.generated.ts` (reused unchanged); existing MSW handlers in `apps/web/src/testing/mocks/handlers/speaking-hub.ts` (reused unchanged).
- **ESLint Feature-Zone Registration:** `N/A` — no new feature folder added (`apps/web/.eslintrc.cjs` already registers `features/speaking-hub`).
- **Acceptance Gate Commands (resolved from `apps/web/AGENTS.md` & `harness/checks.tsv`):**
  - Inside `apps/web/`: `yarn check-types`, `yarn lint`, `yarn test --run`, `yarn build` (all `exit 0`)
  - Repo root: `node harness/checks/run-all.mjs --phase pre-commit` (`exit 0`, zero `[BS-1]` suppressions)

## 2. Component Diagram (PlantUML)

```plantuml
@startuml
package "apps/web" {
  component "tailwind.config.cjs + src/index.css [MODIFIED]" as Tokens
  component "app/components/speaking-shell.tsx [MODIFIED]" as Shell
  component "app/components/auth-modal.tsx [REUSED]" as AuthModal
  component "features/speaking-hub/components/speaking-hub-view.tsx [MODIFIED]" as HubView
  component "features/speaking-hub/components/topic-selector-strip.tsx [MODIFIED]" as TopicStrip
  component "features/speaking-hub/components/lesson-roadmap.tsx [MODIFIED]" as Roadmap
  component "features/speaking-hub/components/topic-summary-rail.tsx [MODIFIED]" as SummaryRail
  component "features/speaking-hub/components/streak-pill.tsx [REUSED]" as StreakPill
  component "types/openapi.generated.ts [REUSED]" as Types
}

Shell --> AuthModal
Shell --> StreakPill
Shell --> HubView
HubView --> TopicStrip
HubView --> Roadmap
HubView --> SummaryRail
TopicStrip --> Types
Roadmap --> Types
SummaryRail --> Types
Tokens ..> Shell
Tokens ..> HubView
@enduml
```

## 3. Unit Contracts & Atomic Tasks (Approve Before Coding)

### Stitch Layout Anatomy Reference (Desktop `>= 768px` & Mobile `< 768px`)
- **Desktop (`node_8559872453195631133` & `node_9421399004365725247`):**
  - Canvas `#F3F4F6` (`bg-surface-workspace`); white cards `#FFFFFF` with `shadow-soft-card`.
  - Left `<aside>` (`hidden md:flex md:sticky md:top-0 md:h-screen w-56`, solid `#FFFFFF`, `border-r border-stone-border`): brand logo + disabled collapse icon -> `"Trang chủ"` (disabled) -> `"Kỹ năng"` (`"Luyện nghe"` disabled, `"Luyện nói"` active, `"Đọc hiểu"` disabled, `"Luyện viết"` disabled + `"Mới"` pill) -> `"Thực hành"` (`"Nói chuyện Luka AI"` disabled) -> Footer (Logged-in: `"Nâng cấp"` disabled + user card with avatar, displayName, `"Chuỗi X ngày"`, logout button; Guest: `"Đăng nhập"` primary CTA + `"Chính sách bảo mật · Điều khoản"`). Groups `"Kho ký ức"` and `"Của bạn"` are removed.
  - Top `<header>` (`h-14`, solid `#FFFFFF`, `border-b border-stone-border`, no `/95` or `backdrop-blur`): left disabled searchbar; right `[VI]` + `[StreakPill]` (auth only) + `[Premium]` (disabled) + `[Đăng nhập]` (guest only; no duplicate user/logout pill in desktop header).
- **Mobile (`node_10399285475417023217`, `node_14682445135170961976`, `node_839016989882767482`):**
  - Sticky Top `<header>` (`md:hidden`, `h-14`, solid `#FFFFFF`, `border-b border-stone-border`): left `36×36` circular disabled search button; centered horizontal `/logo-light.svg` (`h-7` logged-in / `h-6` guest); right compact `"VI"` pill + `32×32` circular user avatar (logged-in, toggles lightweight account popover with displayName, streak, and `"Đăng xuất"`) or `#0F766E` `"Đăng nhập"` pill (guest).
  - Main scrollable content (`px-4 py-4`, `gap-5`): `grid-cols-3 gap-2` compact mode tabs -> `grid-cols-3 gap-2` `aspect-square p-2` CEFR cards (`A1`–`C2`) -> Topic Hero Banner -> Vertical Lesson Roadmap -> stacked Progress/Next Up cards (or Guest Preview CTA card). Zero 2-step drill-down (`mobileStep` removed).
  - Sticky Bottom `<nav>` (`md:hidden sticky bottom-0 z-20`, solid `#FFFFFF`, `border-t border-stone-border`): 3 equal-width tabs (`"Trang chủ"` disabled, `"Kỹ năng"` active `#0F766E` toggling `#skills-bottom-sheet`, `"Luka AI"` disabled).
  - `"4 Kỹ năng"` Bottom Sheet (`#skills-bottom-sheet`, `md:hidden`): backdrop `bg-ink-primary/35 backdrop-blur-[1px]`, `#FFFFFF` `rounded-t-xl` sheet with `"4 Kỹ năng"` title, `32×32` close button, and 4 skill items (`"Luyện nghe"`, `"Luyện nói"` active, `"Đọc hiểu"`, `"Luyện viết"` + `"Mới"`).

### - [x] FE-1: Add `surface-workspace` Token & `soft-card` Shadow Utility
- **Target File(s):** `apps/web/tailwind.config.cjs`, `apps/web/src/index.css`
- **Parameters / Props:** Tailwind theme extension keys `colors['surface-workspace'] = '#F3F4F6'` and `boxShadow['soft-card'] = '0 6px 24px -6px rgba(15, 23, 42, 0.06), 0 2px 6px -2px rgba(15, 23, 42, 0.04)'`.
- **Returns / UI States:** Global `body` background renders `#F3F4F6` (`bg-surface-workspace`) while preserving `warm-paper` token for any secondary surfaces that reference it.
- **Errors:** None (static CSS/Tailwind build tokens).
- **Side Effects:** Updates compiled Tailwind stylesheet across `apps/web/`.
- **Duplication Check:** `Select-String -Path apps/web/tailwind.config.cjs, apps/web/src/index.css -Pattern "surface-workspace|soft-card"` confirms neither token exists yet.
- **Performance / Concurrency Notes:** Zero runtime overhead; pure static CSS variables/classes purged by Tailwind.
- **Verification:** `yarn build` succeeds with valid Tailwind output.

### - [x] FE-2: Refactor `SpeakingShell` for Solid Desktop Chrome & Mobile Bottom Nav / `"4 Kỹ năng"` Sheet
- **Target File(s):** `apps/web/src/app/components/speaking-shell.tsx`
- **Parameters / Props:** `SpeakingShellProps` (`children: (ctx: SpeakingShellContext) => React.ReactNode`) — unchanged public signature.
- **Returns / UI States:**
  - Desktop (`>= 768px`, `md:flex`): viewport-locked sidebar (`sticky top-0 h-screen overflow-hidden`, solid `#FFFFFF`) with streamlined nav (`"Trang chủ"`, `"Kỹ năng"`, `"Thực hành"`) and auth/guest footer; solid `#FFFFFF` top header (`Search`, `"VI"`, `StreakPill` when auth, `"Premium"` disabled, `"Đăng nhập"` when guest).
  - Mobile (`< 768px`): Sticky Top Header (disabled search circle, centered logo, `"VI"` + avatar popover with `"Đăng xuất"` or `"Đăng nhập"` pill), Sticky 3-tab Bottom Nav (`"Trang chủ"`, `"Kỹ năng"`, `"Luka AI"`), and accessible `"4 Kỹ năng"` Bottom Sheet (`#skills-bottom-sheet`, closes on backdrop click, `X` button, active skill click, or `Escape` key).
  - Preserves existing `AuthModal` and `StreakPill` loading/error states.
- **Errors:** Logout mutation and streak fetch errors remain handled by existing hooks (`useLogout`, `useLearnerStreak`).
- **Side Effects:** Local UI state `skillsSheetOpen` and `mobileAccountOpen` (replaces removed `mobileMenuOpen`); `Escape` keydown listener cleaned up on unmount when sheet/popover is open.
- **Duplication Check:** `Get-ChildItem apps/web/src/app/components` confirms `speaking-shell.tsx` is the single speaking shell component; no separate mobile nav/sheet component exists to duplicate.
- **Performance / Concurrency Notes:** Lightweight boolean states with conditional rendering of the bottom sheet overlay and account popover; zero extra network requests; `md:sticky` avoids JS scroll listeners.
- **Verification:** `yarn check-types`, `yarn lint`, and updated `speaking-shell.test.tsx`.

### - [x] FE-3: Align `SpeakingHubView`, `TopicSelectorStrip`, `LessonRoadmap`, & `TopicSummaryRail` to Single-Page Responsive & `#F3F4F6` Surface
- **Target File(s):** `apps/web/src/features/speaking-hub/components/speaking-hub-view.tsx`, `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx`, `apps/web/src/features/speaking-hub/components/lesson-roadmap.tsx`, `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx`
- **Parameters / Props:** Unchanged exported prop interfaces (`SpeakingHubViewProps`, `TopicSelectorStripProps`, `LessonRoadmapProps`, `TopicSummaryRailProps`).
- **Returns / UI States:**
  - `SpeakingHubView`: removes `mobileStep` state, legacy mobile guest banner, and `"Quay lại chủ đề"` button; renders a single combined scrollable flow across all viewports while preserving Populated, Empty, Loading skeleton, and Error + Retry states.
  - `TopicSelectorStrip`: `grid-cols-3 gap-2 md:gap-3` mode tabs (vertical compact icon+title on `< md`, full horizontal card on `>= md`); `grid-cols-3 gap-2 md:gap-2.5 lg:grid-cols-7` (or `lg:grid-cols-6`) CEFR grid with `aspect-square p-2 md:aspect-auto md:p-3` and `shadow-soft-card` on inactive white cards; matching responsive skeleton grid.
  - `LessonRoadmap` & `TopicSummaryRail`: timeline dot rings updated from `ring-warm-paper` to `ring-surface-workspace`; `shadow-soft-card` applied to white `#FFFFFF` cards; mobile-friendly `p-4 md:p-5` card padding.
- **Errors:** Preserves existing error alert banners, retry actions, locked-lesson inline hints, and guest auth modal redirects.
- **Side Effects:** Keeps existing `localStorage` (`dailyspeak:speaking-hub:selected-topic-slug`) persistence and background roadmap prefetching untouched.
- **Duplication Check:** `Get-ChildItem apps/web/src/features/speaking-hub/components` confirms all 4 files are the sole speaking-hub UI components; no new duplicate wrappers needed.
- **Performance / Concurrency Notes:** Removing `mobileStep` simplifies render state and eliminates unnecessary re-renders when switching topics; pure CSS Tailwind responsive classes handle all viewport transitions with zero JS resize observers.
- **Verification:** `yarn check-types`, `yarn lint`, `yarn test --run`, and `yarn build`.

### - [x] FE-4: Update Unit Tests & Run Full Verification Gate
- **Target File(s):** `apps/web/src/app/components/__tests__/speaking-shell.test.tsx`, `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx`
- **Parameters / Props:** Vitest + React Testing Library + MSW test suites.
- **Returns / UI States:** Verifies streamlined sidebar items (`"Trang chủ"` present, `"Kho ký ức"` / `"Của bạn"` absent), solid header (`bg-surface-card`, `"VI"`, no duplicate desktop logout button), mobile Bottom Nav + `"4 Kỹ năng"` Bottom Sheet open/close, mobile avatar logout popover, and single-page `SpeakingHubView` (no `"Quay lại chủ đề"` button).
- **Errors:** Fails build/CI if any assertion regresses.
- **Side Effects:** Test-only; zero production runtime impact.
- **Duplication Check:** Reuses existing `renderSpeakingShell` and `renderSpeakingHub` test helpers in place (0 new test files).
- **Performance / Concurrency Notes:** Keeps `MemoryRouter` + isolated `QueryClient` per test (per `apps/web/AGENTS.md` §5).
- **Verification:** `yarn check-types`, `yarn lint`, `yarn test --run`, `yarn build`, and `node harness/checks/run-all.mjs --phase pre-commit` all exit `0`.

## 4. Affected Files & File Budget (Granularity Gate)

- **Anchor Module Comparison:** Planned **0 new files** (8 modified files) vs. anchor plan `docs/plans/20261230-0840-001-speaking-hub-ui-align-fe.md` (0 new files, 7 modified files) — strictly minimal granularity, zero unnecessary abstractions.

| Action | File Path | Justification |
| :--- | :--- | :--- |
| MODIFIED | `apps/web/tailwind.config.cjs` | Add `surface-workspace` (`#F3F4F6`) color and `soft-card` box-shadow token |
| MODIFIED | `apps/web/src/index.css` | Set base `body` background to `bg-surface-workspace` |
| MODIFIED | `apps/web/src/app/components/speaking-shell.tsx` | Align desktop sidebar/header to solid `#FFFFFF` + Stitch nav, add mobile header, sticky bottom nav, `"4 Kỹ năng"` bottom sheet, and mobile avatar popover |
| MODIFIED | `apps/web/src/features/speaking-hub/components/speaking-hub-view.tsx` | Remove legacy 2-step mobile drill-down (`mobileStep`) in favor of single scrollable responsive layout |
| MODIFIED | `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` | Responsive 3-col compact mode tabs and `3×2` square (`aspect-square`) CEFR cards on `< md` + `shadow-soft-card` |
| MODIFIED | `apps/web/src/features/speaking-hub/components/lesson-roadmap.tsx` | Switch timeline dot ring to `ring-surface-workspace`, add `shadow-soft-card` on white cards, refine mobile padding |
| MODIFIED | `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx` | Add `shadow-soft-card` on white cards and refine mobile padding |
| MODIFIED | `apps/web/src/app/components/__tests__/speaking-shell.test.tsx` | Assert streamlined sidebar, solid header (`VI`), mobile bottom nav, `"4 Kỹ năng"` bottom sheet, and mobile logout popover |
| MODIFIED | `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` | Assert single-page layout (no `"Quay lại chủ đề"` drill-down button) alongside existing guest/auth/prefetch tests |

- **Not Changing:** `apps/web/src/app/components/auth-modal.tsx`, `apps/web/src/features/auth/*`, `apps/web/src/features/speaking-hub/api/*`, `apps/web/src/features/speaking-hub/components/streak-pill.tsx`, `apps/web/src/testing/mocks/*`, `apps/web/src/types/openapi.generated.ts`, `contracts/openapi.yaml`, `services/api/*`.

## 5. Codebase Context & Reuse Anchors

- `apps/web/src/app/components/speaking-shell.tsx` — Existing 3-tier viewport-locked sidebar (`sticky top-0 h-screen overflow-hidden`) and `AuthModal` composition pattern.
- `apps/web/src/features/speaking-hub/components/speaking-hub-view.tsx` — Existing `localStorage` topic selection + background prefetch + guest/auth dual query wiring.
- `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` — Existing `SHOWCASE_CARDS` (`B1`–`C2`) and `isLearnerTopic` type guard.
- `apps/web/src/app/components/__tests__/speaking-shell.test.tsx` — Existing `MemoryRouter` + `QueryClientProvider` + `createUser` / `loginAsUser` test harness.
- `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` — Existing 6-region guest preview, prefetch count, stale slug fallback, and sequential unlock tests.

## 6. UI States & Test / Edge-Case Data Matrix

- **Populated / Empty / Loading:** All existing skeletons, empty curriculum placeholder, and populated desktop/mobile layouts preserved; `TopicSelectorStrip` loading skeleton mirrors `grid-cols-3 lg:grid-cols-7`.
- **Error & Validation Mapping:** Preserves topic list error banner + retry, roadmap error banner + retry, locked-lesson inline hint, and guest modal auth flow.

| Scenario | Mock / Input Payload | Expected UI / Assertion |
| :--- | :--- | :--- |
| Desktop Guest & Auth Shell | Unauthenticated & authenticated `createUser` | Sidebar has `"Trang chủ"` (disabled), `"Kỹ năng"`, `"Thực hành"`; no `"Kho ký ức"` / `"Của bạn"`; header is solid `#FFFFFF` with `"VI"` and no duplicate desktop logout button |
| Mobile `"4 Kỹ năng"` Bottom Sheet | Click `"Kỹ năng"` tab in bottom nav | `#skills-bottom-sheet` opens showing 4 skills (`"Luyện nói"` active, others disabled); closes via close button or `Escape` |
| Mobile Authenticated Logout | Authenticated user clicks mobile header avatar | Account popover opens displaying user name and `"Đăng xuất"` button |
| Mobile Single-Page Hub | Unauthenticated & authenticated `SpeakingHubView` | Both topic grid and lesson roadmap render in one scrollable view without `"Quay lại chủ đề"` button |
| Error (`500` topics fetch) | MSW `500` on `/speaking/me/topics` | Recoverable inline error banner with `"Thử lại"` button |

## 7. Architectural Decisions

- **Decision:** Breakpoint for Desktop Sidebar vs. Mobile Shell — **`md` (`768px`) `(Recommended)`** vs. `lg` (`1024px`).
  - *Pros:* Matches Stitch Desktop (`md:flex`) and Mobile (`< 768px`) specs 1:1, avoids cramped tablet bottom-nav bars.
  - *Cons:* Tablets at `768px–1023px` show the `224px` sidebar alongside the 1-column stacked roadmap/rail (`lg:grid-cols-12`).
  - *Reversibility:* High (single Tailwind breakpoint prefix change in `speaking-shell.tsx`).

## 8. Revision History

| Revision | Date | Summary of Human Feedback & Changes |
| :--- | :--- | :--- |
| 1 | `2026-12-31` | Initial draft created by `np-plan` following `/grill-me` decisions (`#F3F4F6` surface, streamlined sidebar/header, `md` breakpoint, mobile bottom nav + `"4 Kỹ năng"` sheet). |
