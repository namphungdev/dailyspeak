---
name: "DailySpeak"
description: "A warm, encouraging light-first design system for conversational language learning with an AI tutor, pairing geometric sans-serif headings with crisp humanist UI and monospace counters."
stitch_project_id: "projects/8363484811479868116"
stitch_design_system_asset: "assets/canvas_node_node_7633731921273306653"
---

## Overview

DailySpeak is a **light-mode-only** conversational language learning interface designed to feel like a calm, crisp study notebook. Warm paper surfaces (`#FAF9F6`) and pure white primary cards (`#FFFFFF`) are framed by subtle stone borders (`#E7E5E4`), pairing **Deep Teal** (`#0F766E`) for active states and primary actions, **Completed Green** (`#15803D`) strictly for passed/completed states, **Streak Amber** (`#D97706`) for momentum and partial-match highlights, and **Recording Red** (`#BA1A1A`) for live microphone capture and errors.

- **Brand Tone:** Warm, calm, encouraging, and focused — guiding learners one step at a time without visual clutter or heavy gamification.
- **Visual Atmosphere & Density:** Airy Warm Paper Minimalism with Tonal Layering — generous whitespace (`24px` page padding, `20px`–`24px` section rhythm), `1px` and `2px` low-contrast borders, and crisp typographic hierarchy.
- **Target Experience:** Seamless progression across dashboard discovery, focused lesson flows (`01`–`04`: `"01 Bối cảnh"`, `"02 Shadowing"`, `"03 Role-play"`, `"04 Trò chuyện"`; Vocabulary deferred to Phase 2), and authentication.

## Colors

The palette is **light mode only**, anchored on Warm Paper (`#FAF9F6`) and pure white (`#FFFFFF`) with Stone borders (`#E7E5E4`) and Charcoal ink (`#1C1917`).

- **Primary (Deep Teal `#0F766E`):** Drives primary CTAs, active step navigation pills (`#0F766E` fill, `#FFFFFF` text), active sidebar navigation (`#CCFBF1` @ `35%` fill, `1px solid rgba(15, 118, 110, 0.3)`), active mode/topic/role cards (`#CCFBF1` @ `35%`–`40%`, `2px solid #0F766E`), the solid Topic Hero Banner (`#0F766E`), completed timeline checkmarks (`#0F766E` circle with `4px` `#FAF9F6` ring), circular audio speaker buttons (`#0F766E` fill, `#FFFFFF` icon), and progress bar fills.
- **Secondary (Completed Green `#15803D`):** Strictly reserved for completed/passed status badges (`#DCFCE7` container, `1px solid rgba(21, 128, 61, 0.4)`, `#14532D` text) and completed lesson icon containers—**never** used for uncompleted checklists, uncompleted objective numbers, or active-step navigation.
- **Tertiary (Amber `#D97706`):** Reserved for streak/status callouts (`#FEF3C7` container, `#92400E` text), partial-match score pills (`#FEF3C7` with `1px solid rgba(217, 119, 6, 0.3)`), wavy unmatched-word underlines (`#D97706` wavy underline + `#92400E` text), section eyebrow labels (`#92400E`), and `C2` CEFR badges.
- **Error (Red `#BA1A1A`):** Strictly reserved for active recording/live mic status (`#FFDAD6` container, `2px solid #BA1A1A` sub-step border, `#BA1A1A` live indicator dot, `#BA1A1A` Stop button with `4px` `#FFDAD6` ring) and speech/validation error messages (`#BA1A1A`).
- **Surface Hierarchy & Neutrals:**
  - *Seamless Lesson Workspace Canvas:* `#F3F4F6` (`surface-workspace`) — neutral light-gray backdrop for seamless 2-column lesson workspaces so pure `#FFFFFF` cards lift cleanly without vertical divider lines
  - *Page Canvas:* `#FAF9F6` (`background` / `surface` / `surface-bright`)
  - *Main Content Cards & App-Shell Chrome:* `#FFFFFF` (`surface-container-lowest`) — always solid `#FFFFFF` on headers, left navigation rail, and cards (avoid translucent `/90` or `/95` tints)
  - *Secondary / Upcoming / Inactive Cards:* `#F5F4F1` (`surface-container-low`)
  - *Muted Pill / Locked Surface:* `#EFEFED` (`surface-container`)
  - *Progress Track / Disabled Fill:* `#E7E5E4` (`surface-container-high` / `outline-variant`)
  - *Ink & Borders:* `#1C1917` primary ink, `#57534E` secondary ink, `#78716C` (`outline`), `#E7E5E4` (`1px` default card border)
