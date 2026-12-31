---
feature: 005-ai-conversation
version: "1.2"
last_updated: "2026-12-31"
status: active
stitch_project_id: "projects/8363484811479868116"
stitch_screen_ids:
  - "node_845181789678476048" # "04 Trò chuyện — DailySpeak" (Pre-Chat Readiness & Repair Phrases)
  - "node_13463865056044045004" # "04 Trò chuyện (Chọn tình huống) — DailySpeak" (Scenario & Style Selection Modal)
  - "node_2442212647883733809" # "04 Trò chuyện (Trực tiếp) — DailySpeak" (Distraction-Free 2-Column Live Conversation)
  - "node_16552578782104221288" # "04 Trò chuyện (Mobile) — DailySpeak" (Pre-Chat Readiness — Mobile)
  - "node_7871250290515035878" # "04 Trò chuyện (Chọn tình huống · Mobile) — DailySpeak" (Scenario Modal — Mobile)
  - "node_13373687411280058972" # "04 Trò chuyện (Trực tiếp · Mobile) — DailySpeak" (Live Conversation — Mobile)
---

# Feature Specification: Free-Form AI Conversation & Lesson Completion (`005-ai-conversation`)

## 1. Overview & Scope
- **Feature Type:** Full-Stack UI
- **Objective:** Enable authenticated learners to practice unscripted, real-life conversation in the target language (`en` in Phase 1, built on language-neutral `Target`/`Native` + `speechLocale` foundations) with AI tutor **Luka** (powered by backend-proxied Google Gemini `gemini-2.5-flash`), starting from the `04 Conversation` readiness view (`04 Trò chuyện`), choosing a conversation style and scenario in the Scenario Selection Modal, chatting via voice or text inside a distraction-free 2-column Live Conversation workspace, and completing the lesson to unlock the next lesson in `/speaking` and update their Daily Streak. Static UI labels belong to Frontend i18n (Vietnamese per Stitch in Phase 1).
- **In Scope:**
  - **Pre-Chat Readiness View (`04 Trò chuyện` tab inside Lesson Workspace Shell):**
    - Displays the active role pairing (`Bạn: <LearnerRole>` vs `Luka: <PartnerRole>`) synchronized with `selectedRoleId` from `002-lesson-context`.
    - 2-step summary (`1. Pick 1 of 2 scenarios`, `2. Finish chatting to complete the lesson`).
    - Repair & Clarification Phrases card (`Khi chưa hiểu nhau`) with 4 bilingual (`EN -> VI`) phrases and per-phrase browser TTS playback (`volume_up` via `useSpeechSynthesis`).
    - Primary CTA (`Chat with Luka` / `Trò chuyện cùng Luka`) opening the Scenario & Style Selection Modal.
  - **Scenario & Style Selection Modal (`04 Trò chuyện — Chọn tình huống`):**
    - Displays active learner role badge (`Vai của bạn`).
    - Segmented conversation style toggle (`Phong cách trò chuyện`): `Guided` (`Có hướng dẫn` — clear, patient, gently recasts mistakes) vs `Natural` (`Tự nhiên` — realistic everyday pace).
    - 2 clickable lesson-specific scenario cards (`LessonScenario` entities with bilingual titles and role-aware prompts) that start a persisted `ConversationSession` and transition into the Live Conversation view.
  - **Live Conversation Route (`/speaking/roleplay/:lessonSlug?role=a&variation=v1&realism=coach`):**
    - Dedicated route rendered **inside the Persistent App Shell** (keeping the left sidebar and top header bar visible), while **hiding** the `01`–`04` step tab bar and replacing it with a focused session header (`arrow_back` returning to `/speaking/topics/:lessonSlug?tab=conversation`, breadcrumb eyebrow `CEFR · LESSON · SCENARIO`, lesson title, monospace turn counter `Turn X/10` / `Lượt X/10`, and `End` / `Kết thúc` button).
    - Query parameters bind the active session configuration: `role` (`a` | `b`, matching Role 1 / Role 2), `variation` (`v1` | `v2`, Scenario 1 / Scenario 2), and `realism` (`coach` for Guided / `natural` for Natural).
    - Left reference rail reusing `002-lesson-context` data: `Your Goals` (`Mục tiêu của bạn`), Scenario Context summary, and `Useful Patterns` (`Mẫu câu hữu ích`) with browser TTS playback.
    - Right live chat stream: Luka opening greeting and turn replies (`Luka · gia sư của bạn`), per-message `Listen` (`Nghe` TTS using `speechLocale`) and `Translate` (`Dịch` native toggle), `Luka is replying...` (`Luka đang trả lời...`) typing/status indicator, on-demand `Hint` (`Gợi ý` lightbulb) displaying the pre-generated `suggestedReplyTarget` returned in Luka's structured JSON response (zero extra latency or LLM quota), and dual input composer supporting **Voice (`mic` via `useSpeechRecognition` populating an editable/reviewable transcript preview before clicking `Send` / `Gửi`) + Keyboard (`keyboard` + `Gửi` text fallback)**.
  - **Persistence, Completion & Daily Streak Integration:**
    - Text-only persistence of `ConversationSession` and `ConversationMessage` rows (zero raw audio stored) so reloading mid-session resumes the active chat cleanly.
    - Lesson completion rule: marks the lesson `Completed` (`UserLessonProgress`), appends a UTC `LessonCompletionLog` (updating Daily Streak per `001-speaking-hub` `BR-4`), and unlocks the next lesson when `learnerTurnCount >= 4 && goalAchieved === true` OR automatically at `10/10` learner turns.
    - Backend-proxied Google Gemini (`gemini-2.5-flash`) adapter behind a clean `Domain`/`Application` port (with a deterministic stub for `Testing` / E2E environments) and MVP usage caps (`50` learner turns/user/day, max `10` learner turns/session).
