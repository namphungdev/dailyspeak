---
feature: 003-shadowing-practice
version: "1.2"
last_updated: "2026-12-31"
status: active
stitch_project_id: "projects/8363484811479868116"
stitch_screen_ids:
  - "node_4872596681793539985" # "02 Shadowing (Nghe mẫu) — DailySpeak" (Active turn state: Listen)
  - "node_1033016110339727190" # "02 Shadowing (Nhại theo) — DailySpeak" (Active turn state: Mimic / Recording)
  - "node_12730077910022565132" # "02 Shadowing (So Khớp) — DailySpeak" (Active turn state: Word Match)
  - "node_14382998557410701163" # "02 Shadowing (Nghe mẫu · Mobile) — DailySpeak" (Listen — Mobile)
  - "node_11317886620601461049" # "02 Shadowing (Nhại theo · Mobile) — DailySpeak" (Mimic — Mobile)
  - "node_691697684984642215" # "02 Shadowing (So Khớp · Mobile) — DailySpeak" (Word Match — Mobile)
---

# Feature Specification: Turn-by-Turn Shadowing Practice (`003-shadowing-practice`)

## 1. Overview & Scope
- **Feature Type:** Full-Stack UI *(read-only backend dialogue script API + client-side shadowing drill state machine)*
- **Objective:** Guide authenticated learners through an ordered, turn-by-turn shadowing drill (`1. Listen -> 2. Mimic -> 3. Word Match`) inside the `02 Shadowing` tab of `/speaking/topics/:lessonSlug`, practicing every dialogue turn across both roles to build ear familiarity and spoken fluency with immediate, non-punitive feedback before advancing to `03 Role-Play` (`004-scripted-roleplay`).
- **Note on Stitch Visual Contract:** The 3 attached Stitch screens (`Nghe mẫu`, `Nhại theo`, `So Khớp`) represent **3 interactive states of the single active turn frame** inside the `02 Shadowing` tab — not 3 separate routes.
- **In Scope:**
  - Read-only loading of the lesson's ordered dialogue turns (both roles, ascending `1..N`, `textTarget`, nullable `phoneticText`, `textNative`) inside the shared 4-step Lesson Workspace shell from `002-lesson-context` (with static UI labels managed by FE i18n, Vietnamese per Stitch in Phase 1).
  - Step-indicator header (`1. Nghe mẫu` -> `2. Nhại theo` -> `3. So khớp`) reflecting the active turn's current drill phase.
  - Ordered list of all dialogue turn cards displaying speaker role label and turn number (e.g., `Người địa phương · 1`), English sentence, and per-card on-demand `translate` toggle revealing the Vietnamese meaning.
  - Interactive 3-state drill frame rendered on the currently active turn:
    1. **Listen (`Nghe mẫu`):** Model TTS playback button (`volume_up` via shared `useSpeechSynthesis` hook) and primary `Record your turn` (`Ghi âm lượt của bạn`) CTA. Shows an inline recoverable hint when STT returns no speech (*"No speech detected. Try again or skip this turn."*).
    2. **Mimic (`Nhại theo`):** Active listening badge (`ĐANG NGHE`), speaking prompt (`Mời bạn nói`), and stop-recording control capturing learner utterance via shared `useSpeechRecognition` hook (cancelling any active TTS first).
    3. **Word Match (`So khớp`):** Client-side normalized word-match comparison highlighting matched vs unrecognized words directly inline inside the target sentence, match ratio badge (`Matched X of Y` / `Khớp 8 trên 11`, highlighted as passing at `>= 70%`), list of unrecognized words, raw STT transcript (`Heard: "..."`), `volume_up` model replay button, and `Record again` (`Ghi âm lại`) button.
  - Sticky bottom control bar displaying turn progress (`Turn X/N`), `Skip this turn` (`Bỏ qua lượt này`, always available in every state), and `Continue` (`Tiếp tục`, enabled once the turn reaches `Word Match` regardless of pass/fail ratio — advancing to the next turn, or transitioning to `03 Role-Play` after Turn `N/N`).
  - Client-side graceful handling for unsupported browsers (no Web Speech API STT), denied microphone permissions, and no-speech/timeout errors.
