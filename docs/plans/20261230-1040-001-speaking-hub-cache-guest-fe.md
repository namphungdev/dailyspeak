---
feature: 001-speaking-hub
task_type: frontend
sop_step: step-4
status: completed
revision: 1
effort_budget: medium
baseline_commit: "abe04dfbb0c5a3837b5d9fb33c869cb5166b91d5"
---

# Implementation Plan: Speaking Hub Cache, Zero-URL-Mutation, Filter Removal & Guest UI Delta (`001-speaking-hub`) (Step 4 — Frontend)

- **Feature Spec:** `docs/specs/001-speaking-hub/spec.md` (`v1.2`)
- **Visual Contract:** Approved Stitch Screens (`stitch_project_id: projects/8363484811479868116`, `stitch_screen_ids`: `node_8559872453195631133` Speaking Hub, `node_13842531399325448236` Login Modal, `node_1877210245208210542` Register Modal) + `docs/specs/_shared/DESIGN.md`
- **Canonical API Contract:** `contracts/openapi.yaml` (`apps/web/src/types/openapi.generated.ts`)
- **Created:** `2026-12-30 10:40`
- **Rollback Checkpoint (Stamped at Step 6):** `TBD (Git Commit Hash / Tag: checkpoint/001-speaking-hub-v1.0)`

## 1. Business Summary & Acceptance Gate

- **Summary:** Apply a focused, non-destructive Delta refinement on top of the existing Stitch-aligned `001-speaking-hub` Frontend (`0` new files, `13` modified files). Removes the unapproved `"Tất cả / A1 / A2"` CEFR filter pills (matching Stitch `node_8559872453195631133` and `spec.md` `v1.2`), introduces TanStack Query v5 `publicScope`/`learnerScope` caching + background roadmap prefetching (`0ms` topic switching with zero skeleton flash), keeps the browser URL strictly `/speaking` (zero slug/query mutation) with `localStorage` persistence for `selectedTopicSlug`, implements the complete 6-region Guest UI (including New-Learner Preview roadmap and 2-card Guest rail), and wires `registerSessionExpiredHandler` + logout `removeQueries(learnerScope)` to isolate session caches cleanly.
- **Shared Tokens & Primitives Reused:** All existing `DESIGN.md` tokens, Stitch-aligned layouts (`speaking-shell.tsx`, `topic-selector-strip.tsx`, `lesson-roadmap.tsx`, `topic-summary-rail.tsx`, `auth-modal.tsx`), `lib/react-query.ts`, and `types/openapi.generated.ts` (zero new files or duplicate DTOs).
- **Acceptance Gate Commands (resolved from `apps/web/AGENTS.md` & `harness/checks.tsv`):**
  - Inside `apps/web/`: `yarn check-types`, `yarn lint`, `yarn test --run`, `yarn build` (all `exit 0`)
  - Repo root: `node harness/checks/run-all.mjs --phase pre-commit` (`exit 0`, zero `[BS-1]` suppressions)
  - Visual Parity Self-Check (Step 4.5): Playwright screenshot verification of both **Authenticated** and **Guest** `/speaking` views against `.work/001-speaking-hub/ref-node_8559872453195631133.png`.

## 2. Component Diagram (PlantUML)

```plantuml
@startuml
package "apps/web/src" {
  component "app/provider.tsx [MODIFIED]" as Provider
  component "app/components/speaking-shell.tsx [MODIFIED]" as Shell
  component "app/routes/speaking/hub.tsx [MODIFIED]" as HubRoute
  component "features/speaking-hub/components/speaking-hub-view.tsx [MODIFIED]" as HubView
  component "features/speaking-hub/components/topic-selector-strip.tsx [MODIFIED]" as TopicStrip
  component "features/speaking-hub/components/lesson-roadmap.tsx [MODIFIED]" as Roadmap
  component "features/speaking-hub/components/topic-summary-rail.tsx [MODIFIED]" as SummaryRail
  component "features/speaking-hub/api/get-public-topics.ts [MODIFIED]\nget-learner-topics.ts [MODIFIED]\nget-learner-streak.ts [MODIFIED]" as SpeakingApi
  component "lib/api-client.ts [MODIFIED]" as ApiClient
  component "lib/react-query.ts [REUSED]" as ReactQueryLib
  component "types/openapi.generated.ts [REUSED]" as Types
}

note right of HubView
  Delta Scope (0 NEW, 13 MODIFIED):
  - Stitch UI anatomy preserved 100%
  - No CEFR filter pills; URL stays /speaking
  - localStorage persists selectedTopicSlug
end note

Provider --> ApiClient
Provider --> SpeakingApi
HubRoute --> Shell
HubRoute --> HubView
Shell --> SpeakingApi
HubView --> TopicStrip
HubView --> Roadmap
HubView --> SummaryRail
HubView --> SpeakingApi
SpeakingApi --> ApiClient
SpeakingApi --> ReactQueryLib
SpeakingApi --> Types
@enduml
```