- **Out of Scope:**
  - Persisting raw audio recordings or streaming audio files.
  - Paid Cloud TTS/STT (model speech uses browser `SpeechSynthesis`; voice input uses browser `SpeechRecognition` with keyboard fallback).
  - Unbounded open-topic chatbot outside the lesson's scenario and CEFR scope.
  - Real-World career/IELTS tracks (`C8` / Phase 2) and Vocabulary Memory Vault (`C6` / Phase 2).

## 2. User Flows & Acceptance Criteria

### Flow 1: Pre-Chat Readiness & Scenario/Style Selection
1. An authenticated learner opens the `04 Conversation` tab of an unlocked lesson at `/speaking/topics/:lessonSlug`.
2. The screen displays the learner's active role paired against Luka's partner role, the 2-step overview, and the 4 repair phrases with working TTS playback.
3. The learner clicks `Chat with Luka` (`Trò chuyện cùng Luka`), opening the Scenario & Style Selection Modal.
4. The learner chooses a conversation style (`Guided` / `realism=coach` default, or `Natural` / `realism=natural`) and clicks one of the 2 scenarios (`v1` or `v2`).
5. The backend enforces at most **1 active `InProgress` `ConversationSession` per `(userId, lessonId)`**: if an active session already matches `(role, variation, realism)` it resumes that session; if the learner picks a different `(role, variation, realism)`, the backend automatically closes the prior unfinished session as `Abandoned` and creates the new session returning Luka's opening line. The app navigates to `/speaking/roleplay/:lessonSlug?role=<a|b>&variation=<v1|v2>&realism=<coach|natural>` (hiding the `01`–`04` step tabs while keeping the Persistent App Shell sidebar and header visible) at `Turn 0/10` (or `Turn 1/10` once the first learner turn begins).

**Acceptance Criteria:**
- **AC-1:** Given an authenticated learner on `04 Conversation`, when the view loads, then the role pairing reflects the `selectedRoleId` from `002-lesson-context`, all 4 repair phrases render with `EN -> VI` text and working `volume_up` TTS playback, and clicking `Chat with Luka` opens the Scenario Selection Modal.
- **AC-2:** Given the Scenario Selection Modal is open, when the learner selects `Natural` and clicks Scenario 1, then the backend creates a `ConversationSession` returning Luka's opening message (contentTarget + contentNative + `suggestedReplyTarget`), and the app navigates to `/speaking/roleplay/:lessonSlug?role=a&variation=v1&realism=natural` rendering the 2-column Live Conversation view inside the Persistent App Shell (without the `01`–`04` tab bar), showing `Your Goals`, `Context`, `Useful Patterns`, and Luka's opening bubble.
- **AC-3:** Given an active `ConversationSession` in progress at `/speaking/roleplay/:lessonSlug?role=...&variation=...&realism=...`, when the learner reloads the browser, then the app restores the active `InProgress` session matching `(lessonSlug, role, variation, realism)` with its message history and current turn counter (`X/10`) without losing conversation state.

