---
feature: 001-speaking-hub
task_type: frontend
sop_step: step-4
status: completed
revision: 1
effort_budget: small
baseline_commit: "abe04dfbb0c5a3837b5d9fb33c869cb5166b91d5"
---

# Implementation Plan: Speaking Hub Stitch UI Alignment (`001-speaking-hub`) (Step 4 — Frontend)

- **Feature Spec:** `docs/specs/001-speaking-hub/spec.md` (v1.1)
- **Visual Contract (Verified via Stitch MCP):**
  - `projects/8363484811479868116/screens/node_8559872453195631133` (*Luyện nói — DailySpeak*)
  - `projects/8363484811479868116/screens/node_13842531399325448236` (*Đăng nhập — DailySpeak*)
  - `projects/8363484811479868116/screens/node_1877210245208210542` (*Đăng ký — DailySpeak*)
- **Design System:** `docs/specs/_shared/DESIGN.md`
- **Canonical API Contract:** `contracts/openapi.yaml` (`apps/web/src/types/openapi.generated.ts`)
- **Created:** `2026-12-30 08:40`
- **Rollback Checkpoint (Stamped at Step 6):** `TBD (Git Commit Hash / Tag: checkpoint/001-speaking-hub-v1.0)`

## 1. Business Summary & Acceptance Gate

- **Summary:** Align the existing mock-backed `001-speaking-hub` Frontend UI (`speaking-shell.tsx`, `topic-selector-strip.tsx`, `lesson-roadmap.tsx`, `topic-summary-rail.tsx`, `auth-modal.tsx`, `login-form.tsx`, `register-form.tsx`) to match the exact layout anatomy, card density, icon placement, and visual hierarchy of the three approved Stitch screens (`node_8559872453195631133`, `node_13842531399325448236`, `node_1877210245208210542`) without changing API contracts, hooks, MSW handlers, or module boundaries.
- **Acceptance Gate Commands (resolved from `apps/web/AGENTS.md` & `harness/checks.tsv`):**
  - Inside `apps/web/`: `yarn check-types`, `yarn lint`, `yarn test --run`, `yarn build` (all `exit 0`)
  - Repo root: `node harness/checks/run-all.mjs --phase pre-commit` (`exit 0`, zero `[BS-1]` suppressions)

## 2. Component Diagram (PlantUML)

```plantuml
@startuml
package "apps/web/src" {
  component "app/components/speaking-shell.tsx [MODIFIED]" as Shell
  component "app/components/auth-modal.tsx [MODIFIED]" as AuthModal
  component "features/auth/components/login-form.tsx [MODIFIED]" as LoginForm
  component "features/auth/components/register-form.tsx [MODIFIED]" as RegisterForm
  component "features/speaking-hub/components/topic-selector-strip.tsx [MODIFIED]" as TopicStrip
  component "features/speaking-hub/components/lesson-roadmap.tsx [MODIFIED]" as Roadmap
  component "features/speaking-hub/components/topic-summary-rail.tsx [MODIFIED]" as SummaryRail
  component "features/speaking-hub/components/speaking-hub-view.tsx [REUSED]" as HubView
}

Shell --> AuthModal
AuthModal --> LoginForm
AuthModal --> RegisterForm
HubView --> TopicStrip
HubView --> Roadmap
HubView --> SummaryRail
@enduml
```

## 3. Stitch Layout Anatomy (Verified from Stitch MCP)