- **CEFR Progressive Level Badges (`A1`–`C2`):** `A1`/`A2` (`#CCFBF1` @ `70%`, `1px solid rgba(15, 118, 110, 0.35)`, `#115E59`), `B1` (`#EFF6FF`, `1px solid #BFDBFE`, `#1D4ED8`), `B2` (`#EEF2FF`, `1px solid #C7D2FE`, `#4338CA`), `C1` (`#FAF5FF`, `1px solid #E9D5FF`, `#7E22CE`), `C2` (`#FEF3C7`, `1px solid rgba(217, 119, 6, 0.4)`, `#92400E`).

```yaml
colors:
  light:
    primary: "#0F766E"
    on-primary: "#FFFFFF"
    primary-container: "#CCFBF1"
    on-primary-container: "#115E59"
    secondary: "#15803D"
    on-secondary: "#FFFFFF"
    secondary-container: "#DCFCE7"
    on-secondary-container: "#14532D"
    tertiary: "#D97706"
    on-tertiary: "#2A2A2A"
    tertiary-container: "#FEF3C7"
    on-tertiary-container: "#92400E"
    error: "#BA1A1A"
    on-error: "#FFFFFF"
    error-container: "#FFDAD6"
    on-error-container: "#93000A"
    background: "#FAF9F6"
    on-background: "#1C1917"
    surface: "#FAF9F6"
    surface-workspace: "#F3F4F6"
    surface-dim: "#E7E5E4"
    surface-bright: "#FAF9F6"
    surface-container-lowest: "#FFFFFF"
    surface-container-low: "#F5F4F1"
    surface-container: "#EFEFED"
    surface-container-high: "#E7E5E4"
    surface-container-highest: "#DFDDD9"
    on-surface: "#1C1917"
    surface-variant: "#CCFBF1"
    on-surface-variant: "#57534E"
    outline: "#78716C"
    outline-variant: "#E7E5E4"
    inverse-surface: "#1C1917"
    inverse-on-surface: "#FAF9F6"
    inverse-primary: "#5EEAD4"
```

## Typography

DailySpeak pairs **Plus Jakarta Sans** (`600`, `700`) for display titles and lesson headings, **Inter** (`400`, `500`, `600`) for UI controls, body copy, and labels, and **Spline Sans Mono** (`500`, always paired with `tabular-nums`) for step numbers (`01`–`04`), turn counters, and progress ratios.

```yaml
typography:
  display-lg:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 36px
    fontWeight: 700
    lineHeight: 44px
    letterSpacing: -0.5px
  display-lg-mobile:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 28px
    fontWeight: 700
    lineHeight: 36px
    letterSpacing: -0.25px
  headline-lg:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 28px
    fontWeight: 700
    lineHeight: 36px
    letterSpacing: -0.25px
  headline-md:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 22px
    fontWeight: 700
    lineHeight: 30px
    letterSpacing: -0.15px
  headline-sm:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 18px
    fontWeight: 700
    lineHeight: 26px
    letterSpacing: 0px
  title-lg:
    fontFamily: "Inter"
    fontSize: 18px
    fontWeight: 600
    lineHeight: 26px
    letterSpacing: 0px
  title-md:
    fontFamily: "Inter"
    fontSize: 15px
    fontWeight: 600
    lineHeight: 22px
    letterSpacing: 0px
  title-sm:
    fontFamily: "Inter"
    fontSize: 13px
    fontWeight: 600
    lineHeight: 18px
    letterSpacing: 0.1px
  body-lg:
    fontFamily: "Inter"
    fontSize: 15px
    fontWeight: 400
    lineHeight: 22px
    letterSpacing: 0px
  body-md:
    fontFamily: "Inter"
    fontSize: 14px
    fontWeight: 400
    lineHeight: 20px
    letterSpacing: 0px
  body-sm:
    fontFamily: "Inter"
    fontSize: 12px
    fontWeight: 400
    lineHeight: 18px
    letterSpacing: 0.1px
  label-lg:
    fontFamily: "Inter"
    fontSize: 13px
    fontWeight: 600
    lineHeight: 18px
    letterSpacing: 0.2px
  label-md:
    fontFamily: "Inter"
    fontSize: 12px
    fontWeight: 600
    lineHeight: 16px
    letterSpacing: 0.3px
  label-sm:
    fontFamily: "Inter"
    fontSize: 12px
    fontWeight: 600
    lineHeight: 14px
    letterSpacing: 0.5px
  mono-sm:
    fontFamily: "Spline Sans Mono"
    fontSize: 12px
    fontWeight: 500
    lineHeight: 16px
    letterSpacing: 0.2px
```

