---
product: "DailySpeak"
version: "1.0"
phase: "Phase 1 (MVP)"
status: locked # draft | locked
last_updated: "2026-12-28"
owner: "Product Owner (Human)"
---

# DailySpeak — Product Requirements Document (PRD)

> **Target Length:** Keep this living document concise (`120-180` lines; soft ceiling `< 220` lines). Detailed flows belong in `docs/specs/###-feature/spec.md`, visual tokens in `docs/specs/_shared/DESIGN.md`, and API/DB schemas in `contracts/openapi.yaml` and Step 3 DB design.

## 1. Product Vision & Success Metrics
- **Problem:** Most Vietnamese learners — especially working professionals and students — remain stuck in traditional textbook and rote-vocabulary study without active oral practice, leaving their ears unaccustomed to natural English and their mouths hesitant to speak.
- **Vision & Philosophy:** DailySpeak's core philosophy is the most practical path to fluency: getting learners to open their mouths and speak out loud across everyday topics repeated in daily life. Through a structured 4-step speaking loop — **Context -> Shadowing -> Role-Play -> Free-Form AI Conversation** — learners train both ear familiarity and spoken fluency into a sustainable daily habit.

| Metric | Target | How to Measure |
| :--- | :--- | :--- |
| Lesson Completion Rate | `>= 60%` of started lessons reach completion | Backend lesson progress records (`Completed` / `Started`) |
| 7-Day Speaking Streak Retention | `>= 30%` of active weekly learners maintain a `>= 3`-day streak | Daily streak completion logs per authenticated user |
| Shadowing Turn Recognition Success | `>= 75%` of shadowing turns achieve `>= 70%` word match without skipping | Client-side STT match telemetry aggregated per lesson attempt |
| AI Conversation Turn Latency | `<= 3.0s` median response time per AI reply | API request latency logs on AI conversation endpoints |

## 2. Target Users & Roles
| Persona / Role | Goals & Pain Points | Key Constraints |
| :--- | :--- | :--- |
| Everyday English Learner (`Learner`, Vietnamese working professionals & students, CEFR A1–B1) | Wants practical, low-pressure daily speaking drills on recurring real-life topics with bilingual (`EN -> VI`) support to train listening familiarity and spoken reflexes rather than passive textbook study. | Desktop/laptop web browser (Chrome or Edge recommended for Web Speech API), working microphone, intermittent quiet time (`5–15` min/session). |
| Product Content Maintainer (`Internal Seed Owner`, Non-UI in MVP) | Curates preset topics, CEFR bands, dialogue scripts, key patterns, and AI conversation scenarios seeded directly into the database. | No Admin CMS UI in Phase 1; updates are delivered via controlled database seed scripts. |

## 3. Core User Journeys (Golden Paths)
- `J1 (Learner): Sign in and open Speaking Hub -> select a preset topic and resume or start a lesson on the vertical roadmap -> enter the lesson workspace with streak and topic progress visible [Maps to: C1 -> C2]`
- `J2 (Learner): Review lesson scenario, goals, and key EN/VI sentence patterns -> pick a conversation role and listen to model audio -> transition directly into Shadowing [Maps to: C2 -> C3]`
- `J3 (Learner): Complete turn-by-turn Shadowing (Listen -> Mimic -> Word Match) -> inspect missed words and STT transcript, retry or skip turns -> advance to scripted Role-Play [Maps to: C3 -> C4]`
- `J4 (Learner): Switch or confirm role in Role-Play -> speak highlighted lines via guided turn-by-turn recording ("Ghi âm lượt của bạn", Pause, Skip) while partner lines play back -> move to Free-Form AI Conversation [Maps to: C4 -> C5]`
- `J5 (Learner): Review clarification phrases and select a scenario -> complete an unscripted conversation with the AI tutor -> mark lesson completed, unlock next lesson, and increment daily streak [Maps to: C5 -> C1]`

## 4. Core Capability Map & MVP Cutline

