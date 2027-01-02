---
feature: 001-speaking-hub
version: "1.5"
last_updated: "2027-01-01"
status: active
stitch_project_id: "projects/8363484811479868116"
stitch_screen_ids:
  - "node_8559872453195631133" # "Luyện nói — DailySpeak" (Speaking Hub)
  - "node_9421399004365725247" # "Luyện nói (Khách) — DailySpeak" (Speaking Hub — Guest Preview)
  - "node_13842531399325448236" # "Đăng nhập — DailySpeak" (In-Page Login Modal)
  - "node_1877210245208210542" # "Đăng ký — DailySpeak" (In-Page Register Modal)
  - "node_10399285475417023217" # "Luyện nói (Mobile) — DailySpeak" (Speaking Hub — Mobile)
  - "node_839016989882767482" # "4 Kỹ năng (Mobile) — DailySpeak" (Skills Bottom Sheet — Mobile)
  - "node_14682445135170961976" # "Luyện nói (Khách · Mobile) — DailySpeak" (Speaking Hub — Guest Mobile)
  - "node_6323169296233394346" # "Đăng nhập (Mobile) — DailySpeak" (In-Page Login Modal — Mobile)
  - "node_15870154226620121281" # "Đăng ký (Mobile) — DailySpeak" (In-Page Register Modal — Mobile)
---

# Feature Specification: Speaking Hub, Topic Roadmap & Streak (`001-speaking-hub`)

## 1. Overview & Scope
- **Feature Type:** Full-Stack UI
- **Objective:** Provide learners with a single unified Speaking Hub (`/speaking`) where they can browse preset proficiency-tagged speaking topics (CEFR `A1`/`A2` in Phase 1 `en -> vi`, designed on language-neutral `Target`/`Native` + `proficiencyLevel` + `speechLocale` foundations), monitor per-topic completion progress and their daily speaking streak, authenticate seamlessly via an in-page Auth Modal, and follow an independent per-topic vertical lesson roadmap (`Completed`, `Current`, `Locked`) that transitions into `002-lesson-context`.
- **In Scope:**
  - Single unified `/speaking` route serving both unauthenticated visitors (public read-only preview) and authenticated learners (full personal progress, unlock states, and Daily Streak); `/` is now owned by [`00-home-page`](../00-home-page/spec.md).
  - Default `Lessons` speaking track view on `/speaking`, displaying the proficiency-level (`A1`/`A2` in Phase 1 `en -> vi`) topic selector strip (auto-selecting the first topic by default) and the selected topic's vertical lesson roadmap. Static UI chrome belongs to Frontend i18n (Vietnamese per Stitch in Phase 1), separated from backend `*Target`/`*Native` curriculum content.
  - In-page Auth Popup/Modal triggered directly on `/speaking` when an unauthenticated visitor clicks `Login` in the header/sidebar or clicks any lesson card/CTA (reusing `features/auth/` login and registration form logic); upon successful authentication, the modal closes and `/speaking` refreshes to load personal progress, Daily Streak, and sequential unlock states.
  - Authenticated Speaking Hub experience displaying user-scoped per-topic completion progress, a `Next Up` quick-continue card, and a Daily Streak indicator with browser-local timezone awareness.
  - Combined single-page scrollable layout across desktop (topic selector strip + selected topic banner, side progress/next-up summary, and vertical lesson roadmap on one screen) and mobile (`< 768px`: Sticky Top Header + 3-col mode tabs + `3×2` square CEFR topic grid + Topic Hero Banner + vertical lesson roadmap + stacked Progress/Next Up or Guest Preview CTA card + Sticky 3-tab Bottom Navigation Bar with active `"Trang chủ"` link to `/` and `"4 Kỹ năng"` Bottom Sheet). Non-MVP mobile items (`"Luka AI"`, `"Luyện nghe"`, `"Đọc hiểu"`, `"Luyện viết"`, search icon) remain visually present in a non-interactive / disabled showcase state.
  - Strict sequential lesson unlocking scoped independently per topic (`Completed` and `Current` lessons navigate to `/speaking/topics/:lessonSlug` for `002-lesson-context`; `Locked` lessons block navigation and show an explanatory hint).
  - Topic completion milestone node at the end of the vertical roadmap.
  - Minimal Speaking-focused application shell (brand header, `Speaking` navigation, `EN -> VI` language-pair badge, Daily Streak pill for authenticated users, and `Login` button or authenticated user menu). Non-MVP showcase navigation items visible in the Stitch designs (`Listening`, `Reading`, `Writing`, `Memory Vault` / `Review` / `Word Garden`, `Profile`, `Creator Community`, `Upgrade` / `Premium`, top-bar `Search`, `Real-World`, `IELTS`, `B1`–`C2` cards, `Google` OAuth button, and `Forgot Password?`) are retained visually in a **non-interactive / disabled** state for visual fidelity in the MVP demo without active routing or click handlers.