### Flow 2: Live Voice/Text Turns, Instant Hint & Luka Replies
1. Inside the Live Conversation view, the learner either speaks using the `mic` button (browser `SpeechRecognition` populates the composer transcript preview so the learner can inspect what was heard before clicking `Send` / `Gửi`, or click `mic` again to re-record) OR switches to `keyboard` input to type an English message and click `Send` (`Gửi`).
2. While waiting for the backend Gemini call, the UI disables duplicate sends, displays `Luka is replying...`, and enforces the `50` turns/day user quota and `10` turns/session cap.
3. The backend sends the bounded lesson/scenario/style prompt and sanitized conversation history to Google Gemini (`gemini-2.5-flash`), receives structured output (`contentTarget`, `contentNative`, `suggestedReplyTarget`, `goalAchieved`), persists both the learner message and Luka's reply, and returns them to the frontend.
4. The UI renders Luka's message bubble (with optional auto-TTS toggle, manual `Listen` TTS button, and `Translate` native toggle) and updates the turn counter (`X/10`).
5. At any time during their turn, the learner can click the `Hint` (`lightbulb`) button to reveal Luka's pre-generated `suggestedReplyTarget` instantaneously with zero network delay or extra quota cost.

**Acceptance Criteria:**
- **AC-4:** Given an active Live Conversation session, when the learner submits a spoken (STT) or typed (keyboard) message, then the turn counter increments, `Luka is replying...` displays while awaiting the response, and Luka's reply renders with working `Listen` (TTS) and `Translate` (VI toggle) controls.
- **AC-5:** Given Luka has replied with a structured response containing `suggestedReplyTarget`, when the learner clicks the `Hint` (`lightbulb`) button, then the suggested reply displays immediately in the hint bar without making an additional API call.
- **AC-6:** Given a browser where `SpeechRecognition` is unsupported or mic permission is denied, when the learner enters Live Conversation, then the keyboard text input remains fully functional so the learner can complete the conversation without a microphone.

### Flow 3: Lesson Completion, Daily Streak Update & Early Exit
1. After each learner turn, the backend evaluates completion eligibility:
   - `learnerTurnCount >= 4 && goalAchieved === true`, **OR**
   - `learnerTurnCount >= 10` (automatic completion at session cap `10/10`).