## Layout

All shells follow a `4px` base grid and `8px` primary spacing rhythm on a `#FAF9F6` canvas:

- **Persistent App Shell (Shared Across All 31 Screens — 15 Desktop + 16 Mobile):** Every DailySpeak view — including the Home Dashboard (`/`), the Speaking Hub (`/speaking`), in-page Auth Modals, the `01`–`04` Lesson Workspace tabs, and the Live Conversation route (`/speaking/roleplay/:lessonSlug`) — renders inside a persistent `224px` left navigation rail (`#FFFFFF`, `1px` right border `#E7E5E4`, `px-3 py-4`, topped with `32px × 32px` parrot brand mark and `#0F766E` wordmark) and `56px` (`h-14`) solid `#FFFFFF` top header bar (`24px` horizontal padding, clean pill search bar without shortcut badges, `EN -> VI` pill, Daily Streak pill, and `Login` or user avatar menu). The left sidebar and top header bar are **never** hidden on lesson or live conversation routes. Desktop `<aside>` MUST stay viewport-locked (`sticky top-0 h-screen overflow-hidden`; mobile drawer `h-full overflow-hidden`) with a 3-tier flex-column layout: pinned `shrink-0` logo header, `min-h-0 flex-1 overflow-y-auto` scrollable navigation body, and pinned `shrink-0` footer so the sidebar footer never drifts to the bottom of tall pages. In Guest mode (`node_9421399004365725247` / `node_14682445135170961976`), the top header hides the Daily Streak pill and user menu in favor of a primary `#0F766E` `"Đăng nhập"` pill, and the sidebar footer hides `"Nâng cấp"` and the user card in favor of a full-width primary `#0F766E` `"Đăng nhập"` pill above `"Chính sách bảo mật · Điều khoản"`.
- **Home Dashboard (`/` — `node_16633350072433784156` Desktop & `node_13133954266979967598` Mobile):** Centered `max-width: 1060px` workspace on `#F3F4F6` (`surface-workspace`) canvas inside the Persistent App Shell (`px-6 py-6`, `gap-6` Desktop; `px-4 py-4`, `gap-4` Mobile). Desktop (`>= 1024px`) uses a `12`-column grid (`gap-6 items-start`): left `7` columns stack `card-hero` above `card-continue` (`p-6`, `gap-5`), and right `5` columns render `card-streak` (`p-6`, `gap-5`); all three cards use `#FFFFFF`, `1px solid #E7E5E4`, `rounded-xl`, and `soft-card-shadow`. Mobile (`< 768px`) stacks all three cards vertically (`p-5`, `gap-4`, full-width pill CTAs).
- **Dashboard Content (`/speaking`):** Centered `max-width: 1060px` workspace (`24px` padding, `24px` section gap) inside the Persistent App Shell with `3`-column mode tabs (`12px` gap), `6`-column CEFR topic grid (`10px` gap), and `12`-column main split (`8` cols timeline + `4` cols summary cards, `24px` gap). In Guest mode (`node_9421399004365725247`), the 4-column right rail renders a single `"Chế độ xem trước"` login CTA card (`#FFFFFF`, `1px solid #E7E5E4`, `rounded-xl`, `p-5`) with one full-width primary `#0F766E` `"Đăng nhập"` pill CTA.
- **Focused Lesson Workspace (`01`–`04` Tabs Inside Persistent App Shell):** Centered single-column container (`max-width: 920px`, `px-6 py-6` = `24px` padding, `gap-5` / `gap-6` = `20px`–`24px` vertical rhythm) inside the App Shell main canvas following a strict 4-band vertical flow:
  1. **Contextual Header:** `36px × 36px` circular back button (`arrow_back`) + `headline-lg` lesson title (`14px` horizontal gap).
  2. **Step Navigation Pills:** `flex-wrap` row (`8px` gap) of pill tabs (`01`–`04`: `"01 Bối cảnh"`, `"02 Shadowing"`, `"03 Role-play"`, `"04 Trò chuyện"`).
  3. **Main Content:** Sub-step bars, `16px`–`20px`-padded cards, or dialogue turn stream (`14px` gap).
  4. **Footer Controls:** `12px` top padding (`border-t border-[#E7E5E4]` on multi-turn screens), segmented progress bar (`12px` gap), and full-width or `2`-column (`sm:grid-cols-2`, `12px` gap) pill CTAs.