- **Out of Scope:**
  - Home / Landing page at `/` (owned by [`00-home-page`](../00-home-page/spec.md)).
  - Standalone CMS login page and Admin CMS UI for authoring topics or lessons (deferred to a future phase; seeded curriculum only in MVP).
  - Non-speaking skill modules (Listening, Reading, Writing).
  - `Real-World` (interviews/negotiations) and `IELTS` exam tracks (deferred to `C8` / Phase 2).
  - Vocabulary tab and Memory Vault / Review / Word Garden (deferred to `C6` / Phase 2).
  - Top-bar `Ctrl+K` Quick Lesson Search (deferred to `C7` / Phase 2).
  - Subscription paywalls, upgrade CTAs, billing, and "Become a Creator" flows.
  - Lesson workspace internals (Context, Shadowing, Role-Play, AI Conversation — owned by `002-lesson-context` through `005-ai-conversation`).
- **Delta Summary (`v1.5`):** Handed off the `/` route and `"Trang chủ"` Desktop/Mobile shell navigation link to [`00-home-page`](../00-home-page/spec.md); `/speaking` remains the Speaking Hub route.

## 2. User Flows & Acceptance Criteria

### Flow 1: Guest Public Preview & In-Page Auth Modal
1. An unauthenticated visitor navigates directly to `/speaking` (or arrives from `/` via `"Bắt đầu học ngay"` or `"Luyện nói"`).
2. The system loads the public preset `Lessons`-track topic catalog and automatically selects the first available topic.
3. The visitor switches between topic cards directly on the topic selector grid and inspects each topic's vertical lesson roadmap in read-only mode (no personal streak or completion progress is shown).
4. The visitor clicks `Login` in the header/sidebar OR clicks any lesson card/CTA on the roadmap.
5. The system opens an **Auth Popup/Modal** directly over `/speaking` (reusing `features/auth/` login/register form logic) without navigating away from `/speaking`.
6. After the visitor completes login or registration inside the modal, the modal closes and `/speaking` automatically refreshes/reloads its learner data to display the user's personal per-topic progress, Daily Streak, and unlocked lesson states.

**Acceptance Criteria:**
- **AC-1:** Given a visitor on `/speaking`, when clicking `"Trang chủ"` in the Desktop sidebar or Mobile bottom navigation bar, then the app navigates to `/` (owned by [`00-home-page`](../00-home-page/spec.md)).
- **AC-2:** Given an unauthenticated visitor on `/speaking`, when the page loads, then the preset `Lessons`-track topic list and the first topic's vertical lesson roadmap render in read-only mode, personal streak and completion counters are hidden (with a `Login` CTA visible), and no `401` error toast or page redirect occurs.
- **AC-3:** Given an unauthenticated visitor on `/speaking`, when the visitor clicks `Login` in the header/sidebar OR clicks any lesson card/action on the roadmap, then the Auth Popup/Modal opens on `/speaking` without changing the browser route or entering `/speaking/topics/:lessonSlug`.
- **AC-4:** Given a visitor who submits valid credentials inside the Auth Modal, when authentication succeeds, then the modal closes automatically and `/speaking` refreshes to display the authenticated learner's personal progress, Daily Streak, and `Completed` / `Current` / `Locked` lesson states.

