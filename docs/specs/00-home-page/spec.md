---
feature: 00-home-page
version: "1.0"
last_updated: "2027-01-01"
status: active
stitch_project_id: "projects/8363484811479868116"
stitch_screen_ids:
  - "node_16633350072433784156" # "Trang chủ — DailySpeak" (Home — Desktop)
  - "node_13133954266979967598" # "Trang chủ (Mobile) — DailySpeak" (Home — Mobile)
---

# Feature Specification: Home Dashboard (`00-home-page`)

## 1. Overview & Scope
- **Feature Type:** Full-Stack UI
- **Objective:** Provide the dedicated Home dashboard at `/` (replacing the temporary `/` -> `/speaking` redirect from [`001-speaking-hub`](../001-speaking-hub/spec.md)) across Desktop and Mobile, welcoming visitors and authenticated learners with a primary CTA into `/speaking`, a `"Tiếp tục học"` resume card, and a `"Streak của bạn"` card featuring a 7-day Monday-to-Sunday (`T2`–`CN`) weekly activity tracker.
- **In Scope:**
  - Public `/` route serving both unauthenticated visitors (**Guest Preview** mode) and authenticated learners (personalized greeting, live resume pointer, daily streak count, and 7-day weekly completion calendar).
  - Three elevated white cards (`rounded-xl`, `1px solid #E7E5E4`, soft card shadow) on the `#F3F4F6` (`surface-workspace`) canvas aligned with Stitch Desktop (`node_16633350072433784156`) and Mobile (`node_13133954266979967598`):
    1. **Hero Welcome & Primary CTA (`card-hero`):** Eyebrow (`"Chào <displayName> · Luyện tập cùng Luka"` when authenticated; `"Chào mừng đến DailySpeak · Luyện tập cùng Luka"` for guests), headline (`"Nâng cao mỗi ngày"` / `"Tiến bộ không ngừng!"`), subtitle (`"Luyện nói tiếng Anh mỗi ngày cùng Luka giúp bạn tự tin giao tiếp hơn."`), and primary `#0F766E` CTA `"Bắt đầu học ngay"` navigating to `/speaking`.
    2. **Continue Learning (`card-continue`):** Header `"Tiếp tục học"`, lesson title (e.g., `"Chào hỏi & lời chào đầu tiên"`), metadata line (`"Giáo trình <CEFR> · Bài <N> · 4 bước luyện nói"`), progress bar (`"Tiến độ bài học"` + percentage in tabular monospace), and primary `#0F766E` CTA `"Tiếp tục học"` navigating to `/speaking/topics/:lessonSlug` (or opening the in-page `AuthModal` in `login` mode for guests). Reuses existing learner topics/roadmap APIs (and public catalog in Guest Preview) to resolve the active topic's `Current` lesson and topic-level progress percentage (designed to swap seamlessly to 4-step lesson progress once `002`–`005` land without DB schema changes).
    3. **Streak Tracker (`card-streak`):** Header `"Streak của bạn"`, flame icon + hero stat (`"<N> ngày liên tiếp"`), motivating subtitle (`"Cố gắng giữ nhịp nhé!"` when pending today or zero; completed-today encouraging variant when already completed today), and 7-day Mon–Sun (`T2`, `T3`, `T4`, `T5`, `T6`, `T7`, `CN`) circular activity tracker with today highlighted via an amber ring (`#D97706`) and completed days visually marked, backed by an additive, non-breaking weekly activity extension on `GET /api/speaking/me/streak` evaluated in the browser's IANA timezone (fallback `UTC`).
  - Shared Application Shell integration:
    - Enable `"Trang chủ"` navigation item (`/`) in the Desktop left navigation rail and Mobile Sticky Bottom Navigation Bar with active state styling (`aria-current="page"`).
    - Keep `"Luyện nói"` (`/speaking`) interactive in the Desktop sidebar and Mobile `"4 Kỹ năng"` Bottom Sheet.
    - Reuse the in-page `AuthModal` composed at the app shell / route level (login and register modes) without introducing cross-feature imports.
    - Retain non-MVP showcase items visible in Stitch (`"Luyện nghe"`, `"Đọc hiểu"`, `"Luyện viết"`, `"Nói chuyện Luka AI"`, `"Luka AI"`, Search bar/drawer toggle, `"Nâng cấp"`, `"Premium"`) in a **non-interactive / disabled** state for visual fidelity without active routing or click handlers.