- **Scenario Selection Modal (`04 Trò chuyện — Chọn tình huống`, `node_13463865056044045004`):** Centered overlay dialog (`rounded-xl`, `#FFFFFF` surface, `1px solid #E7E5E4`, `shadow-sm`) over the `04 Conversation` readiness view containing the active role badge, a segmented `Phong cách trò chuyện` toggle (`Có hướng dẫn` / `Tự nhiên`), and `2` clickable scenario cards.
- **Seamless 2-Column Live Conversation View (`04 Trò chuyện — Trực tiếp`, `node_2442212647883733809` & Mobile `node_13373687411280058972`):** Dedicated route (`/speaking/roleplay/:lessonSlug?role=a&variation=v1&realism=coach`) rendered **inside the Persistent App Shell** (keeping the left sidebar and top header bar visible on desktop, and the Sticky Top Header + Sticky Bottom Nav on mobile). It **hides** the `01`–`04` step pills and replaces them with a `56px` (`h-14`) solid `#FFFFFF` session header (`36px` `arrow_back` to `04 Conversation`, `CEFR · LESSON · SCENARIO` `#0F766E` label + `headline-sm` title, `mono-sm tabular-nums` turn counter `X/10` + progress bar, and `#FFFFFF` outline `"Kết thúc"` pill with `shadow-sm`). Below the header, the desktop 2-column workspace sits on a seamless `#F3F4F6` (`surface-workspace`) canvas **without** a vertical divider border: a `256px` left reference rail (`pl-4 pr-1.5 py-4`, `16px` gap) for floating `#FFFFFF` Objective & Useful Phrase cards (`"Mục tiêu của bạn"`, `"Mẫu câu hữu ích"`), paired with a `flex-1` main stage (`pl-3 pr-4 py-4`, `18px` gap) containing the AI Voice Orb, live chat stream, and clean voice/keyboard composer. On `< 1024px` / mobile viewports, the left reference rail collapses into an expandable `"Mục tiêu & Mẫu câu"` accordion/drawer directly below the session header.
- **Mobile Shell (`390px` viewport):**
  1. **Sticky Top Header (`h-14`, `#FFFFFF`, `1px` bottom border `#E7E5E4`):** `px-4` (`px-3` in guest mode) with left `36px × 36px` circular search button (showcase/disabled in MVP), centered horizontal DailySpeak logo (`h-7` logged-in / `h-6` guest), and right utility cluster: compact `VI` language pill (`px-2 py-0.5 rounded-full bg-[#F5F4F1] border border-[#E7E5E4]`) paired with either a `32px × 32px` circular user avatar (`#CCFBF1`, `#115E59`) in logged-in mode or a compact `#0F766E` `"Đăng nhập"` pill (`px-2 py-1 rounded-full`) in guest mode.
  2. **Main Content (`px-4 py-4`, `gap-5` = `20px` vertical rhythm):** Single combined scrollable layout on `/speaking` — `3`-column mode tabs (`grid-cols-3 gap-2`, `rounded-xl`), `3`-column × `2`-row square (`aspect-square rounded-xl p-2`) CEFR level cards (`A1`–`C2` with top-aligned badge and title; progress bar + `completed/total` ratio in logged-in mode, or lesson count `"{totalLessons} bài"` in guest mode), Topic Hero Banner, vertical lesson timeline, and stacked Progress/Next Up cards (or `"Chế độ xem trước"` CTA card in guest mode). Lesson tabs (`01`–`04`) render inside this Mobile Shell with `A1 · Bài 1` eyebrow + contextual back header + wrapping/scrollable `01`–`04` step pills.
  3. **Sticky Bottom Navigation Bar (`#FFFFFF`, `1px` top border `#E7E5E4`, `px-2 py-1.5`):** 3 equal-width tabs (`"Trang chủ"` with `home` linking to `/`, `#0F766E` with `FILL 1` icon when on `/` and `#57534E` when inactive; `"Kỹ năng"` with `mic` active `#0F766E` `FILL 1` on `/speaking` toggling `#skills-bottom-sheet`; and `"Luka AI"` with `20px × 20px` inline robot-headset icon showcase-disabled).