### Flow 2: Authenticated Speaking Hub & Topic Switching
1. An authenticated learner opens `/speaking` (or completes sign-in via the Auth Modal on `/speaking`).
2. The system fetches the preset `Lessons`-track topic catalog, the learner's per-topic progress summaries, and the learner's Daily Streak summary computed using the browser's IANA timezone, and selects the active topic (restoring `selectedTopicSlug` from `localStorage` if valid, or defaulting to the first topic).
3. The learner sees their Daily Streak pill in the top header (and user footer), the 6-column topic selector grid showing each topic's CEFR tag and `completed / total` progress bar (alongside disabled `B1`–`C2` showcase cards), and the selected topic's banner, progress card, `Next Up` card, and vertical lesson roadmap.
4. The learner clicks a different topic card directly on the topic selector grid.
5. `selectedTopicSlug` is saved in `localStorage` (`dailyspeak:speaking-hub:selected-topic-slug`) while keeping the browser URL strictly at `/speaking` (no slug/query mutation), and the vertical lesson roadmap, topic progress card, and `Next Up` card update immediately from prefetched cache.

**Acceptance Criteria:**
- **AC-5:** Given an authenticated learner with existing progress, when `/speaking` loads, then each topic card displays its CEFR tag and accurate `completedCount / totalCount` progress, and the selected topic displays its matching vertical lesson roadmap and `Next Up` card.
- **AC-6:** Given multiple preset topics on the topic selector grid, when the learner switches between topic cards, then the browser URL remains `/speaking` (no slug/query mutation) and the selected topic's banner, progress rail, and vertical lesson roadmap update immediately from prefetched cache.
- **AC-7:** Given an authenticated learner who selects Topic 2 on `/speaking` and reloads the browser, when the page finishes loading, then Topic 2 remains selected (restored from `localStorage` while keeping URL `/speaking`) and displays the same persisted lesson states.

### Flow 3: Sequential Lesson Roadmap & Transition to `002-lesson-context`
1. On the selected topic's vertical lesson roadmap, lessons appear in ascending sequence order (`Lesson 1` through `Lesson N`) followed by a `Topic Completed` milestone node.
2. Each lesson is classified into exactly one status:
   - `Completed`: The learner has completed this lesson. Displays a completed indicator and a `Review` action.
   - `Current`: The first uncompleted lesson in the topic (Lesson 1 if none are completed). Displays a highlighted active indicator and a primary `Start` (or `Continue`) CTA.
   - `Locked`: Any lesson ordered after the `Current` lesson in that topic. Displays a lock indicator and disabled navigation.
3. The authenticated learner clicks `Start` / `Continue` on the `Current` lesson (or on the `Next Up` card), or clicks `Review` on a `Completed` lesson.
4. The system navigates to `/speaking/topics/:lessonSlug` (entry point for `002-lesson-context`).
5. If the authenticated learner clicks a `Locked` lesson card, navigation is blocked and a brief inline message or tooltip explains that the preceding lesson must be completed first.

**Acceptance Criteria:**
- **AC-8:** Given an authenticated learner who has completed Lesson 1 of Topic A and 0 lessons of Topic B, when inspecting both topics on `/speaking`, then Topic A shows Lesson 1 as `Completed`, Lesson 2 as `Current`, and Lesson 3+ as `Locked`, while Topic B independently shows Lesson 1 as `Current` and Lesson 2+ as `Locked`.
- **AC-9:** Given an authenticated learner viewing a lesson in `Current` or `Completed` status, when the learner clicks its primary action (`Start`, `Continue`, or `Review`), then the app navigates to `/speaking/topics/:lessonSlug`.
- **AC-10:** Given an authenticated learner viewing a lesson in `Locked` status, when the learner clicks the lesson card or action area, then the app does NOT navigate away and displays a non-blocking hint stating that the previous lesson must be completed to unlock it.
- **AC-11:** Given a learner who has completed all lessons in a topic, when viewing that topic's roadmap, then every lesson shows `Completed`, the final `Topic Completed` milestone node renders in its achieved state, and the `Next Up` card displays a topic-completed summary instead of a pending lesson CTA.