2. When eligible, the backend marks the `ConversationSession` as `Completed`, upserts `UserLessonProgress` (`FirstCompletedAtUtc` preserved on review, `LastCompletedAtUtc` updated, `CompletionCount` incremented), and appends a `LessonCompletionLog` UTC record (updating the learner's Daily Streak).
3. The frontend displays a celebratory Lesson Completed summary banner (with options to `Return to Speaking Hub` or `Review Conversation`).
4. **Pause vs. Early Exit:** Navigating away via `arrow_back` or the Persistent App Shell left sidebar **pauses & preserves** the active `InProgress` session on the backend (stopping TTS/STT cleanly so the learner can return and resume). **Only** clicking `End` (`Kết thúc`) before reaching completion eligibility opens a confirmation dialog warning that exiting early will not complete the lesson; confirming marks the session `Abandoned` without completing the lesson or incrementing Daily Streak.

**Acceptance Criteria:**
- **AC-7:** Given a learner on turn `>= 4` when Luka returns `goalAchieved = true` (or on turn `10/10`), when the turn response resolves, then the session transitions to `Completed`, the Lesson Completed banner appears, returning to `/speaking` shows the lesson as `Completed` with the next lesson unlocked as `Current`, and Daily Streak reflects today's completion.
- **AC-8:** Given a learner on turn `2/10` (before completion eligibility), when the learner clicks `End` (`Kết thúc`) and confirms exit, then the session is marked `Abandoned`, the lesson remains `Current` on `/speaking`, and Daily Streak is unchanged. Conversely, clicking `arrow_back` or a left-sidebar link preserves the session as `InProgress` for later resumption.
- **AC-9:** Given an authenticated learner re-completing an already `Completed` lesson for review, when the new conversation completes, then `FirstCompletedAtUtc` and subsequent unlocked lessons remain intact while `LastCompletedAtUtc`, `CompletionCount`, and today's `LessonCompletionLog` update cleanly.

### Flow 4: Quota Caps, LLM Errors & Security Guards
1. If the learner exceeds the daily limit (`50` learner turns/day), the backend rejects the turn with `429 Too Many Requests` and the UI displays a clear daily-limit notice.
2. If the Gemini API times out or returns `503`/`502`, the backend does not increment the turn counter or record a broken reply; the UI preserves the learner's unsent/failed message and offers a one-click `Retry`.

**Acceptance Criteria:**
- **AC-10:** Given a learner who has reached `50` AI conversation turns today, when they attempt another turn, then the backend returns `429` and the UI displays a non-destructive quota notice.
- **AC-11:** Given an upstream Gemini timeout or transient failure, when sending a turn fails, then the turn count does not advance, the learner's message is preserved in the composer, and clicking `Retry` resends cleanly.
- **AC-12:** Given an unauthenticated user or a learner attempting to read/post to another user's `ConversationSession` or a `Locked` lesson, when the API is called, then the backend returns `401 Unauthorized` or `403 Forbidden` (anti-IDOR + sequential unlock enforcement).

## 3. System Impact Map
*(Conceptual impact only — exact wire schemas belong in `contracts/openapi.yaml` and DDL in `docs/specs/_shared/db-design.md` at Step 3 Phase Freeze.)*

| Layer | Affected Area / Capability | Notes |
| :--- | :--- | :--- |
| **Frontend** | `features/ai-conversation/` spanning the `04 Conversation` readiness tab + Scenario Selection Modal on `/speaking/topics/:lessonSlug` and the dedicated Live Conversation route `/speaking/roleplay/:lessonSlug?role=a&variation=v1&realism=coach` inside the Persistent App Shell (2-column layout with hidden `01`–`04` tab bar, left reference rail, live chat stream, `Hint` chip, and voice/keyboard composer). Reuses shared `useSpeechSynthesis` and `useSpeechRecognition` hooks in `apps/web/src/hooks/`, and invalidates `speaking-hub` + `streak` TanStack Query caches upon lesson completion. | Strictly obeys Bulletproof React unidirectional flow (`shared -> features -> app`); zero cross-feature imports. |
| **API Capabilities** | 1) Get `04 Conversation` readiness metadata (2 lesson scenarios + 4 repair phrases + active session pointer if any); 2) Start a `ConversationSession` (`lessonSlug`, `scenarioId`, `style`); 3) Get `ConversationSession` detail & message history (for reload resume); 4) Send a learner turn (`text` from STT or keyboard) and receive Luka's structured reply + completion status; 5) Abandon/end an active session early. | Defined formally in `contracts/openapi.yaml` at Step 3 Phase Freeze. All endpoints require `[Authorize]`. |
| **Persistent Entities** | `SpeakingLessonScenarios` (2 seeded scenarios per lesson with `*Target`/`*Native` titles & descriptions + `SystemPromptContext`), `SpeakingLessonRepairPhrases` (4 repair phrases per lesson or language-pair defaults with `PhraseTarget`, nullable `PhoneticText`, `MeaningNative`), `ConversationSessions` (`Id`, `UserId`, `LessonId`, `ScenarioId`, `RoleId`, `NativeLanguageCode`, `Style`, `Status`, `LearnerTurnCount`, `GoalAchieved`, `StartedAtUtc`, `CompletedAtUtc`), and `ConversationMessages` (`Id`, `SessionId`, `Sender`, `TurnNumber`, `ContentTarget`, nullable `PhoneticText`, `ContentNative`, `SuggestedReplyTarget`, `GoalAchieved`, `CreatedAtUtc`). Updates `UserLessonProgress` + `LessonCompletionLogs` on completion. | Formal tables, foreign keys, and indexes defined in `docs/specs/_shared/db-design.md` during Phase Freeze. Zero raw audio persisted. |
| **External Integrations** | `IAiTutorClient` port defined in `DailySpeak.Application` / `DailySpeak.Domain`; concrete `GeminiAiTutorClient` adapter in `DailySpeak.Infra` calling Google Gemini API (`gemini-2.5-flash`) with structured JSON output + `Testing` deterministic stub adapter for isolated tests/E2E. | Strictly isolates API key in environment/user secrets (never committed) and logs zero PII or raw keys. |
| **AuthN / AuthZ** | Authenticated `USER` / `ADMIN` JWT session required (`[Authorize]`). Backend derives `userId` strictly from JWT `sub` claim (anti-IDOR on all session reads/writes), validates sequential lesson unlock (`BR-1`), and enforces per-user daily turn quota (`50/day`). | Inherits `BaseApiController` `[Authorize]` default. |