- **Out of Scope:**
  - Non-speaking skill modules (`"Luyện nghe"`, `"Đọc hiểu"`, `"Luyện viết"`).
  - Standalone `"Nói chuyện Luka AI"` / `"Luka AI"` chat route outside the lesson flow.
  - Top-bar `Ctrl+K` Quick Lesson Search and mobile search drawer filtering (deferred to Phase 2 `C7`).
  - `"Nâng cấp"` / `"Premium"` subscription, paywall, and billing flows.
  - Per-lesson 4-step completion tracking internals (owned by `002-lesson-context` through `005-ai-conversation`).
  - New database tables, columns, or migrations (all Home data derives from existing seeded curriculum and learner progress/completion tables).
  - Standalone CMS or Admin dashboard changes (legacy `/app` route remains strictly guarded for `ADMIN` RBAC).

## 2. User Flows & Acceptance Criteria

### Flow 1: Guest Preview on `/` & In-Page Auth Modal
1. An unauthenticated visitor opens `/`.
2. The system loads the public preset `Lessons`-track topic catalog (and first topic detail/roadmap metadata) without calling protected `/api/speaking/me/*` progress endpoints or surfacing any `401` toast/redirect.
3. The Home page renders all three cards in Guest Preview mode:
   - `card-hero`: Generic welcome eyebrow (`"Chào mừng đến DailySpeak · Luyện tập cùng Luka"`), headline, subtitle, and `"Bắt đầu học ngay"` CTA navigating to `/speaking`.
   - `card-continue`: Displays the first A1 topic's first lesson (e.g., `"Chào hỏi & lời chào đầu tiên"`), metadata (`"Giáo trình A1 · Bài 1 · 4 bước luyện nói"`), `0%` progress bar, and `"Tiếp tục học"` CTA.
   - `card-streak`: Displays `0 ngày liên tiếp`, motivating prompt (`"Cố gắng giữ nhịp nhé!"`), and the Mon–Sun (`T2`–`CN`) tracker with today highlighted by the amber ring and zero completed days.
4. The visitor clicks `"Tiếp tục học"` on `card-continue` OR clicks `"Đăng nhập"` in the header/sidebar.
5. The in-page `AuthModal` opens directly over `/` in `login` mode without changing the browser route.
6. Upon successful authentication, the modal closes and `/` refreshes to hydrate authenticated learner data (display name greeting, active resume lesson, topic progress percentage, streak count, and 7-day weekly activity).

**Acceptance Criteria:**
- **AC-1:** Given an unauthenticated visitor navigating to `/`, when the route resolves, then the Home dashboard renders directly at `/` (no redirect to `/speaking` or `/auth/login`) and zero `401` error toasts occur.
- **AC-2:** Given an unauthenticated visitor on `/`, when the page finishes loading, then `card-hero` shows the guest welcome eyebrow and `"Bắt đầu học ngay"` navigates to `/speaking`, `card-continue` shows the first seeded topic's Lesson 1 at `0%`, and `card-streak` shows `0 ngày liên tiếp` with today ringed in `#D97706` and no days marked completed.
- **AC-3:** Given an unauthenticated visitor on `/`, when the visitor clicks `"Tiếp tục học"` on `card-continue` or `"Đăng nhập"` in the shell chrome, then the in-page `AuthModal` opens over `/` in `login` mode without changing the browser route.
- **AC-4:** Given a visitor who submits valid credentials inside the `AuthModal` from `/`, when authentication succeeds, then the modal closes automatically and `/` refreshes to display the authenticated learner's personalized greeting, live resume card, streak count, and 7-day weekly activity.

### Flow 2: Authenticated Home Dashboard & Continue Learning Resume
1. An authenticated learner navigates to `/`.
2. The system fetches the learner's speaking topics overview, the resolved active topic's lesson roadmap (to determine the exact lesson title and sequence order `sortOrder`), and the learner's streak + weekly activity summary using the browser's IANA timezone.
3. `card-hero` displays `"Chào <displayName> · Luyện tập cùng Luka"` and `"Bắt đầu học ngay"` linking to `/speaking`.
4. `card-continue` displays the resolved active topic's `Current` lesson title, `"Giáo trình <CEFR> · Bài <N> · 4 bước luyện nói"`, topic-level completion percentage (`completedLessons / totalLessons`, rounded integer) in the progress bar, and the `"Tiếp tục học"` CTA linking to `/speaking/topics/:lessonSlug`.
5. If all seeded topics are completed, `card-continue` displays a topic-completed celebratory summary and points its CTA to `/speaking` to review completed lessons.