### Flow 4: Daily Streak Calculation & Display
1. When an authenticated learner loads `/speaking`, the frontend sends the browser's current IANA timezone identifier (e.g., `Asia/Ho_Chi_Minh`, falling back to `UTC` if unavailable) when requesting the learner's streak summary.
2. The backend derives the learner's streak from persisted lesson-completion timestamps evaluated against the supplied IANA timezone's calendar days:
   - **Zero / Reset State (`0 days`):** The learner has never completed a lesson, OR no lesson was completed on either the learner's local `today` or local `yesterday`.
   - **Active — Pending Today (`N days`, `N >= 1`, `completedToday = false`):** At least one lesson was completed on local `yesterday` (continuing an unbroken chain of `N` consecutive local days), and no lesson has been completed yet on local `today`. The UI shows `N days` with a subtle cue indicating today's practice will extend the streak.
   - **Active — Completed Today (`N days`, `N >= 1`, `completedToday = true`):** At least one lesson has been completed on local `today`, continuing an unbroken chain of `N` consecutive local days. The UI shows `N days` in a completed/active state.

**Acceptance Criteria:**
- **AC-12:** Given an authenticated learner with zero completed lessons (or whose last completion was 2 or more local calendar days ago), when `/speaking` loads, then the Daily Streak pill displays `0 days` in the inactive/zero state.
- **AC-13:** Given an authenticated learner who completed a lesson on local yesterday (for `N` consecutive days) and has not completed one today, when `/speaking` loads, then the Daily Streak pill displays `N days` with the "practice today to keep your streak" status cue.
- **AC-14:** Given an authenticated learner who completed at least one lesson on local today, when `/speaking` loads, then the Daily Streak pill displays `N days` in the "completed today" state; completing additional lessons on the same local day does not increment `N` more than once for that day.
- **AC-15:** Given a request with an invalid or missing timezone identifier, when the backend computes the streak, then it safely falls back to `UTC` without failing the request.

## 3. System Impact Map
*(Conceptual impact only — exact wire schemas belong in `contracts/openapi.yaml` and DDL in `.work/001-speaking-hub/db-design.md` at Step 3.)*

