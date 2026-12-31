# Change Log: Speaking Hub, Topic Roadmap & Streak (001-speaking-hub)

- **Date:** 2026-12-30
- **Feature:** `001-speaking-hub`
- **Scope:** `FE / BE / DB / Contract / Docs`
- **Requester / Reason:** Track B Step 6 E2E Verification & Gate 6 Acceptance (`001-speaking-hub` MVP)
- **Delta Summary:**
  - Delivered unified `/speaking` Speaking Hub (guest preview, in-page `AuthModal`, 6-column topic selector, sequential roadmap, and Daily Streak pill) backed by .NET 10 Clean Architecture API and Wave 1 MSSQL schema (`3` topics, `18` lessons `en -> vi`).
  - Enabled `FrontendCors` policy in `Program.cs` and verified live FE–BE–DB (`DailySpeak_Test`) integration, reload persistence, locked-lesson guard, timezone streak boundary, `401`/`404` envelopes, and Stitch visual parity.
- **Verification:** Playwright E2E (`3/3 passed`), live HTTP `401`/`404` checks, and `harness/checks/run-all.mjs --phase pre-push` exit `0`.
- **Commit / PR / Checkpoint:** `7c6cfd8` | `PR #<TBD>` | `Tag: checkpoint/001-speaking-hub-v1.0`