1. **`node_8559872453195631133` (*Luyện nói — DailySpeak*):**
   - **Left Sidebar (`224px`, `#FFFFFF`, `border-r`):** Brand row (`DailySpeak` + collapse icon) -> 4 uppercase nav groups (`KỸ NĂNG`: `Luyện nghe`, `Luyện nói` active, `Đọc hiểu`, `Luyện viết` + `"Mới"` pill; `THỰC HÀNH`: `Nói chuyện Luka AI`; `KHO KÝ ỨC`: `Ôn tập`, `Vườn từ`; `CỦA BẠN`: `Hồ sơ`, `Cộng đồng sáng tạo`) -> Sidebar footer (disabled `"Nâng cấp"` pill, user avatar + `"Chuỗi N ngày"` or `"Đăng nhập"`, `"Chính sách bảo mật · Điều khoản"`).
   - **Top Header (`56px`, `#FFFFFF`):** Pill searchbar (`"Tìm bài học..."`, disabled) on left; `EN → VI`, Streak pill, disabled `"Premium"` pill, and user/login CTA on right.
   - **Page Title + 3-Column Mode Selector:** Eyebrow `"KỸ NĂNG · LUYỆN HỘI THOẠI CÙNG GIA SƯ AI LUKA"`, `Luyện nói` heading, subtitle `"Luyện hội thoại thực tế thành tiếng cùng Luka, gia sư AI của bạn."`, followed by `grid-cols-1 md:grid-cols-3 gap-3` mode cards (`Bài học` active with `2px solid #0F766E` + 40px icon circle + subtitle + mono count; `Thực chiến` and `IELTS` disabled).
   - **Topic Strip (`CHỌN CHỦ ĐỀ ĐỂ LUYỆN`):** Unboxed section directly on `#FAF9F6` canvas with CEFR filter pills (`Tất cả`, `A1`, `A2`) + `grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-2.5` compact topic cards (`w-7 h-7` circular CEFR badge, teal pin icon on selected card, concise title, inline progress bar + mono ratio) alongside disabled `B1`–`C2` showcase cards (`B1` blue, `B2` indigo, `C1` purple, `C2` amber).
   - **Main 12-Col Split (`8` cols Roadmap + `4` cols Rail):**
     - *Hero Banner:* Solid `#0F766E` `rounded-xl p-5` with `"CHỦ ĐỀ X"` + topic title on left and `56px × 56px` white circular Luka AI robot icon on right.
     - *Vertical Lesson Timeline (`pl-8` + `w-0.5` spine):* Each lesson card has `40px × 40px` icon circle (`Completed`: green tint, `Current`: solid teal, `Locked`: stone), `"BÀI X · <TAG>"` eyebrow + title, top-right status badge (`Đã xong` green, `Bài hiện tại` amber `#FEF3C7`, `Đã khoá` white/stone), indented description, and bottom-right CTA (`ÔN LẠI →`, `BẮT ĐẦU`, `Chuyển đến bài này →`). Final milestone `"Hoàn thành chặng"` is a compact horizontal bar (`px-5 py-3.5`) with trophy circle.
     - *Right Rail:* Compact Progress card (`"BÀI HỌC X/Y · <TOPIC>"` + inline progress bar + `"Đã xong X/Y bài"`) and horizontal Next Up card (`"TIẾP THEO · <TOPIC>"` + title on left, `"Tiếp tục →"` pill button on right).
2. **`node_13842531399325448236` & `node_1877210245208210542` (*Đăng nhập / Đăng ký Modal*):**
   - `460px` centered card (`rounded-xl p-8 bg-surface-card border-stone-border`), pill-shaped inputs (`rounded-full px-4 py-2.5 border border-stone-border`) with leading `Mail`/`Lock` icons and trailing `Eye`/`EyeOff` toggle, helper text `"Sử dụng ít nhất 8 ký tự"` under password in Register, and primary pill CTA `"Tạo tài khoản"` on Register.

## 4. Unit Contracts & Atomic Tasks (Approve Before Coding)

### - [x] FE-UI-1: Align `SpeakingShell` Sidebar & Header to Stitch `node_8559872453195631133`
- **Target File(s):** `apps/web/src/app/components/speaking-shell.tsx`
- **Parameters / Props:** Unchanged (`SpeakingShellProps`: `children: (ctx: SpeakingShellContext) => React.ReactNode`).
- **Returns / UI States:** Renders 4 uppercase nav groups (`KỸ NĂNG`, `THỰC HÀNH`, `KHO KÝ ỨC`, `CỦA BẠN`) with `Luyện nghe` before `Luyện nói` (active), `"Mới"` pill on `Luyện viết`, sidebar footer (`"Nâng cấp"` disabled pill, user avatar + `"Chuỗi N ngày"` or `"Đăng nhập"`, `"Chính sách bảo mật · Điều khoản"`), and top header (`"Tìm bài học..."` disabled searchbar, `EN → VI`, `StreakPill`, disabled `"Premium"` pill, user menu / `"Đăng nhập"`).
- **Errors:** N/A (presentational shell; delegates auth/streak errors to `StreakPill` and `AuthModal`).
- **Side Effects:** None beyond existing `openAuthModal` and `logout`.
- **Duplication Check:** Inspected `apps/web/src/app/components/speaking-shell.tsx` — single shell file for `/speaking`; no duplicate sidebar/header components exist.
- **Performance / Concurrency Notes:** Static nav arrays defined at module scope; zero extra queries or re-renders.
- **Verification:** `yarn check-types && yarn lint && yarn build`.