- **Auth Modals (`node_13842531399325448236` Login & `node_1877210245208210542` Register):** Both render as in-page `AuthModal` overlays (`460px` max-width, `32px` padding, `24px` vertical gap, `rounded-xl`, `#FFFFFF` surface, `1px solid #E7E5E4` border, `shadow-sm`, `36px × 36px` parrot brand mark) over `/` or `/speaking` without navigating away. The Register view includes an `arrow_back` button back to Login, `Email`, `Password (>= 8 chars)`, and `Confirm Password` inputs.

```yaml
spacing:
  gutter-xs: 4px
  gutter-sm: 8px
  gutter-md: 12px
  gutter-lg: 16px
  gutter-xl: 24px
  section: 32px
  page-margin: 24px
```

## Elevation & Depth

Hierarchy relies on **tonal layering, subtle `1px`/`2px` borders, and soft ambient lift** on neutral `#F3F4F6` workspaces rather than heavy drop shadows:

- **Resting Primary Cards:** `#FFFFFF` (`surface-container-lowest`) with `1px solid #E7E5E4` (`outline-variant`) and zero shadow on `#FAF9F6` pages, or **Soft Card Shadow** (`0 6px 24px -6px rgba(15, 23, 42, 0.06), 0 2px 6px -2px rgba(15, 23, 42, 0.04)`) when floating on the seamless `#F3F4F6` (`surface-workspace`) canvas.
- **Active / Selected Containers:** `#FFFFFF` or `#CCFBF1` (`35%`–`45%` opacity) with `2px solid #0F766E` (or `1px solid rgba(15, 118, 110, 0.3)`–`0.35` on subtle context/user-turn cards).
- **Active Recording Containers:** `#FFDAD6` with `2px solid #BA1A1A`.
- **Secondary / Upcoming / Locked Cards:** `#F5F4F1` (`surface-container-low`) with `1px solid #E7E5E4` and zero shadow.
- **Gradient Pill Surfaces (Live Conversation):**
  - *User Chat Bubble Pill:* `linear-gradient(135deg, #14867C 0%, #0F766E 55%, #0C5E58 100%)` with `0 6px 18px -4px rgba(15, 118, 110, 0.32)` soft teal lift.
  - *Primary Voice CTA Pill (`"Bắt đầu nói"`):* `linear-gradient(180deg, #178D83 0%, #0F766E 100%)` with `0 0 0 4px rgba(204, 251, 241, 0.65)` halo and `0 10px 24px -6px rgba(15, 118, 110, 0.42)` glow.
- **Subtle `shadow-sm`:** Reserved strictly for primary CTAs, active step pills, the Topic Hero Banner, active dashboard lesson cards, the auth card, circular `#0F766E` speaker buttons, floating status pills, and `#FFFFFF` outline icon/action pills on `#F3F4F6`.
- **Motion:** State transitions run at `120ms ease-out`, surface entrances at `240ms`, exits at `160ms`, and progress fills at `360ms` (disabled under `prefers-reduced-motion`).

```yaml
motion:
  state-change:
    duration: 120ms
    delay: 0ms
    timingFunction: ease-out
  surface-enter:
    duration: 240ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  surface-exit:
    duration: 160ms
    delay: 0ms
    timingFunction: cubic-bezier(0.3, 0, 1, 1)
  progress-fill:
    duration: 360ms
    delay: 0ms
    timingFunction: cubic-bezier(0.22, 1, 0.36, 1)
```

## Shapes

DailySpeak enforces a strict binary radius system:

- **Cards, Turn Bubbles, Banners & Auth Container:** `rounded-xl` (`20px`).
- **Buttons, Step Pills, Sub-step Bars, Role Toggles, Searchbars, Progress Segments, Status Badges & Icon/Avatar Circles:** `rounded-full` (`9999px`).
- **Stop-Recording Inner Square:** `rounded-sm` (`6px`).

```yaml
rounded:
  sm: 6px
  DEFAULT: 10px
  md: 12px
  lg: 16px
  xl: 20px
  full: 9999px
```

## Components

Canonical component specimens live in `@components/badge.html`, `@components/button.html`, `@components/card.html`, `@components/searchbar.html`, and `@components/typography.html`. Across the finalized screens, every shared component follows these exact state specs:

- **Step Navigation Pills (`px-4 py-2 rounded-full`, `6px` gap):**
  - *Active (`aria-current="step"`):* `#0F766E` fill, `#FFFFFF` `label-lg` text, `#CCFBF1` `mono-sm` `tabular-nums` step number, `shadow-sm`.
  - *Inactive:* `#FFFFFF` fill, `1px solid #E7E5E4`, `#57534E` text, hover `#F5F4F1` fill and `#1C1917` text.
