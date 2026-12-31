---
feature: 002-lesson-context
version: "1.2"
last_updated: "2026-12-31"
status: active
stitch_project_id: "projects/8363484811479868116"
stitch_screen_ids:
  - "node_14067637708176049916" # "01 Bối cảnh — DailySpeak" (Lesson Context & Tabbed Workspace Shell)
  - "node_17058421711725321767" # "01 Bối cảnh (Mobile) — DailySpeak" (Lesson Context — Mobile)
---

# Feature Specification: Lesson Context, Role Setup & Key Patterns (`002-lesson-context`)

## 1. Overview & Scope
- **Feature Type:** Full-Stack UI
- **Objective:** Provide authenticated learners with the shared 4-step Lesson Workspace shell (`/speaking/topics/:lessonSlug`) and its opening `01 Context` (`01 Bối cảnh`) tab where they inspect the lesson scenario, select their speaking role (persisted across tabs and page reloads), review communicative goals, listen to bilingual (`Target -> Native`, `en -> vi` in Phase 1) key sentence patterns via browser TTS using the lesson's `speechLocale`, and transition into `02 Shadowing` (`003-shadowing-practice`) or jump directly to `04 AI Conversation` (`005-ai-conversation`) with AI tutor **Luka**. Static UI labels remain in Frontend i18n (Vietnamese per Stitch in Phase 1).
- **In Scope:**
  - Shared Lesson Workspace shell at `/speaking/topics/:lessonSlug` rendered **inside the Persistent App Shell** (keeping the left sidebar and top header bar visible per updated Stitch design), featuring a contextual header (back button to `/speaking`, lesson title) and a 4-step tab bar (`01 Context`, `02 Shadowing`, `03 Role-Play`, `04 Conversation`) with free navigation across all 4 tabs for any unlocked lesson (`Current` or `Completed`).
  - Access guard enforcing authentication and per-topic sequential unlock rules (`001-speaking-hub` `BR-1`): unauthenticated visitors or learners attempting to open a `Locked` lesson are blocked from entering the workspace and redirected back to `/speaking` with an informative notice (or in-page Auth Modal for guests).
  - `01 Context` (`01 Bối cảnh`) view displaying:
    - Scenario Context card with bilingual scenario description and lesson metadata stats (`dialogueTurnCount`, `keyPatternCount`, `scenarioCount`).
    - Interactive 2-option Role Selector (`Chọn vai của bạn`) where the learner chooses between Role A and Role B (defaulting to Role 1 on first visit), persisting the chosen role on the backend per `(user, lesson)` so `02 Shadowing`, `03 Role-Play`, and page reloads share the same active role.
    - Numbered lesson-level Communicative Goals list (`Mục tiêu của bạn`) shared across both roles.
    - Key Sentence Patterns list (`Mẫu câu chính`) displaying natural English target sentences paired with Vietnamese meanings and per-pattern browser TTS (`SpeechSynthesis`) playback controls (play/stop, active-speaking visual state, graceful fallback when TTS is unsupported).
    - Primary action CTA (`Practice Shadowing` / `Luyện Shadowing`) advancing to the `02 Shadowing` tab, and secondary shortcut CTA (`Chat with Luka` / `Trò chuyện cùng Luka`) jumping directly to the `04 Conversation` tab.
- **Out of Scope:**
  - `02 Shadowing` drill internals (`Listen -> Mimic -> Word Match` & STT scoring — owned by `003-shadowing-practice`).
  - `03 Role-Play` scripted turn-by-turn dialogue & auto-mic flow (owned by `004-scripted-roleplay`).
  - `04 Conversation` free-form AI chat with Luka, repair phrases, and lesson completion submission (owned by `005-ai-conversation`).
  - Lesson Vocabulary tab and Memory Vault (`C6` / Phase 2).
  - Paid Cloud TTS audio streaming or audio file hosting (MVP uses client-side browser Web Speech API `SpeechSynthesis` via shared hooks in `apps/web/src/hooks/`).
  - Microphone permission requests (mic access is only requested inside `003`–`005`).