### 2.1 Technical Architecture: Caching, Prefetching, State & Concurrency

#### A. TanStack Query v5 Cache & Background Prefetch Specification
Global defaults in `apps/web/src/lib/react-query.ts` (`staleTime: 60_000`, `refetchOnWindowFocus: false`, `retry: false`) are overridden per query using reusable `queryOptions(...)` builders and strict `publicScope` / `learnerScope` isolation:

```ts
export const speakingHubKeys = {
  all: ['speaking-hub'] as const,
  publicScope: () => [...speakingHubKeys.all, 'public'] as const,
  publicTopics: (params: { targetLang: string; nativeLang: string; track: SpeakingTrack }) =>
    [...speakingHubKeys.publicScope(), 'topics', params] as const,
  publicTopicDetail: (topicSlug: string) =>
    [...speakingHubKeys.publicScope(), 'topic', topicSlug] as const,
  learnerScope: () => [...speakingHubKeys.all, 'learner'] as const,
  learnerTopics: (params: { targetLang: string; nativeLang: string; track: SpeakingTrack }) =>
    [...speakingHubKeys.learnerScope(), 'topics', params] as const,
  learnerRoadmap: (topicSlug: string) =>
    [...speakingHubKeys.learnerScope(), 'roadmap', topicSlug] as const,
  learnerStreak: (timezone: string) =>
    [...speakingHubKeys.learnerScope(), 'streak', timezone] as const,
};
```

| Query Key | `staleTime` | `gcTime` | `refetchOnWindowFocus` | `refetchOnMount` | `placeholderData` | Rationale |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `publicTopics` | `10 min` | `30 min` | `false` | `false` | `keepPreviousData` | Static preset catalog loaded once |
| `publicTopicDetail` | `10 min` | `30 min` | `false` | `false` | `keepPreviousData` | Prefetched in background; 0ms inner-data swap |
| `learnerTopics` | `5 min` | `15 min` | `true` | `true` | `keepPreviousData` | Refreshes when returning from `005-ai-conversation` |
| `learnerRoadmap` | `5 min` | `15 min` | `true` | `true` | `keepPreviousData` | Prefetched in background; 0ms inner-data swap without skeleton flash |
| `learnerStreak` | `2 min` | `15 min` | `true` | `true` | `keepPreviousData` | Reflects same-day completions promptly |

- **Background Prefetching (`usePrefetchTopicRoadmaps`):** Once `publicTopics` (guest) or `learnerTopics` (authenticated) resolves, a `useEffect` iterates over up to `MAX_PREFETCH_TOPICS = 5` non-active topics and invokes `queryClient.prefetchQuery(...)` using `getPublicTopicDetailQueryOptions` / `getLearnerTopicRoadmapQueryOptions`. TanStack Query deduplicates in-flight/cached entries automatically, guaranteeing **0ms instant inner-data swap** with zero skeleton flash when clicking between Topic 1, Topic 2, and Topic 3.

#### B. Cache Invalidation & Session Transition Matrix

