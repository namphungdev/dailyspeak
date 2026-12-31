---
feature: 004-scripted-roleplay
version: "1.2"
last_updated: "2026-12-31"
status: active
stitch_project_id: "projects/8363484811479868116"
stitch_screen_ids:
  - "node_4300084446987014693" # "03 Role-play — DailySpeak" (Scripted Turn-Based Role-Play — Idle/Ready)
  - "node_4461643056372851234" # "03 Role-play (Đang chạy) — DailySpeak" (Scripted Turn-Based Role-Play — Active Running State)
  - "node_6706102259700813323" # "03 Role-play (Chờ ghi âm) — DailySpeak" (Scripted Turn-Based Role-Play — Waiting for Learner Recording)
  - "node_9245151127014305732" # "03 Role-play (Mobile) — DailySpeak" (Idle/Ready — Mobile)
  - "node_1320095139336265681" # "03 Role-play (Đang chạy · Mobile) — DailySpeak" (Active Running — Mobile)
  - "node_11834913502853475891" # "03 Role-play (Chờ ghi âm · Mobile) — DailySpeak" (Waiting for Recording — Mobile)
---

# Feature Specification: Scripted Turn-Based Role-Play (`004-scripted-roleplay`)

## 1. Overview & Scope
- **Feature Type:** Full-Stack UI
- **Objective:** Let authenticated learners perform the lesson's scripted alternating dialogue inside the `03 Role-Play` tab of `/speaking/topics/:lessonSlug`, choosing either role (synced with `01 Context`), speaking their highlighted lines via explicit guided turn-by-turn recording (`"Ghi âm lượt của bạn"`) while the partner role plays back via TTS using the lesson's `speechLocale` (`en-US` in Phase 1), and persisting their Role-Play completion state to the backend before moving into free-form AI conversation (`005-ai-conversation`). Static UI labels remain in Frontend i18n (Vietnamese per Stitch in Phase 1).
- **In Scope:**
  - Alternating dialogue script view reusing the lesson's ordered `SpeakingLessonTurn` script (`003-shadowing-practice`) and the learner's persisted `selectedRoleId` (`002-lesson-context`).
  - Inline 2-option Role Switcher (`Vai của bạn`) showing Role 1 and Role 2; **disabled while a Role-Play session is actively running or paused mid-run** and enabled when idle/stopped/completed (updates persisted `selectedRoleId` on change).
  - Concise helper copy and highlighted chat bubbles differentiating learner turns (`Bạn · X`) from partner turns (`<PartnerRole> · Y`).
  - Per-bubble controls: on-demand Vietnamese `translate` toggle and `volume_up` TTS replay button (when idle or paused/stopped).
  - Guided turn-by-turn Role-Play runner triggered by `Start Role-Play` (`"Bắt đầu đóng vai"`):
    - **Partner turns:** Automatically play aloud via shared `useSpeechSynthesis` hook with an active-speaking cue, then advance to the next turn.
    - **Learner turns (Waiting-for-Recording -> Recording):** When a turn belongs to the learner, the runner enters the **`waitingForRecord` (`"Chờ ghi âm"`)** state displaying `"Ghi âm lượt của bạn"` (`mic`), `"Tạm dừng"` (`pause`), turn counter `"LƯỢT X/N"`, and `"Bỏ qua"` (`skip_next`) so microphone capture starts strictly on an explicit user tap (ensuring reliability across Mobile Safari/iOS and Desktop). Once tapped, `useSpeechRecognition` opens (`ĐANG NGHE`) in `continuous = true` mode with a **silence grace timer (`~2.0–2.5s`)** and manual **`Done turn` (`"Xong lượt"`)** / `Skip` control so multi-sentence learner turns are never cut off mid-thought; shows lightweight non-blocking word-match feedback on the bubble (reusing normalized comparison from `003-shadowing-practice`) and advances to the next turn.
    - Active runner controls include **`Pause` (`"Tạm dừng"`)** / **`Stop` (`"Dừng"`)** to halt TTS/STT cleanly (`Stop` resets the run and unlocks the Role Switcher).
  - Persisting Role-Play completion state to the backend once the learner finishes the final turn (recording which role was completed, completion timestamp, and summary counts — **zero raw audio stored**), displaying a persisted completion badge on reload and offering `Replay` (`Đóng vai lại`) and `Chat with Luka` (`Trò chuyện cùng Luka` -> `04 Conversation`).