**Acceptance Criteria:**
- **AC-5:** Given an authenticated learner with an active uncompleted topic, when `/` loads, then `card-hero` greets the learner by display name and `card-continue` displays the resolved `Current` lesson title, CEFR band, lesson number (`Bài N`), and accurate topic progress percentage (`0%–99%`).
- **AC-6:** Given an authenticated learner viewing `card-continue` with a `Current` lesson, when the learner clicks `"Tiếp tục học"`, then the app navigates to `/speaking/topics/:lessonSlug` for that exact lesson.
- **AC-7:** Given an authenticated learner who clicks `"Bắt đầu học ngay"` on `card-hero`, when navigation resolves, then the app navigates to `/speaking`.
- **AC-8:** Given an authenticated learner who has completed all lessons across all available topics, when `/` loads, then `card-continue` shows `100%` completion with an encouraging review summary and its CTA navigates to `/speaking` instead of a broken lesson link.

### Flow 3: Daily Streak & 7-Day Weekly Activity Tracker (`T2`–`CN`)
1. When an authenticated learner loads `/`, the frontend requests `GET /api/speaking/me/streak` with the browser's current IANA timezone identifier (fallback `UTC`).
2. The backend returns the existing streak summary fields plus an additive, non-breaking 7-day Monday-to-Sunday (`T2`–`CN`) weekly activity sequence derived from persisted UTC lesson completion timestamps converted to the resolved local calendar week.
3. `card-streak` renders:
   - Total consecutive streak days (`<N> ngày liên tiếp`) synchronized with the top-header streak pill and sidebar user footer streak label.
   - Motivating subtitle reflecting streak status (`completedToday` true vs. pending/zero).
   - 7 circular day slots (`T2`, `T3`, `T4`, `T5`, `T6`, `T7`, `CN`) where:
     - **Today** is highlighted with an amber ring (`#D97706`) and tinted label.
     - **Completed days** (days in the current local Mon–Sun week with at least one completed lesson) display a distinct completed indicator (check or filled flame/teal/amber badge consistent with [`DESIGN.md`](../_shared/DESIGN.md) and accessible label).
     - **Upcoming or missed inactive days** render in the neutral muted container (`#F5F4F1` with `#E7E5E4` border).

**Acceptance Criteria:**
- **AC-9:** Given an authenticated learner who completed lessons on Monday and Wednesday of the current local week (and today is Friday with no completion yet), when `/` loads, then `T2` and `T4` render as completed, `T6` renders with the today amber ring in pending state, and the remaining days render as inactive.
- **AC-10:** Given an authenticated learner who completes a lesson today (`completedToday = true`), when `/` loads or refreshes, then today's slot renders as both today and completed, and the streak count increments accurately in `card-streak`, header pill, and sidebar footer (multiple completions on the same local day count once).
- **AC-11:** Given a streak request with a missing or invalid timezone identifier, when the backend computes the streak and Mon–Sun weekly activity, then it safely falls back to `UTC` without failing the request.

### Flow 4: Shared Shell Navigation (`/` <-> `/speaking`) Across Desktop & Mobile
1. On Desktop (`>= 768px` sidebar rail visible), `"Trang chủ"` links to `/` and `"Luyện nói"` links to `/speaking`; the active item receives the teal pill active state and `aria-current="page"`.
2. On Mobile (`< 768px`), the Sticky Bottom Navigation Bar renders `"Trang chủ"` (links to `/`), `"Kỹ năng"` (opens the `"4 Kỹ năng"` Bottom Sheet where `"Luyện nói"` links to `/speaking` and closes the sheet on navigation), and `"Luka AI"` (disabled showcase item).