- **Shadowing Sub-step Bars (`grid-cols-3 gap-2`, `px-4 py-2.5 rounded-full`):**
  - *Active (Listen / Match):* `#CCFBF1` @ `35%`, `2px solid #0F766E`, `#115E59` `label-lg`.
  - *Active Recording:* `#FFDAD6`, `2px solid #BA1A1A`, `#BA1A1A` semibold `label-lg`.
  - *Completed:* `#CCFBF1` @ `35%`, `1px solid rgba(15, 118, 110, 0.25)`, `#115E59` `label-lg`.
  - *Upcoming:* `#F5F4F1`, `1px solid #E7E5E4`, `#57534E` `label-lg`.
- **Role Selector Cards & Segmented Toggle:**
  - *2-Column Cards (`p-4 rounded-xl`, `12px` gap):* Selected uses `#CCFBF1` @ `40%`, `2px solid #0F766E`, `24px × 24px` `#0F766E` check circle (`#FFFFFF` icon), `#0F766E` `title-md`. Unselected uses `#FFFFFF`, `1px solid #E7E5E4`, `24px × 24px` `#F5F4F1` empty ring (`1px solid #E7E5E4`), `#1C1917` `title-md`.
  - *Inline Segmented Toggle (`p-1 rounded-full bg-[#F5F4F1] border border-[#E7E5E4]`):* Active option uses `#CCFBF1` @ `40%`, `2px solid #0F766E`, `#0F766E` `label-lg`; inactive uses `#57534E`.
  - *Role Summary Badges (`px-3 py-1 rounded-full`):* User role uses `#CCFBF1` @ `40%`, `2px solid #0F766E`, `#0F766E` `label-md`; AI role uses `#FFFFFF`, `1px solid #E7E5E4`, `#1C1917` `label-md`.
- **Numbered Objective Badges (`"01 Bối cảnh"` objective cards):** `24px × 24px` (`w-6 h-6 rounded-full`) soft teal (`#CCFBF1` @ `65%`, `1px solid rgba(15, 118, 110, 0.3)`, `#115E59` `label-sm` numerals — never `#15803D` green), placed inside `#FFFFFF` `1px solid #E7E5E4` `rounded-xl` containers.
- **Dialogue Turn Cards (`rounded-xl`):**
  - *Active Shadowing — Listen (`max-w-[680px] p-5`):* `#CCFBF1` @ `35%`, `2px solid #0F766E`; `#0F766E` `label-md` speaker tag, `32px × 32px` `#FFFFFF` translate button, `32px × 32px` `#0F766E` speaker button (`#FFFFFF` icon), `#1C1917` `headline-sm` prompt, `border-t border-[#0F766E]/20` action row with 7 idle bars and full-pill `#0F766E` mic CTA. Optional right-aligned `#BA1A1A` `body-sm` error below card.
  - *Active Shadowing — Recording:* Replaces speaker button with inline live pill (`#FFDAD6` @ `70%`, `1px solid rgba(186, 26, 26, 0.4)`, `6px` `#BA1A1A` dot, `#BA1A1A` `label-sm`). Action row renders `44px × 44px` circular `#BA1A1A` Stop button (`4px` `#FFDAD6` ring, `14px × 14px` `#FFFFFF` `rounded-sm` square) + 9-bar multi-color waveform + `#BA1A1A` semibold prompt.
  - *Active Shadowing — Match Result:* Unmatched words styled in `#92400E` with wavy `#D97706` underline (`underline-offset-4`), `#FEF3C7` score pill (`1px solid rgba(217, 119, 6, 0.3)`, `#92400E` `label-md`), `body-sm` feedback lines, and `#FFFFFF` outline retry pill (`px-3.5 py-1.5`, `1px solid rgba(15, 118, 110, 0.3)`, `#0F766E` text, hover `#0F766E` fill / `#FFFFFF` text).
  - *Role-play Script Turns (`p-4`):* User turns right-aligned (`#CCFBF1` @ `45%`, `1px solid rgba(15, 118, 110, 0.35)`, `28px × 28px` `#0F766E` speaker button); partner turns left-aligned (`#FFFFFF`, `1px solid #E7E5E4`, `28px × 28px` `#F5F4F1` speaker button).
  - *Upcoming Turns (`p-4`):* Left-aligned `#F5F4F1` (`1px solid #E7E5E4`, `#57534E` text) or right-aligned `#CCFBF1` @ `20%` (`1px solid rgba(15, 118, 110, 0.2)`, `#115E59` label).