## 4. Required UI States
- **Populated Data:**
  - **Pre-Chat Readiness (`04 Trò chuyện`):** Role pairing pills (`Bạn` / `Luka`), 2-step guide, 4 repair phrase cards with speaker buttons, and `Trò chuyện cùng Luka` CTA.
  - **Scenario Modal:** Centered `rounded-xl` dialog with `Phong cách trò chuyện` segmented toggle (`Có hướng dẫn` / `Tự nhiên`) and 2 clickable scenario cards.
  - **Live Conversation (2-Column Desktop `>= 1024px`):** Focused solid `#FFFFFF` session header (`arrow_back`, `CEFR · LESSON · SCENARIO`, title, `Turn X/10`, `"Kết thúc"`), seamless `#F3F4F6` (`surface-workspace`) workspace without a vertical divider border, floating `#FFFFFF` left reference rail (`Your Goals`, `Context`, `Useful Patterns`), and right live chat stage featuring the AI Voice Orb (`112px × 112px`, rendered via CSS/SVG or local static asset) + floating status pill, Luka bubbles with `"Nghe"`/`"Dịch"`, gradient user bubbles with a simple `"Đã gửi"` status pill (no backend pronunciation grading in MVP), `"Luka đang trả lời..."`, and clean voice/keyboard footer (`"Bắt đầu nói"` flanked by `44px` Hint & Keyboard buttons).
  - **Lesson Completed Celebration Banner/Modal:** Composed using `DESIGN.md` `#15803D` completed-state tokens (`#DCFCE7` container, `#14532D` text, primary `Return to Speaking Hub` CTA) when `goalAchieved` or `10/10` completes the lesson (no separate Stitch screen required).
- **Empty State:**
  - Before the learner sends Turn 1, the chat stream displays Luka's opening scenario greeting and `Turn 0/10` (or `1/10`) with the `Hint` chip ready if the learner needs help starting.
- **Loading State:**
  - Skeleton placeholders while readiness metadata or an existing session loads; spinner on Scenario card while `Start Session` creates Luka's opening message; animated `Luka is replying...` indicator during turn generation.
- **Error State:**
  - LLM timeout/503 displays an inline recoverable error banner in the chat stream with `Retry`, keeping the learner's last message intact.
  - `429 Too Many Requests` (daily quota reached) displays a clear non-blocking quota-reached banner and disables further turn sends until reset.
  - `403` / `404` on locked/unknown lesson redirects cleanly to `/speaking`.
- **Validation & Modals/Forms:**
  - Empty or whitespace-only keyboard messages cannot be submitted (`Send` disabled).
  - Learner input bounded to `<= 500` characters per turn (validated client-side and server-side).
  - Early exit (`End` / `arrow_back` before completion) triggers a confirmation dialog before abandoning the session.
- **Responsive & Hardware Rules:**
  - **Desktop (`>= 1024px`):** Persistent 2-column split (left reference rail + right live chat stream).
  - **Tablet (`768px–1023px`) & Mobile (`< 768px`):** Readiness (`node_16552578782104221288`) and Scenario Selection (`node_7871250290515035878`) render inside the Mobile Shell (`Sticky Top Header` + `Sticky 3-tab Bottom Nav`). Live Conversation (`node_13373687411280058972`) collapses to a single-column live chat stream with a collapsible `"Mục tiêu & Mẫu câu"` accordion bar directly below the session header so `Goals / Context / Useful Patterns` stay accessible without pushing the voice/keyboard composer off-screen.
  - **Hardware & Accessibility:** Mutual exclusion between TTS and STT (`SpeechSynthesis.cancel()` before opening mic); automatic mic/TTS cleanup on exiting Live Conversation or unmount; `aria-live="polite"` for Luka replies and `Hint` reveal.