**Acceptance Criteria:**
- **AC-12:** Given a learner on `/` using Desktop or Mobile, when activating `"Luyện nói"` (directly in the Desktop sidebar or via `"Kỹ năng"` -> `"Luyện nói"` in the Mobile Bottom Sheet), then the app navigates to `/speaking` with `"Luyện nói"` highlighted as active; clicking `"Trang chủ"` returns to `/` with `"Trang chủ"` highlighted as active.
- **AC-13:** Given a visitor interacting with non-MVP showcase controls (`"Luyện nghe"`, `"Đọc hiểu"`, `"Luyện viết"`, `"Nói chuyện Luka AI"`, `"Luka AI"`, Search bar/icon, `"Nâng cấp"`, `"Premium"`), when rendered on Desktop or Mobile, then they remain visually present but non-interactive (`disabled` / `aria-disabled="true"`) with zero navigation or error alerts.

## 3. System Impact Map
*(Conceptual impact only — exact wire schemas belong in `contracts/openapi.yaml` at Step 3. Zero DB schema changes required.)*

| Layer | Affected Area / Capability | Notes |
| :--- | :--- | :--- |
| **Frontend** | Dedicated Home route at `/` (`apps/web/src/app/routes/landing.tsx` or new `routes/home.tsx` replacing the redirect), `apps/web/src/app/router.tsx`, shared `SpeakingShell` (`apps/web/src/app/components/speaking-shell.tsx`: enable `"Trang chủ"` link + active state on Desktop sidebar and Mobile bottom nav, pass active route state to `"4 Kỹ năng"` sheet), and a dedicated Home feature module (`apps/web/src/features/home/`) or route-composed components consuming generated API hooks (`@/*` types only, no duplicate DTOs, no cross-feature imports). | Reuses `src/lib/auth.tsx`, `src/lib/api-client.ts`, `AuthModal` (composed at `app/` level), TanStack Query v5, and `DESIGN.md` tokens. Harmonizes top-header language badge (`EN -> VI` / `VI`) and streak display with `001-speaking-hub`. |
| **API Capabilities** | 1) **Reuse** existing public topic list & topic detail endpoints (`GET /api/speaking/topics`, `GET /api/speaking/topics/{topicSlug}`) for Guest Preview; 2) **Reuse** existing learner topics & roadmap endpoints (`GET /api/speaking/me/topics`, `GET /api/speaking/me/topics/{topicSlug}/roadmap`) for authenticated `card-continue`; 3) **Extend (additive, non-breaking)** `GET /api/speaking/me/streak` response summary with a 7-day Monday–Sunday local-week activity list (day key/ISO local date, weekday index or label key, `isToday`, `hasCompleted`). | Formalized in `contracts/openapi.yaml` during Step 3 (`np-contract-freeze`). Existing `GET /api/speaking/me/streak` fields remain unchanged for backward compatibility with `001-speaking-hub`. |
| **Persistent Entities** | **Zero new tables or columns.** Reads existing `SpeakingTopic`, `SpeakingLesson`, `UserLessonProgress`, and `LessonCompletionLogs` entities. | No EF Core migration wave needed for `00-home-page`. |
| **AuthN / AuthZ** | Public access to `/` and existing `[AllowAnonymous]` catalog endpoints. Protected `/api/speaking/me/*` endpoints remain `[Authorize]` and derive `userId` strictly from the validated JWT `sub` claim (anti-IDOR). | Inherits `BaseApiController` `[Authorize]` default and existing silent refresh / guest fallback behavior in `src/lib/api-client.ts`. |

## 4. Required UI States
- **Populated Data:**
  - **Desktop (`>= 1024px`):** `SpeakingShell` with persistent left rail (`224px`) and solid `#FFFFFF` top header (`h-14`). Main area (`max-w-[1060px] mx-auto px-6 py-6`) uses a 12-column grid (`gap-6 items-start`): left `7` columns stack `card-hero` above `card-continue`; right `5` columns render `card-streak`.
  - **Mobile (`< 768px`):** Mobile Shell with Sticky Top Header (`h-14`, disabled search button, centered logo, compact `VI` pill, user avatar or `"Đăng nhập"` pill), single-column stacked cards (`px-4 py-4 gap-4`, card padding `p-5`, full-width pill CTAs) in order `card-hero` -> `card-continue` -> `card-streak`, and Sticky 3-tab Bottom Navigation Bar (`"Trang chủ"` active, `"Kỹ năng"` opening `"4 Kỹ năng"` Bottom Sheet, `"Luka AI"` disabled).