- **Out of Scope:**
  - Persisting raw audio recordings or streaming audio to backend/cloud storage (zero raw audio stored in MVP).
  - Persisting per-turn shadowing scores, transcripts, or attempt telemetry to the database (all drill state lives client-side in FE for MVP).
  - Filtering turns down to only the learner's selected role (Shadowing practices **all** turns `1/N -> N/N` across both roles; role-specific turn splitting belongs to `004-scripted-roleplay`).
  - Acoustic phoneme-level grading or paid Cloud STT services (MVP uses browser Web Speech API `SpeechRecognition` via `apps/web/src/hooks/`).
  - Marking the lesson completed or incrementing Daily Streak (owned by `005-ai-conversation`).

## 2. User Flows & Acceptance Criteria

### Flow 1: Loading the Dialogue Script & Reviewing Turns (`Listen` State)
1. An authenticated learner switches to the `02 Shadowing` tab (or clicks `Practice Shadowing` from `01 Context`) on an unlocked lesson at `/speaking/topics/:lessonSlug`.
2. The frontend fetches the lesson's ordered dialogue script (`1..N`) from the backend (enforcing auth and sequential unlock).
3. The screen renders the 3-step indicator (`1. Listen` active), the ordered dialogue turn cards with Turn 1 expanded in the **Listen** state (`Nghe mẫu`), and the sticky bottom bar showing `Turn 1/N`, `Skip this turn`, and `Continue` (disabled until Word Match is reached for the active turn).
4. The learner may click `volume_up` to listen to model TTS playback or toggle `translate` on any turn card to view its Vietnamese translation.

**Acceptance Criteria:**
- **AC-1:** Given an authenticated learner opening `02 Shadowing` on an unlocked lesson with `N` dialogue turns, when the script loads, then all `N` turns render in ascending order across both roles, Turn 1 is active in the `Listen` state, the step indicator highlights `1. Listen`, and the bottom counter shows `Turn 1/N`.
- **AC-2:** Given a turn card in `02 Shadowing`, when the learner clicks its `translate` toggle, then the Vietnamese translation reveals inline without resetting the active drill state; clicking again hides it.
- **AC-3:** Given a browser supporting `SpeechSynthesis`, when the learner clicks `volume_up` on the active turn, then the English target sentence plays aloud via the shared TTS hook and stops automatically if recording starts or the learner leaves the tab.

### Flow 2: Mimic Recording & Word-Match Feedback (`Mimic -> Word Match`)
1. On the active turn in `Listen` state, the learner clicks `Record your turn` (`Ghi âm lượt của bạn`).
2. The app cancels any active TTS playback, starts browser `SpeechRecognition` using the lesson's `speechLocale` (`en-US` in Phase 1), transitions the active turn frame into the **Mimic** state (`Nhại theo`, step indicator highlights `2. Mimic`), and displays the `LISTENING` badge (`ĐANG NGHE`) and `Speak now` prompt (`Mời bạn nói`).
3. When the learner finishes speaking (auto-end on silence or manual Stop), the app stops capture, runs normalized client-side word comparison against the target sentence, and transitions the active turn frame into the **Word Match** state (`So khớp`, step indicator highlights `3. So khớp`).
4. The card highlights unrecognized words inline, displays `Matched X of Y` (pass/success styling when `matched / total >= 0.70`, encouraging neutral/retry styling when `< 0.70`), lists unrecognized words (if any), displays the raw STT transcript, offers `volume_up` replay and `Record again`, and enables `Continue`.

**Acceptance Criteria:**
- **AC-4:** Given the active turn is in `Listen` state and TTS is currently playing, when the learner clicks `Record your turn`, then TTS playback cancels immediately, microphone capture starts via `useSpeechRecognition`, and the card transitions to the `Mimic` state showing the `ĐANG NGHE` badge.
- **AC-5:** Given STT captures a transcript achieving `>= 70%` normalized word match (e.g., 8 of 11 words), when the card transitions to `Word Match`, then the match badge renders in pass/success styling (`Matched 8 of 11`), unrecognized words are highlighted inline and listed below, the raw transcript is displayed, and `Continue` is enabled.
- **AC-6:** Given STT captures a transcript achieving `< 70%` normalized word match, when the card transitions to `Word Match`, then the match badge renders in an encouraging retry styling (NOT pass-green), unrecognized words are shown with a hint to retry, `Record again` is prominent, and `Continue` remains enabled so the learner is never hard-blocked.
- **AC-7:** Given the active turn is in `Word Match`, when the learner clicks `Record again` (`Ghi âm lại`), then the previous transcript/match result clears for that turn and the card transitions immediately into a fresh `Mimic` capture session.