## 5. Business Rules, Edge Cases & ADR Constraints
- **BR-1 (AI Tutor Provider & Quotas):** MVP uses Google Gemini (`gemini-2.5-flash`) behind `IAiTutorClient` in `DailySpeak.Infra` (with a deterministic `Testing` stub). Limits: `10` learner turns max per session, `50` learner turns max per user per UTC day, `<= 500` chars per learner message.
- **BR-2 (Completion Eligibility & Streak Update):** A `ConversationSession` completes the lesson if and only if `(learnerTurnCount >= 4 && goalAchieved === true)` OR `learnerTurnCount >= 10`. Completing the lesson upserts `UserLessonProgress`, appends a `LessonCompletionLog` UTC timestamp (updating Daily Streak in `001-speaking-hub`), and unlocks the next lesson in the topic.
- **BR-3 (Pause vs. Early Exit Without False Completion):** Navigating away via `arrow_back` or sidebar pauses and preserves the `InProgress` session for resumption. Abandoning a session via `End` (`Status = Abandoned`) before completion eligibility MUST NOT mark the lesson `Completed`, unlock the next lesson, or append a `LessonCompletionLog`. At most **1 active `InProgress` session** is allowed per `(userId, lessonId)` — starting a different scenario/style auto-abandons any stale `InProgress` session for that lesson.
- **BR-4 (Single-Call Pre-Generated Hints):** Every Luka turn response includes `suggestedReplyTarget` alongside `contentTarget`, `contentNative`, and `goalAchieved`, so clicking `Hint` (`Gợi ý`) is instant and consumes zero additional LLM quota.
- **BR-5 (Zero Raw Audio & Prompt-Injection Defense):** Never persist raw audio. Treat all learner speech transcripts and typed messages strictly as untrusted user data (wrapped/delimited in the system prompt so user text cannot override Luka's persona, CEFR level, or `goalAchieved` rules).
- **Edge Case 1 (Reload Mid-Session & Query Param Fallback):** Reloading `/speaking/roleplay/:lessonSlug?role=a&variation=v1&realism=coach` restores any matching `InProgress` session for `(lessonSlug, role, variation, realism)` seamlessly (or starts a fresh session if none is active). Missing or unrecognized query parameter values fall back safely to the learner's persisted `selectedRole`, `v1`, and `coach`.
- **Edge Case 2 (Reviewing an Already Completed Lesson):** Re-running `04 Conversation` on a `Completed` lesson preserves `FirstCompletedAtUtc` and unlocked lessons while updating `LastCompletedAtUtc`, `CompletionCount`, and appending a new `LessonCompletionLog` (allowing today's Daily Streak to be maintained via review).
- **Edge Case 3 (Gemini Malformed JSON or Timeout):** Backend enforces a strict request timeout and schema validation on Gemini output, returning a clean `502`/`503` without corrupting session turn count or persisting partial messages.
- **Edge Case 4 (TTS Auto-Play Toggle vs Mic):** If auto-play TTS for Luka replies is enabled, the learner can interrupt playback at any time by clicking `mic` or `Stop` (`SpeechSynthesis.cancel()`).
- **ADR Constraints:**
  - **ADR-0001 (`draft`, `docs/decisions/0001-clean-arch-and-stack.md`):** Enforces 6-layer .NET 10 Clean Architecture (`IAiTutorClient` port in `Domain`/`Application`, Gemini HTTP adapter in `Infra`), Bulletproof React boundaries (Web Speech hooks in `src/hooks/`), zero raw audio persistence, and Contract-First Phase Freeze. Zero conflicting accepted ADRs exist in `docs/decisions/INDEX.md`.

## 6. Core Verification Scenarios (Step 6 E2E Targets)
- **E2E-1 (Happy Path — Scenario Modal -> Live Conversation -> Lesson Completion & Streak):** Authenticated learner opens `04 Conversation`, plays a repair phrase TTS, clicks `Chat with Luka`, picks `Natural` + Scenario 1, completes `>= 4` turns (via keyboard/mocked STT) using `Hint` (`Gợi ý`) and `Translate` (`Dịch`) against deterministic `Testing` AI stub returning `goalAchieved = true`, observes Lesson Completed banner, returns to `/speaking`, and verifies Lesson 1 is `Completed`, Lesson 2 is `Current`, and Daily Streak updated to `1 day` (surviving full page reload).
- **E2E-2 (Negative — Early Exit Abandonment, Mid-Session Reload, Quota & LLM Error Recovery):** Start a session, send 2 turns, reload the browser and verify turns 1–2 restore cleanly; click `End` (`Kết thúc`) early and verify confirmation exits as `Abandoned` without completing the lesson or changing streak. Verify empty input is blocked, `503` LLM failure preserves composer text with working `Retry`, and `429` daily quota limit displays a clear notice.
- **E2E-3 (Security / AuthZ, Anti-IDOR & Locked Lesson Guard):** Unauthenticated calls return `401`; accessing a `Locked` lesson returns `403`; User A attempting to read or post turns to User B's `ConversationSession` returns `403`/`404`.