- **Audio & Waveform Controls:**
  - *Speaker Buttons (`volume_up`):* `36px × 36px` (phrase cards), `32px × 32px` (active shadowing turns), `28px × 28px` (role-play user turns) — all solid `#0F766E` with `#FFFFFF` icon and `hover:brightness-95`.
  - *Waveforms:* Idle (`7` `4px`-wide `rounded-full` bars, heights `8px`–`16px`, `#0F766E` @ `40%`); Active Recording (`9` `4px`-wide `rounded-full` bars, heights `10px`–`24px`, `#0F766E`, `#D97706`, `#BA1A1A`).
- **Segmented Progress Bar:** `mono-sm` `tabular-nums` counter + `grid-cols-8 gap-1.5` `6px`-tall (`h-1.5`) `rounded-full` segments (`#0F766E` completed/current, `#E7E5E4` upcoming).
- **Footer CTAs (`px-5 py-3` or `px-6 py-3.5 rounded-full`):**
  - *Primary:* `#0F766E` fill, `#FFFFFF` `label-lg` text, `shadow-sm`, `hover:brightness-95`.
  - *Secondary:* `#F5F4F1` fill, `1px solid #E7E5E4`, `#1C1917` `label-lg` text, `hover:bg-[#EFEFED]`.
  - *Disabled:* `#E7E5E4` fill, `1px solid #E7E5E4`, `#57534E` `label-lg` text, `opacity-70 cursor-not-allowed`, `aria-disabled="true"`.
- **Role-Play Waiting-for-Recording Bar (`03 Role-play (Chờ ghi âm)`, `node_6706102259700813323` & `node_11834913502853475891`):**
  - *Controls:* Primary `#0F766E` pill `"Ghi âm lượt của bạn"` (`mic` icon), `#F5F4F1` outline `"Tạm dừng"` (`pause` icon), `mono-sm tabular-nums` counter `"LƯỢT X/N"`, and `"Bỏ qua"` (`skip_next` icon) so learner turns start explicitly on user tap without auto-opening the microphone.
- **Mobile `"4 Kỹ năng"` Bottom Sheet (`#skills-bottom-sheet`, `node_839016989882767482`):**
  - Fixed full-screen overlay (`bg-[#1C1917]/35 backdrop-blur-[1px]`) anchoring a `max-w-md` `#FFFFFF` bottom sheet (`rounded-t-xl`, `px-4 pt-4 pb-6`, `border-t border-[#E7E5E4]`) with `title-lg` `"4 Kỹ năng"` header, `32px × 32px` `rounded-lg` close button (`border-[#0F766E]/50`), and the `4 Kỹ năng` navigation list (`"Luyện nghe"`, `"Luyện nói"` active `#CCFBF1` @ `35%` pill with `1px solid rgba(15, 118, 110, 0.3)` and `FILL 1` icon, `"Đọc hiểu"`, `"Luyện viết"` with `#CCFBF1` `"Mới"` pill badge; non-MVP items remain showcase/disabled).
- **Live Conversation & Lesson Sidebar Components (`04 Trò chuyện`):**
  - *Objective Card (`"Mục tiêu của bạn"`):* `#FFFFFF` card (`rounded-xl p-4`, `1px solid #E7E5E4`, soft card shadow), `#92400E` `label-sm` uppercase header, `20px × 20px` `#0F766E` concentric target icons, separated from the `body-sm` context note by `pt-3 border-t border-[#E7E5E4]`.
  - *Useful Phrases Card (`"Mẫu câu hữu ích"`):* `#FFFFFF` card (`rounded-xl p-4`, `1px solid #E7E5E4`, soft card shadow), `#57534E` `label-sm` uppercase header, `32px × 32px` (`w-8 h-8`) `#0F766E` circular speaker buttons (`volume_up`, `16px` icon, `shadow-sm`).
  - *AI Voice Orb & Floating Status Pill:* `112px × 112px` (`w-28 h-28`) glowing fluid orb implemented via pure CSS/SVG or a local static asset (never referencing ephemeral Stitch upload paths), overlapped (`-mt-3`) by a `#FFFFFF` `rounded-full` status pill (`1px solid #E7E5E4`, `shadow-sm`, `8px` `#0F766E` dot + `4px` `#CCFBF1` ring, `title-sm` status text, 5-bar mini waveform, `mono-sm tabular-nums` timer).
  - *Live Chat Container & Bubbles:* `#FFFFFF` `rounded-xl` `soft-card-shadow` container (`p-5`). Luka turns use `32px` `#0F766E` `smart_toy` avatar (`shadow-sm`), `#F5F4F1` @ `70%` `rounded-xl` bubble (`1px solid #E7E5E4`), and `"Nghe"`/`"Dịch"` pill chips. User turns use `rounded-full` `user-bubble-gradient` pills (`px-5 py-3`) with a simple `"Đã gửi"` status pill (`#15803D` `check` icon; no backend pronunciation grading in MVP).
  - *Clean Voice Footer:* Centered `44px` `#FFFFFF` outline hint/keyboard icon circles (`shadow-sm`) flanking the `min-w-[240px] h-12` `cta-pill-gradient` `"Bắt đầu nói"` pill.