| Layer | Affected Area / Capability | Notes |
| :--- | :--- | :--- |
| **Frontend** | Unified Speaking Hub route at `/speaking` (`/` is now owned by [`00-home-page`](../00-home-page/spec.md), and legacy `/app` route is retained strictly for ADMIN RBAC guarded by `allowedRoles={['ADMIN']}`; learner entry defaults to `/` with `/speaking` directly accessible), Speaking-focused application shell (`"Trang chủ"` -> `/`, `"Luyện nói"` -> `/speaking`, `EN -> VI` badge, Daily Streak pill, `Login` CTA / authenticated user menu, and mobile Sticky Top Header + Sticky 3-tab Bottom Nav + `"4 Kỹ năng"` Bottom Sheet), in-page Auth Modal reusing `features/auth/` login & registration form logic (mounted at the app shell / route level so `features/speaking-hub/` does not directly import `features/auth/`), `features/speaking-hub/` components (Topic selector grid without extra filter bar, Topic banner, Progress & Next-Up cards, Vertical Lesson Roadmap), and route handoff to `/speaking/topics/:lessonSlug` (`002-lesson-context`). | Reuses `src/lib/auth.tsx`, `src/lib/api-client.ts`, TanStack Query v5, React Hook Form + Zod, and Radix UI Dialog/Popover primitives. Preserves Bulletproof React no-cross-feature-import rule. Step 4 MUST update `src/lib/api-client.ts` to perform silent `POST /api/auth/refresh` on `401` and fall back gracefully to guest preview mode on `/speaking` (no error toast or hard redirect to `/auth/login`). |
| **API Capabilities** | 1) List public preset `Lessons`-track topics (optional `level`, `targetLang`, `nativeLang`, `track` filters); 2) Get public topic detail with ordered lesson metadata; 3) Get authenticated learner's Speaking Hub overview (topics with per-topic progress counts and current lesson pointer); 4) Get authenticated learner's topic roadmap (ordered lessons with derived `Completed` / `Current` / `Locked` states); 5) Get authenticated learner's Daily Streak summary (accepting IANA timezone). | Defined formally in `contracts/openapi.yaml` at Step 3. Public catalog endpoints are `[AllowAnonymous]`; learner progress and streak endpoints require `[Authorize]`. |
| **Persistent Entities** | `SpeakingTopic` (preset curriculum collection with `TargetLanguageCode`, `NativeLanguageCode`, `SpeechLocale`, `ProficiencyLevel`, `SortOrder`, `Track`, and `*Target`/`*Native` text); `SpeakingLesson` (ordered unit belonging to a `SpeakingTopic` with globally unique `LessonSlug`, `*Target`/`*Native` titles/descriptions, `CategoryTag`, `SortOrder`); `UserLessonProgress` (links `User` + `Lesson`, tracks status and UTC completion timestamp); `LessonCompletionLogs` (append-only UTC completion timestamps). | Seeded with `3` `en -> vi` (`A1`/`A2`) topics (`6` lessons each = `18` lessons) per PRD MVP cutline. Formal schema defined in Step 3 `docs/specs/_shared/db-design.md`. |
| **AuthN / AuthZ** | Public read-only access for preset catalog metadata (`Topic`, `Lesson` summaries) on `/speaking`. Authenticated `USER` / `ADMIN` JWT role required for all progress, streak, and `/speaking/topics/:lessonSlug` access; backend derives `userId` strictly from the validated JWT `sub` claim (never from client-supplied user IDs) to enforce anti-IDOR isolation. | Inherits `BaseApiController` `[Authorize]` default; only public catalog read endpoints opt into `[AllowAnonymous]`. |

## 4. Required UI States
- **Populated Data:**
  - **Desktop (`>= 1024px`):** Single combined screen on `/speaking` showing the Speaking header (`Lessons` track active), 6-column Topic selector grid (with active selection highlight, CEFR badge, and `completed/total` progress bar alongside disabled `B1`–`C2` showcase cards), and below it a 2-column region: left column with Selected Topic Banner + Vertical Lesson Roadmap timeline (`Completed`, `Current`, `Locked` cards + `Topic Completed` milestone node); right column with Topic Progress card and `Next Up` quick-action card.
  - **Guest Preview (6-Region Contract — Stitch `node_9421399004365725247`):**
    - *Top Header:* Hides Daily Streak pill and User Menu; displays `[Search (disabled)]`, `EN -> VI`, `[Premium (disabled)]`, and a primary `#0F766E` `Login` (`"Đăng nhập"`) pill CTA opening `AuthModal` in `login` mode.
    - *Left Sidebar Footer:* Hides the disabled `Upgrade` (`"Nâng cấp"`) button and authenticated user card; renders a full-width primary `#0F766E` `Login` (`"Đăng nhập"`) pill CTA (opening `AuthModal` in `login` mode) above subtle legal links text (`"Chính sách bảo mật · Điều khoản"`).
    - *Topic Selector Grid:* Hides progress bars and shows total lesson count (`"{totalLessons} bài"`); cards remain clickable for instant prefetched read-only preview while keeping URL `/speaking`.
    - *Vertical Lesson Roadmap:* Renders **New-Learner Preview** — Lesson 1 highlighted (`"Bài hiện tại"` badge + primary `"Bắt đầu"` CTA), Lessons 2..N softly dimmed/locked preview (`"Đã khoá"` badge + `"Chuyển đến bài này →"`), and `"Hoàn thành chặng"` milestone; clicking any lesson card or CTA opens `AuthModal` in `login` mode directly over `/speaking` (no locked-lesson warning, no route change).
    - *Right 4-Col Rail:* Preserves the 12-column desktop split with a single **Guest Preview Login Card** (`"Chế độ xem trước"` eyebrow, `"Đăng nhập để lưu tiến độ & giữ chuỗi"` headline, `"Theo dõi số bài đã hoàn thành, giữ chuỗi luyện nói mỗi ngày và trò chuyện trực tiếp cùng gia sư AI Luka."` body copy, and one full-width primary `#0F766E` `"Đăng nhập"` pill CTA opening `AuthModal` in `login` mode — visitors switch to registration inside `AuthModal`).