- **Out of Scope:**
  - Persisting raw audio recordings or streaming audio to backend/cloud storage.
  - Marking the entire **Lesson** as `Completed`, unlocking the next lesson in `/speaking`, or incrementing the **Daily Streak** (those remain strictly owned by `005-ai-conversation`).
  - Allowing mid-session role switching without stopping the active run.
  - Unscripted AI replies or free-form dialogue generation (owned by `005-ai-conversation`).
  - Paid Cloud TTS/STT or acoustic phoneme scoring (MVP uses browser Web Speech API via shared hooks in `apps/web/src/hooks/`).

## 2. User Flows & Acceptance Criteria

### Flow 1: Entering `03 Role-Play` & Switching Roles While Idle
1. An authenticated learner switches to the `03 Role-Play` tab (from `02 Shadowing` completion or freely via the 4-step tab bar) on an unlocked lesson at `/speaking/topics/:lessonSlug`.
2. The screen loads the dialogue turns, the learner's persisted `selectedRoleId` (from `002-lesson-context`), and any prior persisted Role-Play completion status for that lesson.
3. The learner sees the Role Switcher (`Vai của bạn`) with their active role selected, all turns rendered with the learner's turns highlighted (`Bạn · X`) and partner turns labeled with the opposite role (`<PartnerRole> · Y`), per-bubble `translate` and `volume_up` buttons, and the `Start Role-Play` button.
4. While idle (not running), the learner selects the other role in the Role Switcher.
5. The UI persists the updated `selectedRoleId` via the `002-lesson-context` role-update capability and immediately re-highlights the opposite set of dialogue bubbles as `You`.

**Acceptance Criteria:**
- **AC-1:** Given an authenticated learner opening `03 Role-Play` on an unlocked lesson, when the tab loads, then the inline Role Switcher reflects the same `selectedRoleId` persisted on `01 Context`, only turns matching that role are highlighted as `You`, and all bubbles provide working `translate` and `volume_up` controls.
- **AC-2:** Given the Role-Play session is idle (not started or stopped), when the learner selects the opposite role in the Role Switcher, then the role updates on the backend, dialogue bubble highlights swap immediately to the newly selected role, and navigating back to `01 Context` (or reloading) reflects the newly selected role.
- **AC-3:** Given a learner who has previously completed Role-Play for this lesson, when `03 Role-Play` loads or reloads, then a persisted Role-Play completion indicator (showing completed status / completed role(s)) is visible.

### Flow 2: Guided Turn-by-Turn Role-Play Run & Locked Role Switcher
1. The learner clicks `Start Role-Play` (`"Bắt đầu đóng vai"`) — explicit user gesture initializing the session.
2. The inline Role Switcher becomes **disabled** until the learner completes the run or stops/resets it.
3. The session progresses sequentially from Turn 1 to Turn `N`:
   - On a **partner turn**: TTS speaks the line automatically while highlighting the active bubble; once playback ends, it advances to the next turn.
   - On a **learner turn**: TTS is ensured stopped, and the bottom control bar enters the **`waitingForRecord` (`"Chờ ghi âm"`)** state displaying **`"Ghi âm lượt của bạn"`** (`mic`), **`"Tạm dừng"`** (`pause`), **`"LƯỢT X/N"`**, and **`"Bỏ qua"`** (`skip_next`). When the learner taps `"Ghi âm lượt của bạn"`, the microphone opens (`ĐANG NGHE`). Once speech ends (or the learner clicks `Done turn` / `"Bỏ qua"`), a lightweight inline word-match indicator renders on the bubble (non-blocking, even if `< 70%`) and the session advances to the next turn.