| Event / Transition | Cache Action (`QueryClient`) | Token / Storage Action | UI Outcome |
| :--- | :--- | :--- | :--- |
| **Guest -> Login / Register Success** | `invalidateQueries({ queryKey: speakingHubKeys.learnerScope() })` + update auth user cache | Store `access_token` & `refresh_token` | `AuthModal` closes; `/speaking` hydrates progress, streak, and prefetches learner roadmaps in place |
| **Authenticated -> Logout** | `removeQueries({ queryKey: speakingHubKeys.learnerScope() })` | Clear `access_token` & `refresh_token` | Zero cross-user leakage; UI falls back immediately to cached `publicScope` catalog |
| **`401` Refresh Failure on `/speaking`** | `registerSessionExpiredHandler` clears auth user + `removeQueries({ queryKey: speakingHubKeys.learnerScope() })` | Clear `access_token` & `refresh_token` | Silent fallback to Guest Preview (zero error toast, zero redirect) |
| **Return from `005-ai-conversation`** | `refetchOnWindowFocus: true` (plus `005` invalidating `learnerScope()`) | Keep tokens | Newly completed lesson, unlocked next lesson, and updated streak render automatically |

#### C. Client State & Zero-URL-Mutation Architecture
- **Persistent UI State (`localStorage`):** Key `dailyspeak:speaking-hub:selected-topic-slug` accessed via safe `try/catch` helpers. Clicking Topic cards **NEVER** mutates `window.location.pathname` or `window.location.search` (URL remains strictly `/speaking`). On reload, validates stored slug against loaded `topics`; if missing or stale, auto-selects `topics[0].slug` (AC-7).
- **Removed State:** `selectedLevel` and `useSearchParams` topic/level logic are completely removed (`topic-selector-strip.tsx` renders the Stitch 6-column grid directly without `"Tất cả / A1 / A2"` filter pills).

#### D. `401` Session-Expired Callback (`api-client.ts`)
- Add `registerSessionExpiredHandler(handler: () => void): () => void` in `api-client.ts`.
- When single-flight `refreshAccessToken()` fails (or no `refresh_token` exists), `clearStoredTokens()` runs and invokes the registered handler, which in `AppProvider` clears the `useUser` query cache (`queryClient.setQueryData(['authenticated-user'], null)` / `invalidateQueries`) and calls `queryClient.removeQueries({ queryKey: speakingHubKeys.learnerScope() })`.

### 2.2 Guest vs. Authenticated UI Contract Matrix

| UI Region | Authenticated Learner View | Guest Preview View (`isAuthenticated = false`) |
| :--- | :--- | :--- |
| **Top Header Bar (`SpeakingShell`)** | `[Search (disabled)]` `[EN -> VI]` `[StreakPill]` `[Premium (disabled)]` `[User Avatar/Menu]` | Hides `StreakPill` & User Menu; shows `[Search (disabled)]` `[EN -> VI]` `[Premium (disabled)]` + primary `#0F766E` `"Đăng nhập"` (`openAuthModal('login')`) |
| **Left Sidebar Footer (`SpeakingShell`)** | User card (`initials`, `displayName`, `"Chuỗi X ngày"`) + `"Đăng xuất"` | Compact Guest block (`"Khách"` + `"Đăng nhập"` button calling `openAuthModal('login')`) |
| **Topic Selector Grid (`TopicSelectorStrip`)** | CEFR badge + title + `completedLessons / totalLessons` + progress bar (`A1`–`C2` showcase) | Hides progress bar; displays total lesson count badge (`"{totalLessons} bài"`, `font-mono tabular-nums`); cards remain clickable for 0ms prefetched read-only preview (URL stays `/speaking`) |
| **Vertical Lesson Roadmap (`LessonRoadmap`)** | Server-derived `Completed` / `Current` / `Locked` states + `"Hoàn thành chặng"` milestone | **New-Learner Preview:** Lesson 1 (`index === 0`) highlighted with active border + primary `#0F766E` `"Bắt đầu"` CTA; Lessons 2..N (`index > 0`) softly dimmed/locked preview (`bg-surface-low`, lock icon + `"Đã khoá"` badge, muted `"Chuyển đến bài này →"`); `"Hoàn thành chặng"` in neutral preview state. Clicking **any** lesson card or CTA calls `onRequireAuth('login')` (zero route change, no locked-lesson warning) |
| **Right Summary Rail (`TopicSummaryRail`)** | 4-col Topic Progress card + `Next Up` / `Topic Completed` card | Preserves 12-col desktop split (`8` cols roadmap + `4` cols rail) with: (1) **Topic Overview Card** (CEFR badge, `"EN -> VI"`, `"{totalLessons} bài học"`, `topic.descriptionNative`) and (2) **Guest Onboarding CTA Card** (`"Đăng nhập để lưu tiến độ & giữ chuỗi"`, primary `"Đăng nhập"` -> `onRequireAuth('login')`, secondary `"Tạo tài khoản"` -> `onRequireAuth('register')`) |
| **Mobile (`< 768px`) 2-Step Flow** | Step 1: Streak + topic cards; Step 2: `"Quay lại chủ đề"` + progress + roadmap | Step 1: Compact Guest banner + topic cards (`"{totalLessons} bài"`); Step 2: `"Quay lại chủ đề"` + compact Guest Overview/CTA + New-Learner Preview roadmap |