- **Empty State:**
  - **Empty Curriculum / Zero Seeded Topics:** Displays a friendly placeholder explaining that speaking topics are not yet available, with a `Refresh` action.
  - **New Learner (`0` completed lessons):** Topic progress displays `0 / N`, Lesson 1 is highlighted as `Current`, remaining lessons are `Locked`, and Daily Streak displays `0 days` with an encouraging prompt to complete the first lesson.
- **Loading State:**
  - Layout-preserving skeleton placeholders matching the Topic selector cards, Topic banner, side summary cards, and vertical lesson roadmap cards while initial data loads.
  - Switching topics shows a scoped skeleton only in the roadmap and side summary panel while keeping the Topic selector strip interactive and stable.
  - Submitting credentials inside the Auth Modal disables form inputs and shows an inline loading spinner on the submit button until authentication resolves.
- **Error State:**
  - Network or API failure when loading the topic catalog, selected topic roadmap, or streak displays a recoverable inline error banner (scoped to the failed region where possible) with a clear `Retry` button that refetches via TanStack Query.
  - Invalid or unknown selected topic query parameter on `/speaking` gracefully falls back to an inline "Topic not found" notice with a button to return to the first available topic.
  - If the streak endpoint fails independently while topics load, the Speaking Hub remains usable and the streak pill shows a subtle retryable fallback indicator instead of blocking the page.
  - Failed login/registration inside the Auth Modal displays an inline server error message inside the modal without closing it or losing the user's entered email.
- **Validation & Modals/Forms:**
  - **Auth Popup/Modal (`Login` / `Register` views):** Reuses existing `features/auth/` Zod validation rules (`Email` format; `Password` minimum `8` characters and matching `Confirm Password` on registration — no `FirstName`/`LastName` inputs required in MVP; `DisplayName` and avatar initials derive from the email local part by default while keeping nullable `DisplayName` and `AvatarUrl` columns ready in DB for future Google OAuth). Displays inline field-level errors, traps keyboard focus while open, closes cleanly on `Escape` or backdrop/close-button click (leaving the guest on `/speaking` with zero state corruption), and on success closes and refreshes `/speaking` to hydrate authenticated learner state.
  - **Selected Topic Storage Validation:** Unrecognized or stale `selectedTopicSlug` values in `localStorage` safely fall back to the first available topic without crashing.
  - **Locked Lesson Feedback:** `Locked` lesson cards retain the Stitch CTA label `Chuyển đến bài này ->` (`Jump to this lesson ->`). In MVP Phase 1, clicking a `Locked` lesson card or CTA (when authenticated) blocks navigation and triggers an accessible inline status hint or popover/tooltip (no disruptive blocking modal or unlock-token popup yet) stating which lesson must be completed first.