4. If the learner clicks `Pause` (`"Tạm dừng"`) or `Stop` (`"Dừng"`) mid-session, TTS and STT terminate immediately; `Stop` returns the session to idle state and re-enables the Role Switcher.

**Acceptance Criteria:**
- **AC-4:** Given an authenticated learner who clicks `Start Role-Play`, when the run is active (`partnerPlaying`, `waitingForRecord`, or `learnerListening`), then the inline Role Switcher is disabled and cannot change roles until the learner stops/resets or completes the final turn.
- **AC-5:** Given a running session transitioning from a partner turn to a learner turn, when partner TTS finishes, then TTS stops cleanly and the session enters the `waitingForRecord` (`"Chờ ghi âm"`) state showing `"Ghi âm lượt của bạn"`, `"Tạm dừng"`, `"LƯỢT X/N"`, and `"Bỏ qua"`; tapping `"Ghi âm lượt của bạn"` opens microphone capture on the learner's highlighted turn.
- **AC-6:** Given a learner turn finishes speaking with `< 70%` or `>= 70%` match ratio, when capture ends, then lightweight match feedback displays on that bubble (e.g., `Matched X/Y` with green style at `>= 70%` or neutral style at `< 70%`) and the session advances to the next turn without hard-blocking.
- **AC-7:** Given an active Role-Play session, when the learner clicks `Stop` (or exits/stops from `Pause`), then both `SpeechSynthesis` and `SpeechRecognition` terminate immediately, the runner resets to ready state, and the Role Switcher is re-enabled.

### Flow 3: Role-Play Completion Persistence & Transition to `04 Conversation`
1. When the final turn (`N/N`) completes (spoken, marked done, or skipped), the runner stops cleanly, unlocks the Role Switcher, and submits a Role-Play completion record to the backend for `(currentUser, lesson, selectedRoleId)` with summary turn metrics (no raw audio or raw transcripts required for persistence).
2. On success, the UI updates the persisted completion badge and shows a completion summary banner with `Replay` (`Đóng vai lại`) and `Chat with Luka` (`Trò chuyện cùng Luka`) CTAs.
3. Completing Role-Play does **NOT** mark the overall lesson `Completed` in `/speaking` and does **NOT** increment Daily Streak (owned by `005-ai-conversation`).

**Acceptance Criteria:**
- **AC-8:** Given the learner finishes the final turn (`N/N`) of a Role-Play run, when completion submits successfully to the backend, then the completion badge persists across full page reloads, the Role Switcher re-enables, and the learner sees `Replay` and `Chat with Luka` CTAs.
- **AC-9:** Given the learner completes Role-Play on a lesson whose overall status is `Current`, when the learner returns to `/speaking`, then the lesson remains `Current` (next lesson remains `Locked`) and Daily Streak is unchanged until `005-ai-conversation` completes the lesson.
- **AC-10:** Given the completion API call fails (network/server error), when the final turn ends, then the UI shows a non-blocking inline error banner with a `Retry Save` button without erasing the local run summary.

### Flow 4: Mic Denial, No-Speech & Unsupported Browser Fallback
1. If browser `SpeechRecognition` is unavailable or microphone permission is denied (`not-allowed`), the UI displays a clear non-blocking banner advising Chrome/Edge or enabling mic permissions.
2. During a learner turn when STT is unavailable, denied, or returns `no-speech`, the learner sees manual `Skip turn` / `Mark turn done` (and `Retry mic` when permitted) controls so the Role-Play session can still progress smoothly and record completion.