### Flow 3: Turn Progression, Skip Turn & Transition to `03 Role-Play`
1. From any drill state (`Listen`, `Mimic`, or `Word Match`), the learner may click `Skip this turn` (`Bỏ qua lượt này`).
2. Clicking `Skip this turn` stops any active mic/TTS, marks the turn as skipped in client state, and advances immediately to the next turn (`X+1/N`) in `Listen` state.
3. Clicking `Continue` (`Tiếp tục`) after reaching `Word Match` advances to the next turn (`X+1/N`) in `Listen` state.
4. On the final turn (`N/N`), clicking `Continue` or `Skip this turn` transitions the workspace directly to the `03 Role-Play` tab carrying the learner's persisted `selectedRoleId`.

**Acceptance Criteria:**
- **AC-8:** Given the learner is on Turn `X` (`X < N`) in any state (`Listen`, `Mimic`, or `Word Match`), when the learner clicks `Skip this turn`, then active audio/mic capture stops cleanly and Turn `X + 1` becomes active in `Listen` state with the counter updated to `Turn (X+1)/N`.
- **AC-9:** Given the learner is on the final turn (`N/N`), when the learner clicks `Continue` (in `Word Match`) or `Skip this turn`, then the workspace switches cleanly to the `03 Role-Play` tab (`004-scripted-roleplay`).

### Flow 4: No-Speech, Denied Mic & Unsupported Browser Recovery
1. If STT detects silence / empty transcript (`no-speech`), the card returns to `Listen` state and renders the inline notice *"No speech detected. Try again or skip this turn."*
2. If the browser denies microphone permission (`not-allowed`) or lacks `SpeechRecognition` support (e.g., Firefox/Safari), the UI displays a clear, non-blocking compatibility/permission banner advising Chrome/Edge or enabling mic permissions, disables recording gracefully, and allows the learner to still listen to model TTS and click `Skip this turn` (or switch tabs freely).

**Acceptance Criteria:**
- **AC-10:** Given STT finishes with an empty transcript or `no-speech` error, when capture ends, then the active turn stays in `Listen` state displaying the inline no-speech message and keeps both `Record your turn` and `Skip this turn` interactive.
- **AC-11:** Given a browser without `SpeechRecognition` support or with denied microphone permission, when the learner opens `02 Shadowing` or attempts to record, then a clear non-blocking banner explains the limitation/permission fix, `Skip this turn` and model TTS remain usable, and no uncaught runtime exception occurs.

## 3. System Impact Map
*(Conceptual impact only — exact wire schemas belong in `contracts/openapi.yaml` and DDL in `docs/specs/_shared/db-design.md` at Step 3 Phase Freeze.)*

| Layer | Affected Area / Capability | Notes |
| :--- | :--- | :--- |
| **Frontend** | `features/shadowing-practice/` inside the shared `/speaking/topics/:lessonSlug` Lesson Workspace shell (3-step indicator, ordered dialogue turn list, 3-state active turn drill frame, inline word-match highlighter, sticky bottom bar), pure word-matching utility, and shared browser Web Speech STT hook (`apps/web/src/hooks/use-speech-recognition.ts`) reusing `use-speech-synthesis.ts`. | Strictly obeys Bulletproof React unidirectional flow; `use-speech-recognition.ts` and `use-speech-synthesis.ts` MUST live in `apps/web/src/hooks/`, NEVER inside `features/shadowing-practice/api/`. Zero per-turn mutation calls. |
| **API Capabilities** | Read-only endpoint to retrieve a lesson's ordered dialogue script turns (`turnOrder`, `roleId`, `roleCode`, `roleTitleTarget`, `roleTitleNative`, `textTarget`, `phoneticText`, `textNative`) by `lessonSlug`. | Defined formally in `contracts/openapi.yaml` at Step 3 Phase Freeze. Returns `401` if unauthenticated, `403` if lesson is `Locked`, `404` if `lessonSlug` is unknown. |
| **Persistent Entities** | `SpeakingLessonTurns` (belongs to `SpeakingLessons` and references `SpeakingLessonRoles`; stores `TurnOrder`, `TextTarget`, nullable `PhoneticText`, `TextNative`). Zero new per-user write tables in `003-shadowing-practice` — shadowing drill state is client-side only. | Seeded for all 18 MVP lessons (`6–8` dialogue turns per lesson) in `docs/specs/_shared/db-design.md` during Phase Freeze. |
| **AuthN / AuthZ** | Authenticated `USER` / `ADMIN` JWT session required (`[Authorize]`). Backend validates caller `userId` from JWT `sub` claim and enforces sequential unlock (`BR-1` from `001`/`002`) before returning the dialogue script. | Inherits `BaseApiController` `[Authorize]` default. |