- **Responsive & Hardware Rules:**
  - **Desktop (`>= 1024px`):** Combined view — persistent left sidebar, horizontal topic selector strip, and 2-column content layout (vertical roadmap + right progress/next-up rail).
  - **Tablet (`768px–1023px`):** Collapsible navigation drawer; topic selector strip remains visible above stacked summary cards and vertical roadmap.
  - **Mobile (`< 768px`):** Renders inside the Mobile Shell (`node_10399285475417023217` / `node_14682445135170961976`) as a single combined scrollable page (no 2-step drill-down): Sticky Top Header (`h-14`, circular disabled search button, centered DailySpeak logo, compact `VI` pill + user avatar or `#0F766E` `"Đăng nhập"` pill), `3`-column mode tabs (`"Bài học"`, disabled `"Thực chiến"`, disabled `"IELTS"`), `3×2` square (`aspect-square rounded-xl p-2`) CEFR topic grid (`A1`–`C2`; `completed/total` progress bar when authenticated or `"{totalLessons} bài"` in guest mode), Topic Hero Banner, Vertical Lesson Roadmap, and stacked Progress / `Next Up` cards (or the single `"Chế độ xem trước"` Guest Preview Login card), anchored by the Sticky Bottom Navigation Bar (`"Trang chủ"` linking to `/`, `"Kỹ năng"` opening the `"4 Kỹ năng"` Bottom Sheet `node_839016989882767482`, `"Luka AI"` disabled). The Auth Modal (`node_6323169296233394346` / `node_15870154226620121281`) adapts cleanly as a responsive centered dialog/sheet on mobile viewports.
  - **Accessibility & Hardware:** No microphone or Web Speech API permissions are requested on `/speaking` (hardware prompts belong in `002-lesson-context` / `003-shadowing-practice`). Full keyboard navigation (`Tab`, `Enter`, `Space`, `Escape` for modal) and visible focus rings on topic cards, modal controls, and lesson actions; locked lesson hints are announced via `aria-describedby` or live region.