**Acceptance Criteria:**
- **AC-11:** Given a browser lacking `SpeechRecognition` or with denied microphone permission, when the learner starts Role-Play, then partner lines still play via TTS, a non-blocking notice explains the mic fallback, and manual `Mark turn done` / `Skip turn` controls allow completing the entire run cleanly.
- **AC-12:** Given a learner turn ends with `no-speech`, when capture closes, then the bubble shows a brief inline prompt offering `Retry` or `Skip turn` without silently skipping the turn or throwing an unhandled error.

## 3. System Impact Map
*(Conceptual impact only — exact wire schemas belong in `contracts/openapi.yaml` and DDL in `docs/specs/_shared/db-design.md` at Step 3 Phase Freeze.)*

| Layer | Affected Area / Capability | Notes |
| :--- | :--- | :--- |
| **Frontend** | `features/scripted-roleplay/` inside the shared `/speaking/topics/:lessonSlug` Lesson Workspace shell (inline Role Switcher with running-lock, alternating highlighted dialogue bubble list with per-bubble translate & replay, auto-advancing turn runner state machine, lightweight inline match badge, completion banner, Start/Stop footer). Reuses shared hooks `apps/web/src/hooks/use-speech-synthesis.ts`, `apps/web/src/hooks/use-speech-recognition.ts`, and pure word-match helper (located in `src/utils/` so features never cross-import). | Strictly obeys Bulletproof React unidirectional flow (`shared -> features -> app`); zero cross-feature imports between `features/scripted-roleplay/` and `features/shadowing-practice/` or `features/lesson-context/`. |
| **API Capabilities** | 1) Reuses `002-lesson-context` role-update endpoint (`selectedRoleId`); 2) Reuses `003-shadowing-practice` read-only dialogue turns endpoint; 3) **New:** Record Role-Play completion for `(lessonSlug, roleId, completedTurnCount, totalTurnCount, skippedTurnCount, avgMatchPercent?)`; 4) **New (or merged into lesson context/state):** Read persisted Role-Play completion status (`isCompleted`, `completedRoleIds`, `lastCompletedAtUtc`, `runCount`). | Defined formally in `contracts/openapi.yaml` at Step 3 Phase Freeze. Returns `401` unauthenticated, `403` if lesson is `Locked`, `400` if `roleId` does not belong to the lesson or counts are invalid, `404` if `lessonSlug` not found. |
| **Persistent Entities** | `UserRolePlayCompletions` (keyed uniquely by `(UserId, LessonId, RoleId)` storing `FirstCompletedAtUtc`, `LastCompletedAtUtc`, `RunCount`, `LastCompletedTurnCount`, `LastTotalTurnCount`, `LastSkippedTurnCount`, `LastAvgMatchPercent`). Reuses `SpeakingLessonTurns`, `SpeakingLessonRoles`, and `UserLessonProgress` (`SelectedRoleId`). | Formal schema and indexes defined in `docs/specs/_shared/db-design.md` during Phase Freeze. |
| **AuthN / AuthZ** | Authenticated `USER` / `ADMIN` JWT session required (`[Authorize]`). Backend derives `userId` strictly from JWT `sub` claim (anti-IDOR), validates `roleId` belongs to `lessonSlug`, and enforces sequential unlock (`BR-1` from `001`/`002`) server-side on every read and completion write. | Inherits `BaseApiController` `[Authorize]` default. |

## 4. Required UI States
- **Populated Data:**
  - Centered dialogue column inside the shared Lesson Workspace shell (`03 Role-play` tab active).
  - Header row (`Đóng vai`), segmented 2-option Role Switcher (`Vai của bạn`), concise instruction text, alternating dialogue bubbles (learner turns highlighted with primary container tint & `Bạn · X` label; partner turns neutral with `<PartnerRole> · Y` label), active-turn animated outline/indicator during playback or listening, per-bubble `translate` & `volume_up` icons, and bottom primary CTA (`"Bắt đầu đóng vai"` when idle; `"Ghi âm lượt của bạn"` + `"Tạm dừng"` + `"LƯỢT X/N"` + `"Bỏ qua"` in `waitingForRecord`; `"Dừng"` / `"Xong lượt"` when recording).