### - [x] FE-UI-2: Align `TopicSelectorStrip` Mode Cards & 6-Column Topic Grid to Stitch
- **Target File(s):** `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx`
- **Parameters / Props:** Unchanged (`TopicSelectorStripProps`).
- **Returns / UI States:** Renders teal eyebrow, `Luyện nói` display heading, subtitle, 3-column mode selector cards (`Bài học`, `Thực chiến`, `IELTS` with 40px icon circles and mono counts), and unboxed `CHỌN CHỦ ĐỀ ĐỂ LUYỆN` section with CEFR filter pills (`Tất cả`, `A1`, `A2`) + 6-column compact topic strip (`lg:grid-cols-6 gap-2.5`) combining live `A1`/`A2` cards (`w-7 h-7` CEFR badge, teal pin icon when selected, title, inline progress bar + mono ratio) with disabled `B1`–`C2` showcase cards (`B1` blue, `B2` indigo, `C1` purple, `C2` amber) when filter is `All`. Preserves filtered empty state (`"Chưa có chủ đề cho trình độ này"` + `"Xem tất cả chủ đề"`).
- **Errors:** N/A.
- **Side Effects:** Calls `onSelectTopic`, `onSelectLevel`, `onResetFilter` identically to existing contract.
- **Duplication Check:** Inspected `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` — single component owning mode tabs and topic strip.
- **Performance / Concurrency Notes:** Pure render over memoized `topics` prop; `tabular-nums` on mono counters prevents layout jitter.
- **Verification:** `yarn check-types && yarn lint && yarn test --run`.

### - [x] FE-UI-3: Align `LessonRoadmap` & `TopicSummaryRail` Cards to Stitch
- **Target File(s):** `apps/web/src/features/speaking-hub/components/lesson-roadmap.tsx`, `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx`
- **Parameters / Props:** Unchanged (`LessonRoadmapProps`, `TopicSummaryRailProps`).
- **Returns / UI States:**
  - `LessonRoadmap`: Solid `#0F766E` Hero Banner with `"CHỦ ĐỀ X"` eyebrow + title on left and `56px × 56px` white circular Luka robot icon on right; lesson cards with `40px × 40px` icon circle (`Completed` green tint, `Current` solid teal, `Locked` stone), `"BÀI X · <TAG>"` eyebrow, top-right status badge (`Đã xong` green, `Bài hiện tại` amber `#FEF3C7`, `Đã khoá` white/stone), indented description, bottom-right CTA (`ÔN LẠI →`, `BẮT ĐẦU`, `Chuyển đến bài này →`), accessible locked-lesson hint, and compact horizontal `"Hoàn thành chặng"` milestone bar.
  - `TopicSummaryRail`: Compact Progress card (`"BÀI HỌC X/Y · <TOPIC>"` + inline bar + `"Đã xong X/Y bài"`) and horizontal Next Up card (`"TIẾP THEO · <TOPIC>"` + title on left, `"Tiếp tục →"` pill button on right), plus Guest Preview prompt card.
- **Errors:** Preserves inline error + `"Thử lại"` banner and loading skeletons.
- **Side Effects:** Preserves `onRequireAuth`, `onNavigateToLesson`, and `lockedHintLessonSlug`.
- **Duplication Check:** Inspected `lesson-roadmap.tsx` and `topic-summary-rail.tsx` — no sibling roadmap or rail components exist.
- **Performance / Concurrency Notes:** Zero additional hooks or network calls.
- **Verification:** `yarn check-types && yarn lint && yarn test --run`.

### - [x] FE-UI-4: Align `AuthModal`, `LoginForm`, `RegisterForm` & Sync Test Assertions
- **Target File(s):** `apps/web/src/app/components/auth-modal.tsx`, `apps/web/src/features/auth/components/login-form.tsx`, `apps/web/src/features/auth/components/register-form.tsx`, `apps/web/src/features/auth/components/__tests__/register-form.test.tsx`, `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx`
- **Parameters / Props:** Unchanged (`AuthModalProps`, `LoginFormProps`, `RegisterFormProps`).
- **Returns / UI States:** Pill-shaped inputs (`rounded-full`) with leading `Mail`/`Lock` icons and trailing `Eye`/`EyeOff` toggles, `"Sử dụng ít nhất 8 ký tự"` helper text under password in Register, and `"Tạo tài khoản"` primary CTA in Register. Updates test selectors in `register-form.test.tsx` (`/^tạo tài khoản$/i`) and `speaking-hub-view.test.tsx` (`Đã xong X/Y bài` / updated progress display if asserted) without weakening any assertion.
- **Errors:** Preserves inline `role="alert"` server error and Zod validation messages.
- **Side Effects:** None.
- **Duplication Check:** Inspected `login-form.tsx`, `register-form.tsx`, and `auth-modal.tsx` — single auth modal and form pair.
- **Performance / Concurrency Notes:** Pure UI/styling refinement; keeps `isPending` submit lock intact.
- **Verification:** `yarn check-types && yarn lint && yarn test --run && yarn build` and `node harness/checks/run-all.mjs --phase pre-commit`.