## 2. User Flows & Acceptance Criteria

### Flow 1: Entering an Unlocked Lesson & Reviewing Context
1. An authenticated learner clicks `Start`, `Continue`, or `Review` on a `Current` or `Completed` lesson in `/speaking` (or navigates directly to `/speaking/topics/:lessonSlug`).
2. The system verifies the learner's JWT session and confirms the requested lesson exists and is unlocked (`Current` or `Completed`) for that learner.
3. The workspace shell renders with the lesson title, a back link to `/speaking`, the 4-step tab bar (`01 Context` active by default), and the `01 Context` body showing the scenario summary, metadata counts, 2 selectable roles (with the learner's persisted role — or Role 1 by default — marked active), lesson goals, and key `EN -> VI` sentence patterns.

**Acceptance Criteria:**
- **AC-1:** Given an authenticated learner opening an unlocked lesson (`Current` or `Completed`) at `/speaking/topics/:lessonSlug`, when the page loads, then the 4-step Lesson Workspace shell renders with `01 Context` active, displaying the scenario description, accurate counts (`turns`, `key patterns`, `scenarios`), 2 role cards, numbered goals, and all key sentence patterns with Vietnamese translations.
- **AC-2:** Given an authenticated learner on `/speaking/topics/:lessonSlug`, when the learner clicks the back button in the header, then the app navigates back to `/speaking` preserving the lesson's parent topic selection.
- **AC-3:** Given an unauthenticated visitor navigating directly to `/speaking/topics/:lessonSlug`, when the route resolves, then the workspace does NOT load lesson content, redirects to `/speaking`, and triggers the in-page Auth Modal without showing a raw `401` crash screen.
- **AC-4:** Given an authenticated learner navigating directly via URL to a `Locked` lesson's `/speaking/topics/:lessonSlug`, when the backend rejects access as locked, then the app redirects back to `/speaking` and displays a clear non-blocking notice stating that the preceding lesson must be completed first.

### Flow 2: Role Selection & Cross-Tab / Reload Persistence
1. On `01 Context`, Role 1 is selected by default if the learner has never picked a role for this lesson.
2. The learner clicks the second role card (Role 2).
3. The UI immediately highlights Role 2 (optimistic feedback) and persists the role selection to the backend for `(currentUser, lesson)`.
4. When the learner switches to `02 Shadowing`, `03 Role-Play`, or `04 Conversation` — or reloads the browser — Role 2 remains the active role for the lesson.

**Acceptance Criteria:**
- **AC-5:** Given an authenticated learner visiting a lesson for the first time, when `01 Context` loads, then Role 1 is selected by default with a visible active check indicator.
- **AC-6:** Given an authenticated learner who selects Role 2 on `01 Context`, when the selection succeeds and the learner reloads `/speaking/topics/:lessonSlug` or switches to `02 Shadowing` / `03 Role-Play`, then Role 2 remains selected as the active role.
- **AC-7:** Given a backend or network error while persisting a role change, when the request fails, then the UI reverts to the previous confirmed role and displays a recoverable inline error toast/banner with retry affordance.

### Flow 3: Key Sentence Pattern TTS Playback
1. On `01 Context`, each key sentence pattern card displays the English phrase, Vietnamese translation, and a speaker (`volume_up`) button.
2. The learner clicks the speaker button on Pattern 1.
3. The shared browser TTS hook (`SpeechSynthesis`) speaks the English sentence aloud and shows an active-speaking indicator on Pattern 1.
4. Clicking the same button while speaking stops playback; clicking Pattern 2 while Pattern 1 is playing cancels Pattern 1 immediately and starts speaking Pattern 2.

**Acceptance Criteria:**
- **AC-8:** Given a browser supporting Web Speech API `SpeechSynthesis`, when the learner clicks the speaker button on a key pattern, then `phraseTarget` is spoken via `SpeechSynthesis` using the lesson's `speechLocale` (`en-US` in Phase 1) and the button displays an active playing state until speech finishes or is stopped.
- **AC-9:** Given Pattern 1 is currently playing audio, when the learner clicks Pattern 2's speaker button, then Pattern 1 playback is cancelled immediately and Pattern 2 begins playing without overlapping audio.
- **AC-10:** Given a browser where `SpeechSynthesis` is unavailable, when `01 Context` loads, then the page remains fully usable, speaker buttons are disabled with an accessible tooltip/notice indicating browser audio playback is unsupported, and no unhandled exception is thrown.

### Flow 4: Free Tab Navigation & Action Shortcuts
1. From `01 Context`, the learner can click any of the 4 workspace tabs (`01 Context`, `02 Shadowing`, `03 Role-Play`, `04 Conversation`) freely.
2. Clicking the primary CTA (`Practice Shadowing` / `Luyện Shadowing`) switches the active workspace tab to `02 Shadowing` carrying the active `selectedRole`.
3. Clicking the secondary CTA (`Chat with Luka` / `Trò chuyện cùng Luka`) switches the active workspace tab directly to `04 Conversation` carrying the active `selectedRole`.

**Acceptance Criteria:**
- **AC-11:** Given an authenticated learner on `01 Context` of an unlocked lesson, when the learner clicks `Practice Shadowing` or the `02 Shadowing` tab, then the workspace transitions to `02 Shadowing` with the currently selected role active.
- **AC-12:** Given an authenticated learner on `01 Context` of an unlocked lesson, when the learner clicks `Chat with Luka` or the `04 Conversation` tab, then the workspace transitions directly to `04 Conversation` with the currently selected role active.
- **AC-13:** Given an authenticated learner switching between tabs (`01`–`04`) and reloading the page, when the active tab is represented in URL state (e.g., query param or sub-route), then the active tab state behaves predictably and active TTS playback stops automatically upon leaving `01 Context`.

## 3. System Impact Map
*(Conceptual impact only — exact wire schemas belong in `contracts/openapi.yaml` and DDL in `docs/specs/_shared/db-design.md` at Step 3 Phase Freeze.)*

| Layer | Affected Area / Capability | Notes |
| :--- | :--- | :--- |
| **Frontend** | Shared Lesson Workspace route & shell at `/speaking/topics/:lessonSlug` (`apps/web/src/app/routes/`), `features/lesson-context/` components (Workspace header & 4-tab bar, Scenario Context card, 2-card Role Selector, Goals list, Key Patterns list with TTS button, Bottom action bar), and shared browser TTS hook (`apps/web/src/hooks/use-speech-synthesis.ts`). | Strictly obeys Bulletproof React unidirectional flow (`shared -> features -> app`); hardware/Web Speech API hook MUST live in `apps/web/src/hooks/`, never inside `features/lesson-context/api/`. |
| **API Capabilities** | 1) Get unlocked lesson context detail by `lessonSlug` (language-neutral `targetLanguageCode`, `nativeLanguageCode`, `speechLocale`, `proficiencyLevel`, `*Target`/`*Native` scenario metadata, counts, 2 roles, ordered goals, ordered key patterns with nullable `phoneticText`, learner's current `selectedRoleId` and lesson status); 2) Update authenticated learner's `selectedRoleId` for a lesson. | Defined formally in `contracts/openapi.yaml` during Phase Freeze (Step 3). Returns `401` if unauthenticated, `403` if lesson is `Locked`, `404` if `lessonSlug` does not exist. |
| **Persistent Entities** | `SpeakingLesson` (extended with `ScenarioTarget`/`ScenarioNative` context fields), `SpeakingLessonRoles` (2 ordered roles per lesson with `*Target`/`*Native` titles & descriptions), `SpeakingLessonGoals` (ordered communicative goals), `SpeakingLessonKeyPatterns` (ordered `PhraseTarget`, nullable `PhoneticText`, `MeaningNative`), and `UserLessonProgress` (stores `SelectedRoleId` per `(UserId, LessonId)` even before lesson completion). | Formal tables, foreign keys, and seeded content for all 18 MVP lessons defined in `docs/specs/_shared/db-design.md` during Phase Freeze (Step 3). |
| **AuthN / AuthZ** | Authenticated `USER` / `ADMIN` JWT session required (`[Authorize]`). Backend derives `userId` strictly from JWT `sub` claim (anti-IDOR) and re-evaluates sequential unlock eligibility (`BR-1`) server-side on every lesson fetch and role update so `Locked` lessons cannot be bypassed via direct API calls. | Inherits `BaseApiController` `[Authorize]` default. |

## 4. Required UI States
- **Populated Data:**
  - **Desktop (`>= 1024px`):** Clean centered workspace column below the persistent lesson header and 4-step tab bar (`01 Bối cảnh`, `02 Shadowing`, `03 Role-play`, `04 Trò chuyện`). Top section displays Scenario Context + inline metadata stats (`8 lượt thoại · 3 mẫu câu · 2 tình huống`), followed by a 2-column Role Selector grid (active card highlighted with primary border & checkmark), numbered Goals list, Key Sentence Patterns stack (EN primary + VI secondary + right-aligned speaker button), and bottom dual-CTA bar (`Luyện Shadowing` primary + `Trò chuyện cùng Luka` secondary).
- **Empty State:**
  - If a lesson has zero optional goals or key patterns configured (defensive edge case), the corresponding section gracefully hides or displays a minimal placeholder rather than breaking layout.
  - Unknown `lessonSlug` (`404`) displays an inline "Lesson not found" empty/error card with a one-click `Back to Speaking Hub` CTA.
- **Loading State:**
  - Layout-preserving skeleton placeholders for the header title, scenario banner, 2 role cards, goal rows, and key pattern rows while lesson context data loads.
  - Role selection uses immediate optimistic highlight with a subtle saving indicator (without blocking interaction across the rest of the page).
- **Error State:**
  - Network/server failure loading lesson context renders a recoverable inline error banner with `Retry` (TanStack Query refetch) and `Back to Speaking Hub` actions.
  - `403 Forbidden` (attempting to access a `Locked` lesson) redirects cleanly to `/speaking` with an informative toast/notice explaining sequential unlock.
  - Failed role-selection save reverts the active role highlight and displays a non-blocking error toast with retry affordance.
- **Validation & Modals/Forms:**
  - Backend validates that `selectedRoleId` belongs to the requested `lessonSlug` (rejects mismatched/unknown role IDs with `400 Bad Request`).
  - No modal forms are introduced in `002-lesson-context`.
- **Responsive & Hardware Rules:**
  - **Desktop (`>= 1024px`) & Tablet (`768px–1023px`):** 2-column role selector cards side-by-side; full 4-tab bar with step numbers and labels; dual CTAs side-by-side.
  - **Mobile (`< 768px`):** Renders inside the Mobile Shell (`node_17058421711725321767`) with Sticky Top Header + Sticky 3-tab Bottom Navigation Bar (`"4 Kỹ năng"` Bottom Sheet accessible via `"Kỹ năng"`). Shows `CEFR · Lesson` eyebrow (`"A1 · Bài 1"`) + contextual back header, horizontally wrapping/scrollable `01`–`04` step pills, stacked 1-column role cards, numbered goals, key patterns, and stacked/touch-friendly (`>= 44px`) bottom CTAs.
  - **Hardware / Accessibility:** Uses browser `SpeechSynthesis` only (no microphone permission prompt). Full keyboard support (`Tab`, `Enter`, `Space`, arrow keys for role radio group using `role="radiogroup"` / `aria-checked`, `aria-pressed` on TTS playback buttons), and automatic `SpeechSynthesis.cancel()` on unmount or tab change.

## 5. Business Rules, Edge Cases & ADR Constraints
- **BR-1 (Server-Side Unlock Enforcement):** A learner may load or update role preferences on `/speaking/topics/:lessonSlug` if and only if the lesson's derived status in `001-speaking-hub` is `Current` or `Completed`. Direct URL or API access to a `Locked` lesson MUST be rejected (`403 Forbidden`) by the backend.
- **BR-2 (Default Role & Cross-Tab Single Source of Truth):** Every lesson defines exactly 2 selectable roles (`Role 1`, `Role 2`). If the learner has not explicitly selected a role for a lesson, the system defaults to `Role 1`. Updating the role on `01 Context` (or later in `03 Role-Play`) updates the single persisted `(userId, lessonId) -> selectedRoleId` preference shared across all 4 tabs.
- **BR-3 (Free Intra-Lesson Tab Switching):** Once a lesson is unlocked, learners may freely switch among `01 Context`, `02 Shadowing`, `03 Role-Play`, and `04 Conversation` in any order (including jumping directly to `04 Conversation` with Luka). Sequential locking applies strictly between lessons within a topic, never between tabs inside an unlocked lesson.
- **BR-4 (Review Without Progress Regression):** Entering a `Completed` lesson and changing its `selectedRoleId` MUST NOT revert its `Completed` status, clear `FirstCompletedAtUtc`, or re-lock subsequent lessons in the topic.
- **BR-5 (AI Tutor Branding):** The MVP AI tutor name is locked as **Luka** across `002-lesson-context` through `005-ai-conversation` (resolving PRD §8 Open Decision).
- **Edge Case 1 (Rapid Role Switching):** Rapidly toggling Role 1 -> Role 2 -> Role 1 cancels or supersedes in-flight mutations cleanly so the final persisted role always matches the learner's latest click.
- **Edge Case 2 (TTS Cleanup on Navigation):** Leaving `01 Context` (switching tabs, clicking Back to `/speaking`, or closing the view) immediately cancels any active `SpeechSynthesis` utterance so audio never bleeds into `02 Shadowing` or `03 Role-Play` microphone capture.
- **Edge Case 3 (Invalid Role ID Submission):** Submitting a `selectedRoleId` that belongs to a different lesson (or does not exist) returns `400 Bad Request` and leaves the learner's existing selection unchanged.
- **ADR Constraints:**
  - **ADR-0001 (`draft`, `docs/decisions/0001-clean-arch-and-stack.md`):** Adheres to the 6-layer .NET 10 Clean Architecture backend, Bulletproof React frontend boundaries (`features/lesson-context/` with Web Speech API isolated in `src/hooks/`), and Contract-First Phase Freeze. Zero conflicting accepted ADRs exist in `docs/decisions/INDEX.md`.

## 6. Core Verification Scenarios (Step 6 E2E Targets)
- **E2E-1 (Happy Path + Role Selection Reload Persistence):** Authenticated learner opens an unlocked lesson from `/speaking`, verifies `01 Context` renders scenario, metadata stats, 2 roles (Role 1 default), goals, and EN/VI key patterns; clicks Role 2, reloads `/speaking/topics/:lessonSlug`, verifies Role 2 remains selected, clicks `Practice Shadowing` to enter `02 Shadowing`, and verifies `Chat with Luka` switches directly to `04 Conversation`.
- **E2E-2 (Negative / Locked Lesson & Invalid Slug Guard):** Authenticated learner navigates directly to a `Locked` lesson's `/speaking/topics/:lessonSlug`; verify backend returns `403` and frontend redirects to `/speaking` with sequential-unlock notice. Navigate to `/speaking/topics/non-existent-slug` and verify recoverable `404` not-found UI with `Back to Speaking Hub`.
- **E2E-3 (Security / AuthZ & Anti-IDOR):** Unauthenticated request to lesson context or role-update endpoints returns `401 Unauthorized` and browser redirects to `/speaking` with Auth Modal; authenticated learner submitting a `selectedRoleId` from another lesson receives `400 Bad Request` and persisted state remains unchanged.