- **Empty State:**
  - Defensive fallback when a lesson returns zero dialogue turns: inline notice (*"Dialogue script is not yet available for this lesson."*) with actions to return to `01 Context` or open `04 Conversation`.
- **Loading State:**
  - Layout-preserving skeletons for the role switcher and alternating dialogue bubbles while lesson turns & Role-Play completion status load.
  - Inline spinner on completion save after the final turn without hiding the run summary.
- **Error State:**
  - Script load error shows a recoverable inline banner with `Retry`.
  - Role-switch save failure reverts the role selection and shows a non-blocking toast with retry.
  - Completion save failure displays a recoverable banner with `Retry Save`.
  - `403 Forbidden` (direct access to a `Locked` lesson) redirects to `/speaking` with sequential-unlock notice.
- **Validation & Modals/Forms:**
  - No modal dialogs or free-text forms.
  - Backend validates `roleId` belongs to the lesson and summary counts are bounded (`0 <= completedTurnCount <= totalTurnCount`, `0 <= skippedTurnCount <= totalTurnCount`, `0 <= avgMatchPercent <= 100`).
- **Responsive & Hardware Rules:**
  - **Desktop (`>= 1024px`) & Tablet (`768px–1023px`):** Centered readable conversation column (`max-w` comfortable line length) with inline role switcher and sticky bottom Start/Stop bar.
  - **Mobile (`< 768px`):** Renders inside the Mobile Shell (`node_9245151127014305732`, `node_1320095139336265681`, `node_11834913502853475891`) with Sticky Top Header + Sticky 3-tab Bottom Navigation Bar (`"4 Kỹ năng"` Bottom Sheet via `"Kỹ năng"`). Full-width bubbles, horizontally balanced role switcher segments with `>= 44px` tap targets, smooth auto-scroll of the active bubble, and sticky bottom bar (`"Bắt đầu đóng vai"` / `"Ghi âm lượt của bạn"` + `"Tạm dừng"` + `"Bỏ qua"`) with safe-area padding.
  - **Hardware & Accessibility:** Audio/mic session starts strictly on explicit click of `Start Role-Play`. Strict TTS/STT mutual exclusion (`SpeechSynthesis.cancel()` before opening `SpeechRecognition`). Live region (`aria-live="polite"`) announces turn transitions (`Partner speaking`, `Your turn — listening`, `Role-play completed`). Leaving the tab, navigating away, or unmounting immediately cancels TTS and aborts STT.