## 3. Unit Contracts & Atomic Tasks (Approve Before Coding)

### - [x] FE-DELTA-1: TanStack Query Cache, `publicScope`/`learnerScope` Keys & Background Prefetching
- **Target File(s):** `apps/web/src/features/speaking-hub/api/get-public-topics.ts`, `apps/web/src/features/speaking-hub/api/get-learner-topics.ts`, `apps/web/src/features/speaking-hub/api/get-learner-streak.ts`
- **Parameters / Props:**
  - `speakingHubKeys` with `publicScope()` and `learnerScope()` separation.
  - `SpeakingTopicQueryParams = { targetLang?: string; nativeLang?: string; track?: SpeakingTrack }` (no `level` parameter — loads full `Lessons`-track catalog once).
  - Exported builders: `getPublicTopicsQueryOptions`, `getPublicTopicDetailQueryOptions`, `getLearnerTopicsQueryOptions`, `getLearnerTopicRoadmapQueryOptions`.
  - Exported hook: `usePrefetchTopicRoadmaps({ topicSlugs: string[]; activeTopicSlug: string | null; isAuthenticated: boolean })`.
- **Returns / UI States:** Typed TanStack Query v5 hooks using `placeholderData: keepPreviousData` and Section 2.1.A `staleTime`/`gcTime`/`refetchOnWindowFocus` settings.
- **Errors:** Exposes Axios/contract errors cleanly to callers.
- **Side Effects:** Prefetches up to `MAX_PREFETCH_TOPICS = 5` non-active topic roadmaps in background once topics load.
- **Duplication Check:** Inspected `get-public-topics.ts`, `get-learner-topics.ts`, `get-learner-streak.ts` — confirmed single location for all Speaking Hub queries; no sibling hooks exist.
- **Performance / Concurrency Notes:** Sharing `queryOptions` between hooks and `prefetchQuery` prevents key drift; TanStack Query deduplicates concurrent prefetch requests; `MAX_PREFETCH_TOPICS = 5` bounds Phase 2 growth.
- **Verification:** `yarn check-types && yarn lint` + request-counter assertions in `speaking-hub-view.test.tsx`.

### - [x] FE-DELTA-2: Remove CEFR Filter Pills, Zero-URL-Mutation `/speaking` & `localStorage` Persistence
- **Target File(s):** `apps/web/src/features/speaking-hub/components/speaking-hub-view.tsx`, `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx`
- **Parameters / Props:**
  - `SpeakingHubViewProps`: `{ isAuthenticated: boolean; onRequireAuth: (mode?: 'login' | 'register') => void; onNavigateToLesson: (lessonSlug: string) => void }`.
  - `TopicSelectorStripProps`: `{ topics, selectedSlug, isAuthenticated, isLoading?, onSelectTopic }` (drops `selectedLevel`, `onSelectLevel`, `onResetFilter`).