- **Home Dashboard Cards & 7-Day Weekly Streak Tracker (`/`):**
  - *Hero Welcome Card (`card-hero`):* `#0F766E` uppercase `label-sm` eyebrow, `display-lg` (Desktop) / `headline-lg` (Mobile) headline, `body-md` subtitle, and single primary `#0F766E` pill CTA `"Bắt đầu học ngay"` with `arrow_forward`.
  - *Continue Learning Card (`card-continue`):* `32px × 32px` `#CCFBF1` play circle + `#0F766E` `title-sm` header, `headline-lg` (Desktop) / `title-lg` (Mobile) lesson title, `body-md` / `body-sm` metadata, `h-2 rounded-full` `#E7E5E4` progress track with `#0F766E` fill and `mono-sm tabular-nums` percentage, and primary `#0F766E` pill CTA `"Tiếp tục học"`.
  - *Streak Tracker Card (`card-streak`) & 7-Day Weekly Tracker (`T2`–`CN`):* `48px × 48px` `#FEF3C7` flame circle + `headline-lg tabular-nums` streak count + `#92400E` `body-sm` subtitle above a `grid-cols-7` (`gap-2` Desktop / `gap-1.5` Mobile) row of `36px × 36px` (`w-9 h-9 rounded-full`) day circles:
    - *Inactive / Upcoming:* `#F5F4F1` fill, `1px solid #E7E5E4`, `#57534E` `label-sm` day label.
    - *Today (Pending):* `#FEF3C7` @ `45%` fill, `2px solid #D97706` ring, `#92400E` `label-sm` day label.
    - *Completed Day:* `#DCFCE7` fill, `1px solid rgba(21, 128, 61, 0.4)`, `#15803D` `check` icon (when today is also completed, pair `#DCFCE7` fill + `#15803D` `check` with `2px solid #D97706` today ring and `#92400E` label to preserve `#15803D` completed and `#D97706` today/streak semantic boundaries).

## Do's and Don'ts

- **Do** preserve exact semantic color boundaries: `#0F766E` for primary/active states and speaker buttons, `#15803D` strictly for completed/passed badges, `#D97706` for partial-match/wavy underlines and streaks, and `#BA1A1A` strictly for live recording and error states.
- **Don't** use `#15803D` green on uncompleted checklists, numbered objective circles, or active-step navigation.
- **Do** keep app-shell headers (`<header>` and session header), left navigation rail, and cards solid `#FFFFFF` (`surface-container-lowest`) without `/90` or `/95` translucency over `#FAF9F6`; on seamless `#F3F4F6` (`surface-workspace`) 2-column lesson workspaces, omit the vertical divider border and use soft card shadows for clean separation.
- **Do** use flat tonal layering (`#FAF9F6` → `#FFFFFF` / `#F5F4F1`) with `1px` or `2px` borders and keep `shadow-sm` limited to primary CTAs, active step pills, and focal banners/cards.
- **Don't** introduce heavy drop shadows, dark-mode surfaces, or non-pill button/badge radii.
- **Do** limit each footer or card action group to **one** primary `#0F766E` CTA, pairing secondary actions with `#F5F4F1` or `#FFFFFF` outline pills and keeping unavailable progression steps explicitly disabled (`opacity-70 cursor-not-allowed`).
- **Do** apply `font-mono` (`Spline Sans Mono`) with `tabular-nums` to all step numbers, turn counters, and progress ratios so multi-step layouts never jitter.