| ID | Capability | Priority | Phase | Candidate Feature Slug | Depends On | Summary |
| :--- | :--- | :---: | :---: | :--- | :--- | :--- |
| C1 | Speaking Hub, Topic Roadmap & Streak | `P0` | `Phase 1` | `001-speaking-hub` | `-` | Browse preset Lesson-track topics with CEFR tags, track topic progress and daily streak, and navigate independent per-topic sequential lesson roadmaps (`Completed`, `Current`, `Locked`). |
| C2 | Lesson Context, Role Setup & Key Patterns | `P0` | `Phase 1` | `002-lesson-context` | `C1` | Present lesson scenario metadata, selectable learner roles, communicative goals, and key `EN -> VI` sentence patterns with TTS playback inside the tabbed lesson shell. |
| C3 | Turn-by-Turn Shadowing Practice | `P0` | `Phase 1` | `003-shadowing-practice` | `C2` | Guide learners through `Listen -> Mimic -> Word Match` per dialogue turn with browser STT word-match scoring, highlighted missed words, transcript display, retry, and skip. |
| C4 | Scripted Turn-Based Role-Play | `P0` | `Phase 1` | `004-scripted-roleplay` | `C2` | Run scripted alternating dialogues with on-demand role switching, per-bubble translation and audio replay, and guided turn-by-turn recording (`"Ghi âm lượt của bạn"`, Pause, Skip) on learner turns. |
| C5 | Free-Form AI Conversation & Completion | `P0` | `Phase 1` | `005-ai-conversation` | `C2` | Provide repair/clarification phrases, scenario selection, and unscripted backend-proxied AI tutor conversation that completes the lesson and updates learner progress and streak. |
| C6 | Lesson Vocabulary Tab & Memory Vault | `P1` | `Phase 2` | `006-vocabulary-vault` | `C2` | Add dedicated Vocabulary tab per lesson plus a cross-lesson review and saved-word vault. |
| C7 | Quick Lesson Search (`Ctrl+K`) | `P1` | `Phase 2` | `007-lesson-search` | `C1` | Add top-bar command palette search across topics, lessons, and key sentence patterns. |
| C8 | Real-World Career & IELTS Tracks | `P2` | `Phase 2` | `008-specialized-tracks` | `C1, C5` | Expand Speaking Hub with `Real-World` (interviews/negotiations) and `IELTS` exam-room speaking tracks. |

### MVP Release Cutline
- **In MVP (`P0`):** `C1`, `C2`, `C3`, `C4`, `C5` — built on top of the existing `Identity & Auth` foundation documented in [docs/architecture.md](architecture.md), seeded with `2–3` A1–A2 topics (`5–10` complete lessons per topic) under the `Lessons` speaking track, with strict sequential lesson unlocking scoped independently per topic.
- **Deferred (`P1/P2`):** `C6` (Vocabulary tab & Memory Vault), `C7` (`Ctrl+K` quick search), and `C8` (`Real-World` & `IELTS` tracks).

## 5. Domain Glossary & Product/UX Principles

| Term | Definition | Aliases to Avoid |
| :--- | :--- | :--- |
| Topic | A themed speaking collection tagged with a CEFR level (e.g., A1) containing an ordered sequence of lessons. | Course, Module |
| Lesson | A single speaking unit with a scenario, two selectable roles, a multi-turn script, key patterns, and free-chat scenarios. | Exercise, Quiz |
| Shadowing | A 3-step per-turn drill (`Listen -> Mimic -> Word Match`) comparing learner speech against the target sentence. | Dictation, Phoneme Test |
| Scripted Role-Play | Turn-based recitation of a lesson's dialogue where the learner speaks their chosen role's highlighted turns. | Free Chat, Acting Mode |
| Free-Form AI Conversation | Unscripted voice/text dialogue with the AI tutor within a chosen lesson scenario using learned patterns. | Chatbot, Open Prompt |
| Daily Streak | Count of consecutive calendar days on which the learner completes at least one qualifying speaking lesson. | Score, XP |

### Product & UX Principles
- **Preserve Reference Structure & Workflows, Refresh Visual Theme:** Retain the overall information architecture, screen hierarchy, and 4-step lesson workflows from the reference designs while applying a completely new visual theme during Step 2 (`np-ui-design` / `docs/specs/_shared/DESIGN.md`). No colors, typography, or spacing tokens are locked here.
- **Topic-Scoped Sequential Progression:** Each topic acts as an independent sequential roadmap — learners unlock `Locked` lessons strictly by completing the preceding lesson within that topic (no free-jump bypass).
- **Scaffold Before Free Speaking:** Always lead learners from clear bilingual context and model audio (`Context` -> `Shadowing` -> `Role-Play`) into unscripted `AI Conversation`, while still offering a direct shortcut for confident learners.
- **Immediate, Encouraging Feedback:** Every spoken turn produces instant, actionable visual feedback (matched word ratio, highlighted unrecognized words, raw transcript, and one-click retry or skip) without punitive blockers.
- **Bilingual Clarity (`EN -> VI`):** Keep target speaking content in natural English while providing on-demand Vietnamese instructions, goals, and bubble-level translations to minimize cognitive friction.