## 5. Business Rules, Edge Cases & ADR Constraints
- **BR-1 (Role Switcher Locked During Active Session):** While a Role-Play session is actively running (`partnerPlaying`, `waitingForRecord`, `learnerListening`, or `turnTransition`), the Role Switcher MUST be disabled. Switching roles is allowed only in `idle`, `stopped`, or `completed` states.
- **BR-2 (Role Preference Sync):** Changing roles while idle updates the same persisted `(userId, lessonId) -> selectedRoleId` owned by `002-lesson-context`, ensuring `01 Context` and `03 Role-Play` never drift out of sync.
- **BR-3 (Role-Play Completion ≠ Lesson Completion):** Completing `03 Role-Play` persists a `UserRolePlayCompletion` record per `(userId, lessonId, roleId)` so learners can track completing Role 1 and/or Role 2 independently. It MUST NOT mark the parent lesson `Completed`, unlock the next lesson, or affect Daily Streak (`005-ai-conversation` owns final lesson completion).
- **BR-4 (Explicit Mic Start, Silence Grace & No Raw Audio):** Learner turns wait in `waitingForRecord` (`"Chờ ghi âm"`) until the learner explicitly taps `"Ghi âm lượt của bạn"` (or `"Bỏ qua"`). Once started, learner turns use `continuous = true` STT with a `2.0–2.5s` silence grace timer plus explicit `Done turn` (`"Xong lượt"`) and `Skip turn` (`"Bỏ qua"`) controls so brief pauses between sentences do not prematurely end the turn. Every learner turn advances upon completion (showing lightweight inline match feedback without blocking `< 70%`) or via manual `Done turn` / `Skip turn`. Zero raw audio or raw STT transcripts are persisted to the backend.
- **BR-5 (Re-Running Without Regression):** Replaying a previously completed Role-Play increments `RunCount` and updates `LastCompletedAtUtc` while preserving `FirstCompletedAtUtc` and never clearing completion for the opposite role.
- **Edge Case 1 (Auto-Scroll Active Turn):** As turns auto-advance in a long dialogue (e.g., 8+ turns), the active bubble scrolls smoothly into view without jarring jumps when the user manually pauses/stops.
- **Edge Case 2 (Switching Tabs Mid-Session):** Switching to `01 Context`, `02 Shadowing`, `04 Conversation`, or Back to `/speaking` mid-session immediately stops TTS, aborts STT, and resets the runner to idle (no ghost mic/audio running in background).
- **Edge Case 3 (First Turn Belongs to Partner vs Learner):** If Turn 1 belongs to the learner's selected role, clicking `Start Role-Play` enters `waitingForRecord` (`"Chờ ghi âm"`) immediately on Turn 1; if Turn 1 belongs to the partner role, clicking `Start Role-Play` starts partner TTS first and enters `waitingForRecord` on Turn 2 once TTS finishes.
- **Edge Case 4 (TTS `onend` Reliability Across Browsers):** Include a safe timeout/manual `Next` safeguard so if a browser's `SpeechSynthesis` fails to fire `onend`, the Role-Play session never deadlocks permanently.
- **Edge Case 5 (All Turns Skipped):** Even if the learner skips all of their turns due to mic unavailability, finishing the final turn records the completion with accurate `skippedTurnCount` so the learner is never blocked from completing the run.
- **ADR Constraints:**
  - **ADR-0001 (`draft`, `docs/decisions/0001-clean-arch-and-stack.md`):** Respects 6-layer .NET 10 Clean Architecture, Bulletproof React no-cross-feature-import rule (shared word-match helper in `src/utils/` and Web Speech hooks in `src/hooks/`), zero raw audio persistence, and Contract-First Phase Freeze. Zero conflicting accepted ADRs exist in `docs/decisions/INDEX.md`.

## 6. Core Verification Scenarios (Step 6 E2E Targets)
- **E2E-1 (Happy Path — Guided Turn-by-Turn Role-Play + Reload Persistence):** Authenticated learner opens `03 Role-Play` on an unlocked lesson, clicks `Start Role-Play`, verifies Role Switcher is disabled while active, completes alternating partner TTS + explicit `"Ghi âm lượt của bạn"` mocked learner STT turns through the final turn, verifies Role-Play completion persists to backend and survives full page reload (while parent lesson in `/speaking` remains `Current` and streak is unchanged), and clicks `Chat with Luka` to enter `04 Conversation`.
- **E2E-2 (Negative / Role Switch Sync, Stop Unlocks Switcher & Mic Fallback):** Start Role-Play, verify Role Switcher is disabled, click `Stop` (or `Pause` -> `Stop`), verify mic/TTS stop and Role Switcher re-enables, switch to Role 2 and confirm bubble highlights flip and persist back on `01 Context`. Simulate missing `SpeechRecognition` / `not-allowed` error and verify manual `Mark turn done` / `Skip turn` (`"Bỏ qua"`) completes the run cleanly.
- **E2E-3 (Security / AuthZ, Anti-IDOR & Validation):** Unauthenticated request to the Role-Play completion endpoint returns `401 Unauthorized`; authenticated request for a `Locked` lesson returns `403 Forbidden`; submitting a `roleId` from another lesson or out-of-range counts (`completedTurnCount > totalTurnCount`) returns `400 Bad Request`.