## 4. Required UI States
- **Populated Data:**
  - Centered workspace column beneath the shared Lesson Workspace header and 4-step tab bar (`02 Shadowing` active).
  - Compact 3-step drill pill indicator (`1. Nghe mẫu`, `2. Nhại theo`, `3. So khớp`) above the dialogue turn stack.
  - Active turn card visually elevated with the current state controls (`Listen`, `Mimic`, or `Word Match`); inactive/upcoming turns displayed cleanly below with collapsed neutral styling and readable text + `translate` button.
  - Sticky bottom action bar (`Turn X/N`, `Skip this turn`, `Continue`).
- **Empty State:**
  - Defensive fallback if a lesson unexpectedly returns zero dialogue turns: friendly inline notice (*"Dialogue script is not yet available for this lesson."*) with actions to return to `01 Context` or proceed to `04 Conversation`.
- **Loading State:**
  - Layout-preserving skeleton cards matching the step indicator and 3–4 dialogue turn cards while the lesson script fetches.
- **Error State:**
  - Network/server failure loading the dialogue script renders a recoverable inline error banner with `Retry` and `Back to 01 Context` actions.
  - `403 Forbidden` (direct access to a `Locked` lesson) redirects to `/speaking` with the sequential-unlock notice.
  - STT runtime errors (`no-speech`, `audio-capture`, `network`, `not-allowed`) show scoped, non-blocking inline feedback inside the active turn card without crashing the page.
- **Validation & Modals/Forms:**
  - No form submissions or modal dialogs.
  - Microphone permission uses the browser's native permission prompt triggered strictly by explicit user click on `Record your turn` (never auto-prompted on tab entry in `003-shadowing-practice`).
- **Responsive & Hardware Rules:**
  - **Desktop (`>= 1024px`) & Tablet (`768px–1023px`):** Centered single-column turn stack with full inline step indicator and horizontal sticky footer bar.
  - **Mobile (`< 768px`):** Renders inside the Mobile Shell (`node_14382998557410701163`, `node_11317886620601461049`, `node_691697684984642215`) with Sticky Top Header + Sticky 3-tab Bottom Navigation Bar (`"4 Kỹ năng"` Bottom Sheet via `"Kỹ năng"`). Includes `CEFR · Lesson` eyebrow + contextual back header, compact wrapping/scrollable `01`–`04` step pills, 3-step drill pill indicator (`1. Nghe mẫu`, `2. Nhại theo`, `3. So khớp`), full-width turn cards with touch-friendly `>= 44px` mic/replay/skip/continue controls, and bottom control bar (`Lượt X/N`, `Bỏ qua lượt này`, `Tiếp tục`).
  - **Hardware & Accessibility:** Never requests mic permission on page load — only on explicit `Record your turn` click. Live region (`aria-live="polite"`) announces state transitions (`Listening`, `Matched X of Y`, `No speech detected`). Immediately cancels `SpeechSynthesis` and aborts `SpeechRecognition` on tab switch, browser navigation, or component unmount.