## 5. Affected Files & File Budget (Granularity Gate)

- **Anchor Comparison:** `0` new files vs. `17` new files in baseline `001-speaking-hub` FE plan. Strictly `8`–`9` modified UI/test files.

| Action | File Path | Justification |
| :--- | :--- | :--- |
| MODIFIED | `apps/web/src/app/components/speaking-shell.tsx` | Align sidebar 4-group layout, `"Mới"` badge, `"Nâng cấp"` / `"Premium"` disabled pills |
| MODIFIED | `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` | Align 3-col mode cards and 6-col unboxed topic + `B1`–`C2` showcase grid |
| MODIFIED | `apps/web/src/features/speaking-hub/components/lesson-roadmap.tsx` | Align hero banner Luka icon, 40px lesson icon circles, amber current badge, milestone bar |
| MODIFIED | `apps/web/src/features/speaking-hub/components/topic-summary-rail.tsx` | Align compact progress bar card and horizontal `"Tiếp tục →"` Next Up card |
| MODIFIED | `apps/web/src/app/components/auth-modal.tsx` | Align modal header spacing and visual polish to Stitch `node_13842531399325448236` / `node_1877210245208210542` |
| MODIFIED | `apps/web/src/features/auth/components/login-form.tsx` | Align pill inputs with leading Mail/Lock icons |
| MODIFIED | `apps/web/src/features/auth/components/register-form.tsx` | Align pill inputs, `"Sử dụng ít nhất 8 ký tự"` hint, and `"Tạo tài khoản"` CTA |
| MODIFIED | `apps/web/src/features/auth/components/__tests__/register-form.test.tsx` | Update submit button query to `/^tạo tài khoản$/i` |
| MODIFIED | `apps/web/src/features/speaking-hub/components/__tests__/speaking-hub-view.test.tsx` | Sync progress text assertion if adjusted by `TopicSummaryRail` Stitch layout |

- **Not Changing:**
  - `contracts/openapi.yaml`, `apps/web/src/types/openapi.generated.ts`, `services/api/**`, `harness/**`
  - `apps/web/src/features/speaking-hub/api/**`, `apps/web/src/testing/mocks/**`, `apps/web/src/lib/**`, `apps/web/src/app/router.tsx`

## 6. Codebase Context & Reuse Anchors

- `apps/web/src/app/components/speaking-shell.tsx` — Persistent shell hosting sidebar, header, `StreakPill`, and `AuthModal`.
- `apps/web/src/features/speaking-hub/components/topic-selector-strip.tsx` — Mode tabs, CEFR filter, and topic cards.
- `apps/web/src/features/speaking-hub/components/lesson-roadmap.tsx` & `topic-summary-rail.tsx` — Main 12-col roadmap and right rail.
- `apps/web/src/features/auth/components/login-form.tsx` & `register-form.tsx` — Auth forms rendered inside `AuthModal`.

## 7. UI States & Test / Edge-Case Data Matrix

| Scenario | Mock / Input Payload | Expected UI / Assertion |
| :--- | :--- | :--- |
| Guest Preview | Unauthenticated `/speaking` | Mode cards, 6-col topic grid (`A1`–`C2` showcase), roadmap in read-only mode, Guest Prompt card |
| Authenticated Populated | `1/6` completed in Topic 1 | `"Đã xong"` green, `"Bài hiện tại"` amber, `"Đã khoá"` stone, compact progress + horizontal `"Tiếp tục →"` |
| Auth Modal Login/Register | Pill inputs with Mail/Lock icons | Inline error preserved on `401`/`409`; Register button `"Tạo tài khoản"` |

## 8. Revision History

| Revision | Date | Summary of Human Feedback & Changes |
| :--- | :--- | :--- |
| 1 | `2026-12-30` | Initial draft aligning `001-speaking-hub` UI strictly to Stitch MCP layouts. |