- **Guest Preview:** Same 3-card layout with generic greeting eyebrow, first seeded A1 lesson preview (`0%` progress, `"Tiếp tục học"` opens `AuthModal`), `0 ngày liên tiếp` streak card with today highlighted in `#D97706`, and `"Đăng nhập"` pill CTAs in the shell header/sidebar (hiding streak pill and user card in header/sidebar per `001-speaking-hub` Guest shell contract).
- **Empty State:**
  - **Zero Seeded Topics:** `card-continue` renders a calm empty notice explaining that no lessons are available yet, with a `"Thử lại"` / Refresh button; `card-hero` and `card-streak` remain functional.
  - **All Topics Completed:** `card-continue` shows `100%` progress, a completed indicator, and a primary CTA `"Xem lại lộ trình"` navigating to `/speaking`.
  - **New Learner (`0` completions):** `card-continue` points to Topic 1 / Lesson 1 (`0%`), and `card-streak` shows `0 ngày liên tiếp` with `"Cố gắng giữ nhịp nhé!"` and no completed weekday circles.
- **Loading State:**
  - Layout-preserving skeleton placeholders matching the exact dimensions of `card-hero` (static copy may render immediately while greeting hydrates), `card-continue`, and `card-streak` (including 7 circular weekday placeholders) so zero cumulative layout shift occurs.
- **Error State:**
  - If topic/roadmap queries fail, `card-continue` displays a scoped inline error banner with a `"Thử lại"` retry button while `card-hero` stays interactive (`"Bắt đầu học ngay"` still routes to `/speaking`).
  - If `GET /api/speaking/me/streak` fails independently, `card-streak` displays a scoped inline retry banner without blocking `card-hero` or `card-continue`.
- **Validation & Modals/Forms:**
  - **In-Page `AuthModal`:** Reused from `apps/web/src/app/components/auth-modal.tsx` with existing Zod rules, inline validation errors, focus trapping, `Escape`/backdrop close leaving the visitor safely on `/`, and auto-refresh on auth success.
  - No other editable forms exist on `/` (search input/drawer stays disabled in Phase 1).
- **Responsive & Hardware Rules:**
  - **Desktop (`>= 1024px`):** `7 + 5` 2-column grid with persistent left sidebar rail.
  - **Tablet (`768px–1023px`):** Sidebar visible (or collapsible per shared `SpeakingShell` behavior); cards stack vertically (`col-span-12`) cleanly within the workspace column.
  - **Mobile (`< 768px`):** Single-column stack with Sticky Top Header, Sticky Bottom Navigation Bar, and `"4 Kỹ năng"` Bottom Sheet.
  - **Accessibility & Hardware:** No microphone or Web Speech API permissions requested on `/`. Progress bar exposes `role="progressbar"`, `aria-valuenow`, `aria-valuemin="0"`, `aria-valuemax="100"`. Weekly tracker exposes descriptive Vietnamese `aria-label` per day (e.g., weekday name + today + completed/not-completed status). Full keyboard navigation and visible `#0F766E` focus rings across all interactive links and buttons.

## 5. Business Rules, Edge Cases & ADR Constraints
- **BR-1 (Continue Learning Resolution Priority):** For an authenticated learner, `card-continue` selects the active topic using:
  1. Valid `selectedTopicSlug` stored in `localStorage` (`dailyspeak:speaking-hub:selected-topic-slug`) if that topic still has an uncompleted (`Current`) lesson;
  2. Otherwise, the first topic (ascending `sortOrder`) that is incomplete (`isTopicCompleted === false`);
  3. Otherwise, the all-topics-completed state pointing back to `/speaking`.
  The lesson shown is that topic's `Current` lesson (`currentLessonSlug`), and the percentage displayed is `Math.round((completedLessons / totalLessons) * 100)` (or `0` when `totalLessons === 0`).