## 5. Business Rules, Edge Cases & ADR Constraints
- **BR-1 (Full-Script Turn Coverage):** `02 Shadowing` ALWAYS steps through every dialogue turn in ascending `turnOrder` (`1..N`) covering both roles, independent of which role the learner picked on `01 Context`.
- **BR-2 (Non-Blocking Pass Threshold):** The visual pass threshold for Word Match is `>= 70%` (`matchedCount / totalTargetWords >= 0.70`, aligned with `docs/PRD.md` §1). Scores below `70%` display encouraging retry styling, but `Continue` and `Skip this turn` remain accessible once Word Match completes so learners are never dead-ended by accented speech or imperfect browser STT.
- **BR-3 (Normalized Word-Match Comparison):** Token comparison MUST be case-insensitive, trim leading/trailing whitespace, strip sentence punctuation (`.`, `,`, `!`, `?`, quotes, dashes), and normalize curly vs straight apostrophes (`’` -> `'`) before matching target tokens against spoken transcript tokens in order-aware / bag-aware fashion. Duplicate target words are matched by occurrence count so speaking a word once cannot match two occurrences.
- **BR-4 (Client-Side Only Drill State & Zero Audio Persistence):** No raw audio is ever recorded to disk, uploaded, or stored. Per-turn shadowing state (current turn index, drill phase, transcript, match result, skip status) is kept strictly in client memory for MVP — reloading `/speaking/topics/:lessonSlug?tab=shadowing` reloads the fresh script from the backend and restarts at Turn 1.
- **BR-5 (TTS & Mic Mutual Exclusion):** `SpeechSynthesis` playback and `SpeechRecognition` capture MUST NEVER run simultaneously. Starting recording immediately cancels TTS; starting TTS replay aborts any active recording.
- **Edge Case 1 (Double-Click / Rapid Re-Trigger on Record):** Rapidly clicking `Record your turn` or `Record again` guards against duplicate active `SpeechRecognition` instances (`InvalidStateError`) so only one session runs at a time.
- **Edge Case 2 (Switching Tabs Mid-Recording):** Clicking `01 Context`, `03 Role-Play`, `04 Conversation`, or Back to `/speaking` while `ĐANG NGHE` is active immediately aborts microphone capture and releases the audio track cleanly.
- **Edge Case 3 (Contractions & Numbers in STT Output):** Browser STT may return `"im"` or `"i'm"` or `"2"` vs `"two"`; contraction normalization strips apostrophes during fallback comparison (e.g., `"i'm"` matches `"im"`) while preserving the original display punctuation in the UI.
- **Edge Case 4 (No-Speech vs Unrecognized Words):** An empty STT result routes back to `Listen` with the no-speech inline message (NOT `Word Match` showing `0 of Y`), whereas a non-empty transcript with zero matching words enters `Word Match` showing `0 of Y` with all target words listed as unrecognized.
- **ADR Constraints:**
  - **ADR-0001 (`draft`, `docs/decisions/0001-clean-arch-and-stack.md`):** Respects Clean Architecture 6-layer backend, Bulletproof React frontend isolation (Web Speech hooks in `src/hooks/`), zero raw audio storage, and Contract-First Phase Freeze. Zero conflicting accepted ADRs exist in `docs/decisions/INDEX.md`.

## 6. Core Verification Scenarios (Step 6 E2E Targets)
- **E2E-1 (Happy Path — Listen -> Mimic -> Word Match -> Role-Play Transition):** Authenticated learner enters `02 Shadowing` on an unlocked lesson, verifies all `N` turns render with `Turn 1/N` in `Listen` state, toggles Vietnamese translation, triggers mocked STT utterance matching `>= 70%` of Turn 1 words, verifies `Word Match` displays pass styling (`Matched X of Y`), inline highlights, unrecognized word list, and raw transcript, clicks `Continue` through the final turn, and verifies transition into `03 Role-Play`.
- **E2E-2 (Negative / Retry, `< 70%` Match, No-Speech & Unsupported Browser Fallback):** Simulate `< 70%` transcript match and verify retry styling still allows both `Record again` and `Continue`; simulate `no-speech` error and verify inline retry hint remains in `Listen` state; simulate missing `SpeechRecognition` / `not-allowed` permission and verify non-blocking compatibility banner with working `Skip this turn`.
- **E2E-3 (Security / AuthZ & Locked Lesson Guard):** Unauthenticated request to the lesson dialogue script endpoint returns `401 Unauthorized`; authenticated learner attempting to fetch turns for a `Locked` lesson receives `403 Forbidden` and is redirected back to `/speaking`.