## 6. Non-Functional Expectations, External Dependencies & Risks
- **Authentication & Authorization:** Inherit the existing JWT Bearer authentication and `BaseApiController` `[Authorize]` model from [docs/architecture.md](architecture.md). All learner progress, streak, and AI conversation history endpoints MUST enforce strict resource ownership (anti-IDOR).
- **Privacy & PII:** Do not persist raw user audio recordings in MVP; transmit only text transcripts required for AI conversation turns and never log PII, prompts containing sensitive user data, or API keys.
- **Platform & Accessibility:** Desktop-first responsive web app targeting Chromium browsers (Chrome, Edge) for Web Speech API TTS/STT compatibility; gracefully detect unsupported browsers or denied microphone permissions with clear fallback messaging; support keyboard navigation and visible focus states.
- **Performance:** Speaking Hub and Lesson Context pages render initial content in `<= 1.5s` on standard broadband; browser TTS/STT feedback appears immediately after utterance end; AI conversation replies target `<= 3.0s` median latency with rate limiting (`PerIpPolicy` + per-user turn caps).

### External Dependencies
- **Browser Web Speech API (`SpeechSynthesis` & `SpeechRecognition`):** Zero-cost client-side TTS model playback and STT word matching for Shadowing and Role-Play; accuracy and availability vary by browser engine (best on Chrome/Edge).
- **Backend-Proxied LLM API (Provider TBD in Open Decisions):** Generates contextual, in-role replies and completion checks for Free-Form AI Conversation via a `DailySpeak.Infra` adapter; subject to token cost, rate limits, and latency.

### Assumptions & Risks
| Assumption / Risk | Impact | Mitigation |
| :--- | :--- | :--- |
| Web Speech API STT is unsupported in Firefox/Safari or misrecognizes accented speech | High — blocks or frustrates Shadowing and Role-Play learners | Show browser-compatibility notice on unsupported engines, allow `Skip Turn` and `Retry`, and keep STT behind a shared hook (`apps/web/src/hooks/`) for future Cloud STT swap. |
| LLM API cost spikes or latency degradation during Free-Form AI Conversation | High — breaks lesson completion or exceeds budget | Enforce per-user daily turn/session quotas, concise system prompts, and graceful timeout/retry handling in backend adapter. |
| Seeded MVP content is too sparse to demonstrate streak and roadmap value | Medium — weakens validation of core retention loop | Seed `2–3` focused A1–A2 everyday topics with `5–10` complete lessons each before MVP launch to validate multi-day streaks and sequential unlocking. |

## 7. Explicit Out-of-Scope Boundaries
- **Non-Speaking Skills:** Listening, Reading, and Writing modules shown in multi-skill reference apps are excluded to keep DailySpeak laser-focused on speaking.
- **Monetization, Billing & Creator Marketplace:** Subscription plans, upgrade paywalls, payment gateways, and "Become a Creator" workflows are out of scope for Phase 1.
- **Admin Content CMS:** No web UI for creating or editing topics/lessons in MVP; curriculum content is managed via database seed data.
- **Paid Cloud TTS/STT & Phoneme-Level Scoring:** Paid speech APIs (Azure Speech, Whisper, ElevenLabs) and acoustic phoneme grading are deferred until post-MVP validation.
- **Social Features & Native Mobile Apps:** Leaderboards, peer-to-peer speaking rooms, and iOS/Android native apps are excluded from Phase 1.

## 8. Open Decisions (Resolve P0 Items Before Lock)
- [x] `[P0]` **MVP Seeded Curriculum Volume:** Resolved — seed `2–3` A1–A2 everyday topics with `5–10` complete lessons each for Phase 1.
- [x] `[P0]` **Lesson Unlocking Rule:** Resolved — `Locked` lessons require strict sequential completion within each topic (each topic maintains its own independent sequential unlock track).
- [x] `[P1]` **LLM Provider & Usage Quota:** Resolved — use Google Gemini API (`gemini-2.5-flash`) behind a `DailySpeak.Infra` port/adapter (with a deterministic `Testing` stub); MVP limits are `50` learner turns/user/day and max `10` learner turns/session.
- [x] `[P1]` **AI Tutor Persona & Branding:** Resolved — AI tutor name locked as **Luka** across `002-lesson-context` through `005-ai-conversation`.
- [x] `[P1]` **Theme Polarity Default:** Resolved — **Light mode only** in Phase 1 (locked in `docs/specs/_shared/DESIGN.md`).