- **BR-2 (Local Monday–Sunday Week Rule):** The 7-day weekly tracker always spans **Monday (`T2`) through Sunday (`CN`)** containing the learner's local `today`, evaluated strictly in the supplied browser IANA timezone (fallback `UTC`). A weekday is marked completed if and only if at least one `LessonCompletionLogs` UTC timestamp for that user falls within that local calendar day.
- **BR-3 (Guest Read-Only Boundary):** Unauthenticated visitors never trigger protected `/api/speaking/me/*` requests when guest state is known and never receive personal progress, streak, or completion history data. Clicking `"Tiếp tục học"` while unauthenticated opens `AuthModal` instead of navigating into `/speaking/topics/:lessonSlug`.
- **BR-4 (Additive Non-Breaking API Evolution):** Extending `GET /api/speaking/me/streak` with weekly activity MUST be strictly additive and non-breaking (`[BS-2]` verified with Human at Step 3). All existing fields (`streakDays`, `status`, `completedToday`, `resolvedTimezone`, `lastCompletedAtUtc`) keep their exact names and semantics.
- **Edge Case 1 (Midnight, DST & Week-Boundary Rollover):** Completions at `23:55` Sunday local time belong to the previous Mon–Sun week (`CN`), while completions at `00:05` Monday local time begin the new week (`T2`), even when both occur on the same UTC date. Standard IANA timezone conversion handles DST transitions cleanly.
- **Edge Case 2 (Timezone Change / Travel):** Re-fetching with a new IANA timezone recalculates both `streakDays` and the active Mon–Sun week deterministically from UTC completion timestamps without mutating stored data.
- **Edge Case 3 (Auth Modal Dismiss & Sign-Out):** Dismissing `AuthModal` leaves the visitor on `/` in Guest Preview mode. Signing out from `/` clears cached learner queries and transitions `/` smoothly back to Guest Preview mode.
- **Edge Case 4 (Stale Cache After Lesson Completion):** Returning to `/` after completing a lesson in `005-ai-conversation` MUST reflect the newly incremented streak, today's completed weekday circle, updated `Current` lesson, and updated progress percentage via TanStack Query cache invalidation/refetch.
- **Edge Case 5 (Stale `localStorage` Topic Slug):** An unknown or removed `selectedTopicSlug` in `localStorage` falls back cleanly to the first incomplete topic (BR-1) without runtime errors.
- **ADR Constraints:**
  - **ADR-0001 (`draft`, [`docs/decisions/0001-clean-arch-and-stack.md`](../../decisions/0001-clean-arch-and-stack.md)):** Respects the 6-layer .NET 10 Clean Architecture backend (`Domain` / `Application` / `Infra` / `Api`), Bulletproof React frontend boundaries (no cross-feature imports — `AuthModal` composition stays in `app/`), Contract-First OpenAPI workflow, and isolated SQLite/Docker `Testing` DB profile. Zero conflicting accepted ADRs exist in [`docs/decisions/INDEX.md`](../../decisions/INDEX.md).

## 6. Core Verification Scenarios (Step 6 E2E Targets)
- **E2E-1 (Guest Preview -> In-Page Auth Modal -> Authenticated Hydration):** Unauthenticated visitor opens `/`, confirms no redirect and zero `401` toasts, sees Guest Preview across all 3 cards (`0%`, `0 ngày liên tiếp`, today amber ring), clicks `"Tiếp tục học"` to open `AuthModal` on `/`, signs in with valid credentials, and confirms `/` closes the modal and hydrates personalized greeting, active lesson, progress percentage, streak count, and weekly tracker.
- **E2E-2 (Authenticated Continue Learning & `/speaking` Navigation + Reload Persistence):** Signed-in learner opens `/`, verifies `card-continue` displays the active topic's `Current` lesson and persists across full page reload, clicks `"Bắt đầu học ngay"` to reach `/speaking`, returns via `"Trang chủ"`, and clicks `"Tiếp tục học"` to navigate to `/speaking/topics/:lessonSlug`.
- **E2E-3 (7-Day Weekly Streak, Timezone Boundary & Anti-IDOR):** Using seeded UTC completion timestamps for a test user across a non-UTC timezone (`Asia/Ho_Chi_Minh`) spanning Sunday/Monday or midnight UTC boundaries, verify `GET /api/speaking/me/streak` returns exact `streakDays` and `T2`–`CN` flags rendered on `/`, invalid timezone falls back safely to `UTC`, and unauthenticated calls to `/api/speaking/me/streak` return `401 Unauthorized`.
- **E2E-4 (Responsive Desktop & Mobile Shell Navigation):** Verify Desktop (`1280px`) `7 + 5` 2-column grid + left sidebar active states (`/` <-> `/speaking`), and Mobile (`390px`) single-column stack + Sticky Bottom Nav (`"Trang chủ"` active on `/`, `"Kỹ năng"` opens `"4 Kỹ năng"` Bottom Sheet, `"Luyện nói"` navigates to `/speaking`, non-MVP items remain non-interactive).