- **Returns / UI States:**
  - Removes `"Tất cả / A1 / A2"` filter buttons and filtered-empty state; renders the clean Stitch 6-column topic + `B1`–`C2` showcase grid directly under `"CHỌN CHỦ ĐỀ ĐỂ LUYỆN"` (keeping `lg:grid-cols-7` when rendering `3` live topics + `4` showcase cards = `7` cards so all cards stay on a single row without orphan wrapping).
  - Removes `useSearchParams`; persists `selectedTopicSlug` in `localStorage` (`dailyspeak:speaking-hub:selected-topic-slug`) via safe `try/catch` helpers (URL stays `/speaking`).
  - Calls `usePrefetchTopicRoadmaps` so switching topics swaps inner roadmap/summary data in `0ms` with zero skeleton flash (`isInitialLoading` skeleton only on initial load, never on cached topic switch).
  - Guest topic cards hide the progress bar and display `"{totalLessons} bài"`.
- **Errors:** Recovers gracefully from stale/invalid `localStorage` slug by falling back to `topics[0].slug`; preserves inline error + `"Thử lại"` banner.
- **Side Effects:** Reads/writes `dailyspeak:speaking-hub:selected-topic-slug` in `localStorage`.
- **Duplication Check:** Inspected `speaking-hub-view.tsx` and `topic-selector-strip.tsx` — confirmed no other components manage topic selection or CEFR filters.
- **Performance / Concurrency Notes:** Zero URL churn prevents router re-evaluations; `keepPreviousData` + prefetched cache eliminates skeleton flicker on topic switches.
- **Verification:** `speaking-hub-view.test.tsx` asserting clean `/speaking` URL, `0` duplicate fetches on topic switch, `localStorage` reload restoration, and hidden progress bar in Guest topic cards.

### - [x] FE-DELTA-3: 6-Region Guest UI Alignment & Logout Cache Isolation
- **Target File(s):** `apps/web/src/features/speaking-hub/components/lesson-roadmap.tsx`, `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx`, `apps/web/src/app/components/speaking-shell.tsx`, `apps/web/src/app/routes/speaking/hub.tsx`
- **Parameters / Props:** Update `onRequireAuth` in `LessonRoadmapProps` and `TopicSummaryRailProps` to `(mode?: 'login' | 'register') => void`.
- **Returns / UI States:**
  - `LessonRoadmap`: In Guest mode, Lesson 1 (`index === 0`) renders highlighted (`border-2 border-teal-brand` + `"Bắt đầu"`), Lessons 2..N (`index > 0`) render softly dimmed (`bg-surface-low`, lock icon + `"Đã khoá"`, muted `"Chuyển đến bài này →"`), and clicking **any** lesson calls `onRequireAuth('login')` without showing a locked-lesson warning.
  - `TopicSummaryRail`: In Guest mode, renders **Topic Overview Card** (CEFR, `EN → VI`, `"{totalLessons} bài học"`, `topic.descriptionNative`) + **Guest Onboarding CTA Card** (`"Đăng nhập để lưu tiến độ & giữ chuỗi"`, `"Đăng nhập"` -> `onRequireAuth('login')`, `"Tạo tài khoản"` -> `onRequireAuth('register')`).
  - `SpeakingShell`: Sidebar footer displays `"Khách"` + `"Đăng nhập"` when unauthenticated; logout calls `queryClient.removeQueries({ queryKey: speakingHubKeys.learnerScope() })` (instead of invalidating `all`).
  - `SpeakingHubRoute`: Passes `(mode = 'login') => openAuthModal(mode)` to `SpeakingHubView`.
- **Errors:** Preserves existing error/retry banners and `AuthModal` error display.
- **Side Effects:** Opens `AuthModal` in requested mode (`login` or `register`); clears `learnerScope` cache on logout.
- **Duplication Check:** Inspected `lesson-roadmap.tsx`, `topic-summary-rail.tsx`, `speaking-shell.tsx`, and `hub.tsx` — confirmed no duplicate rail/roadmap/shell files exist.
- **Performance / Concurrency Notes:** Pure conditional rendering over already-fetched `topic`/`lessons`; `removeQueries(learnerScope)` leaves `publicScope` cache warm for instant Guest fallback.
- **Verification:** `speaking-hub-view.test.tsx` asserting New-Learner Preview roadmap, 2-card Guest rail, `"Tạo tài khoản"` opening register tab, and `learnerScope` removal on logout.