## 5. Business Rules, Edge Cases & ADR Constraints
- **BR-1 (Independent Per-Topic Sequential Unlocking):** Each topic maintains its own independent sequential unlock track. Within a topic ordered by `sortOrder` (`1..N`), Lesson `1` is always unlocked (`Current` if uncompleted, `Completed` if completed). Lesson `k` (`k > 1`) is unlocked (`Current` or `Completed`) if and only if Lesson `k - 1` is `Completed`. Completing lessons in Topic A never unlocks lessons in Topic B.
- **BR-2 (Single `Current` Lesson Per Incomplete Topic):** An incomplete topic has at most one `Current` lesson — specifically the lowest-ordered uncompleted lesson. Once all lessons (`1..N`) are `Completed`, the topic has zero `Current` lessons and enters the `Topic Completed` state.
- **BR-3 (Review Without Regression):** Re-opening a `Completed` lesson transitions to `/speaking/topics/:lessonSlug` (`002-lesson-context`) for review and MUST NOT revert the lesson's `Completed` status or re-lock subsequent lessons.
- **BR-4 (Daily Streak Calendar-Day Rule):** A streak counts consecutive local calendar days (in the learner's browser IANA timezone, fallback `UTC`) with at least one completed speaking lesson. Multiple lesson completions on the same local calendar day count as a single day toward the streak. Missing an entire local calendar day resets the active streak to `0` on the following local day.
- **BR-5 (Guest Read-Only Boundary & Unique Lesson Slugs):** Unauthenticated users may view preset topic and lesson metadata on `/speaking` only. No progress records, streak counts, or lesson workspace access are exposed without a valid JWT session. Because lesson routes use `/speaking/topics/:lessonSlug`, every `Lesson` MUST have a globally unique `lessonSlug`.
- **Edge Case 1 (Midnight & DST Timezone Rollover):** Streak boundaries are evaluated using standard IANA timezone rules (including DST transitions) against stored UTC completion timestamps so a completion at `23:55` local time and another at `00:05` the next local day count as two consecutive days, even if they share the same UTC date.
- **Edge Case 2 (Travel / Timezone Change):** Because streak is evaluated dynamically from UTC completion timestamps against the client's current IANA timezone, switching timezones recalculates consecutive local days deterministically without corrupting stored completion history.
- **Edge Case 3 (Direct URL Access to a Locked or Unauthenticated Lesson Route):** Even though `001-speaking-hub` opens the Auth Modal for guests and disables clicks on `Locked` lessons for authenticated users, if someone manually navigates to `/speaking/topics/:lessonSlug` while unauthenticated or while the lesson is locked, `002-lesson-context` (and backend enforcement) will redirect back to `/speaking` (opening Auth Modal if unauthenticated) or block locked access; `001-speaking-hub` remains consistent with server-derived status on every fetch.
- **Edge Case 4 (Auth Modal Dismiss & Post-Login Refresh):** Dismissing the Auth Modal without signing in keeps the visitor on `/speaking` in guest preview mode with their currently selected topic preserved. Signing in successfully closes the modal and refreshes `/speaking` so personal progress, Daily Streak, and unlock states are fetched cleanly with the new JWT session (and signing out clears personal state and returns `/speaking` to guest preview mode).
- **Edge Case 5 (Stale Cache After Returning From Lesson Completion):** Returning to `/speaking` from `005-ai-conversation` after completing a lesson must reflect the newly unlocked lesson, updated `completed/total` ratio, and updated Daily Streak (achieved via TanStack Query cache invalidation/refetch on focus or navigation).
- **ADR Constraints:**
  - **ADR-0001 (`draft`, `docs/decisions/0001-clean-arch-and-stack.md`):** Respects the 6-layer .NET 10 Clean Architecture backend (`Domain` / `Application` / `Infra` / `Api`), Bulletproof React frontend module boundaries (`features/speaking-hub/` with no cross-feature imports — Auth Modal composition occurs in `app/`), Contract-First OpenAPI workflow, and isolated SQLite/Docker `Testing` DB profile. Zero conflicting accepted ADRs exist in `docs/decisions/INDEX.md`.

## 6. Core Verification Scenarios (Step 6 E2E Targets)
- **E2E-1 (Authenticated Happy Path + Reload Persistence):** Signed-in learner navigates to `/speaking` (or clicks `"Bắt đầu học ngay"` from `/`), views seeded `Lessons`-track topics with CEFR tags and Daily Streak, selects Topic 2 directly on the topic grid (URL stays `/speaking`), verifies Lesson 1 is `Current` and Lesson 2+ are `Locked`, reloads the page, confirms Topic 2 and persisted states remain intact, and clicks `Start` on Lesson 1 to navigate to `/speaking/topics/:lessonSlug`.
- **E2E-2 (Negative / Locked Lesson Guard & Stale Topic Fallback):** Signed-in learner on `/speaking` clicks a `Locked` lesson card on the vertical roadmap; verify navigation is blocked and the sequential-unlock hint is displayed. Set a stale `localStorage` topic slug and verify safe fallback to the first available topic.
- **E2E-3 (Guest Preview -> In-Page Auth Modal -> Auto-Refresh & Anti-IDOR):** Unauthenticated visitor opens `/speaking`, browses topics and roadmap in read-only mode without `401` errors, clicks a lesson (or `Login`), verifies the Auth Modal opens on `/speaking` without leaving the route, submits valid credentials, verifies the modal closes and `/speaking` refreshes to show personal progress, Daily Streak, and unlocked lesson states. Additionally, verify direct unauthenticated HTTP calls to learner progress and streak endpoints return `401 Unauthorized`, and authenticated calls return only the caller's own progress/streak data.
- **E2E-4 (Daily Streak States & Timezone Boundary):** Using seeded completion timestamps for a test user on `/speaking`, verify `0 days` (no completions / expired streak), `N days` pending today (completed yesterday only), and `N days` completed today across a non-UTC IANA timezone (e.g., `Asia/Ho_Chi_Minh`) crossing a UTC midnight boundary.