### - [x] FE-DELTA-4: `401` Session-Expired Cache Reset & Updated Unit/Component Tests
- **Target File(s):** `apps/web/src/lib/api-client.ts`, `apps/web/src/app/provider.tsx`, `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx`, `apps/web/src/lib/__tests__/api-client.test.ts`
- **Parameters / Props:** `registerSessionExpiredHandler(handler: () => void): () => void` in `api-client.ts`.
- **Returns / UI States:** On `401` refresh failure, `api-client.ts` invokes the registered handler; `AppProvider` registers a handler that clears the `react-query-auth` user query (`queryClient.setQueryData(['authenticated-user'], null)`) and calls `queryClient.removeQueries({ queryKey: speakingHubKeys.learnerScope() })`, transitioning `/speaking` to Guest Preview cleanly.
- **Errors:** Silent rejection on `/speaking` (zero toast, zero redirect); preserves `/app` redirect to `/auth/login`.
- **Side Effects:** Clears `access_token`, `refresh_token`, auth user query, and `learnerScope` cache on session expiry.
- **Duplication Check:** Inspected `api-client.ts` and `provider.tsx` — no existing session-expiry callback exists.
- **Performance / Concurrency Notes:** Cleanup function returned by `registerSessionExpiredHandler` unregisters cleanly on `AppProvider` unmount in tests.
- **Verification:** `yarn check-types && yarn lint && yarn test --run && yarn build`, `node harness/checks/run-all.mjs --phase pre-commit`, and Step 4.5 Playwright visual parity check for Authenticated & Guest views.

## 4. Affected Files & File Budget (Granularity Gate)

- **Anchor Comparison:** `0` new files and `13` modified files vs. `17` new files in the superseded baseline plan (`20261229-2338-001-speaking-hub-fe.md`). Strictly targeted at the 6 identified gaps while preserving all Stitch UI work.

| Action | File Path | Justification |
| :--- | :--- | :--- |
| MODIFIED | `apps/web/src/features/speaking-hub/api/get-public-topics.ts` | Add `publicScope` keys, `queryOptions` builders, `keepPreviousData`, `usePrefetchTopicRoadmaps`, drop `level` |
| MODIFIED | `apps/web/src/features/speaking-hub/api/get-learner-topics.ts` | Add `learnerScope` keys, `queryOptions` builders, `staleTime: 5m`, `keepPreviousData`, drop `level` |
| MODIFIED | `apps/web/src/features/speaking-hub/api/get-learner-streak.ts` | Align to `learnerScope` key, `staleTime: 2m`, `gcTime: 15m` |
| MODIFIED | `apps/web/src/features/speaking-hub/components/speaking-hub-view.tsx` | Remove CEFR filter state & `useSearchParams`; add `localStorage` persistence & background prefetching |
| MODIFIED | `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` | Remove `"Tất cả / A1 / A2"` filter pills; hide progress bar in Guest mode (`"{totalLessons} bài"`) |
| MODIFIED | `apps/web/src/features/speaking-hub/components/lesson-roadmap.tsx` | Render Guest New-Learner Preview (Lesson 1 `"Bắt đầu"`, Lessons 2..N dimmed `"Đã khoá"` preview) |
| MODIFIED | `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx` | Render 2-card Guest rail (Topic Overview + Guest CTA with `"Đăng nhập"` & `"Tạo tài khoản"`) |
| MODIFIED | `apps/web/src/app/components/speaking-shell.tsx` | Add `"Khách"` label in Guest sidebar footer; call `removeQueries(learnerScope)` on logout |
| MODIFIED | `apps/web/src/app/routes/speaking/hub.tsx` | Forward `(mode?: 'login' | 'register')` from `SpeakingHubView` to `openAuthModal(mode)` |
| MODIFIED | `apps/web/src/lib/api-client.ts` | Add `registerSessionExpiredHandler` invoked when `401` refresh fails |
| MODIFIED | `apps/web/src/app/provider.tsx` | Wire `registerSessionExpiredHandler` to clear auth user + `removeQueries(learnerScope)` |
| MODIFIED | `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` | Replace obsolete CEFR filter tests with cache/prefetch, clean URL, `localStorage`, and 6-region Guest tests |
| MODIFIED | `apps/web/src/lib/__tests__/api-client.test.ts` | Assert `registerSessionExpiredHandler` fires on `401` refresh failure on `/speaking` |

- **Not Changing:**
  - `contracts/openapi.yaml`, `apps/web/src/types/openapi.generated.ts`, `services/api/**`, `harness/**`
  - `apps/web/src/app/components/auth-modal.tsx`, `apps/web/src/features/auth/**`, `apps/web/src/features/speaking-hub/components/streak-pill.tsx`
  - `apps/web/src/app/router.tsx`, `apps/web/src/config/paths.ts`, `apps/web/.eslintrc.cjs`, `apps/web/src/testing/mocks/**`

## 5. Codebase Context & Reuse Anchors

- `apps/web/src/lib/react-query.ts` — Global defaults (`staleTime: 60_000`, `refetchOnWindowFocus: false`, `retry: false`) overridden per query in `features/speaking-hub/api/*`.
- `apps/web/src/lib/api-client.ts` — Already implements `refreshPromise` single-flight `POST /auth/refresh` + silent `/speaking` rejection; only needs `registerSessionExpiredHandler`.
- `apps/web/src/app/components/speaking-shell.tsx` — Already implements Stitch 4-group sidebar, header, `AuthModal`, and `StreakPill`.
- `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx`, `lesson-roadmap.tsx`, `topic-summary-rail.tsx` — Already aligned to Stitch `node_8559872453195631133` visual tokens/anatomy.
- `apps/web/src/testing/setup-tests.ts` — Uses `onUnhandledRequest: 'error'` and `vi.mock('zustand')`.

## 6. UI States & Test / Edge-Case Data Matrix

| Scenario | Mock / Input Payload | Expected UI / Assertion |
| :--- | :--- | :--- |
| Guest 6-Region UI (AC-1, AC-2, AC-3) | Unauthenticated `GET /speaking/topics` + `/speaking/topics/:slug` | Header shows `"Đăng nhập"`; Sidebar footer shows `"Khách · Đăng nhập"`; Topic cards show `"{totalLessons} bài"` without progress bar; Roadmap shows Lesson 1 `"Bắt đầu"` & Lessons 2..6 dimmed `"Đã khoá"` preview; Rail shows Topic Overview + Guest CTA (`"Đăng nhập"` -> `login`, `"Tạo tài khoản"` -> `register`); clicking any lesson opens `AuthModal` in `login` mode without changing URL |
| Cached Topic Switch & Reload (AC-6, AC-7) | Click Topic 1 -> Topic 2 -> Topic 1; reload `/speaking` | URL remains `/speaking`; **0 duplicate fetches** for prefetched topics; zero skeleton flash; reload restores `selectedTopicSlug` from `localStorage` (stale key falls back to `topics[0]`) |
| Logout & `401` Expiry Isolation | Logout or expired refresh token on `/speaking` | `learnerScope` cache removed; `onSessionExpired` fires; UI falls back cleanly to Guest Preview with zero toast/redirect |
| Sequential Unlock & Streak (AC-8..AC-15) | Authenticated `Completed`/`Current`/`Locked` & Streak states | Existing assertions preserved 100% |

## 7. Architectural Decisions (Optional — Include Only If Applicable)

- **Decision 1 — Remove CEFR Filter Pills to Match Stitch & `spec.md` `v1.2`:** Drop `"Tất cả / A1 / A2"` filter bar `(Recommended, High reversibility)` vs. keeping unapproved UI controls not present in Stitch `node_8559872453195631133`.
- **Decision 2 — Focused Delta Plan vs. Re-running Full Baseline Plan:** Execute `0` new files / `13` targeted edits `(Recommended, High reversibility)` to preserve all verified Stitch UI alignment work.

## 8. Revision History

| Revision | Date | Summary of Human Feedback & Changes |
| :--- | :--- | :--- |
| 1 | `2026-12-30` | Initial Delta Plan covering spec-aligned CEFR filter removal, TanStack Query v5 cache/prefetch, zero-URL-mutation `/speaking` + `localStorage`, 6-region Guest UI, and session-expired cache reset. |
