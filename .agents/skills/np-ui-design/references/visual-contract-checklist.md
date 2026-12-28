# Visual Contract Quality Checklist (Step 2 — `np-ui-design` via Stitch MCP)

Verify every item below before presenting Stitch screens at Gate 2:

## 1. Stitch Screen Readiness & Scope
- Screens are generated/updated in the designated Google Stitch project with zero edits to production application source trees.
- Displays realistic domain data matching `docs/specs/###-feature/spec.md` (no `"Lorem ipsum"` or ambiguous `"Item 1"` placeholders).
- Primary user flows and feature-specific **Modals / Empty** states are clearly modeled in Stitch.

## 2. Design System Consistency
- Matches color palette, surface treatments, spacing scale, typography, and navigation chrome defined in `docs/specs/_shared/DESIGN.md`.
- Maintains consistent header/sidebar/footer structure with any previously approved Stitch screens.
- Responsive behavior is clear across target desktop/mobile viewports.

## 3. Micro-State Standardization Alignment
- **Populated Data & Modals / Empty:** Visually represented in the approved Stitch screens.
- **Loading, Error & Validation Micro-States:** Standardized in `docs/specs/_shared/DESIGN.md` and specified in `docs/specs/###-feature/spec.md` so Step 4 (`np-execute`) can implement and verify them without a static JS State Switcher.

## 4. Consumer-First Data Clarity (Handoff to Step 3)
- Every displayed attribute, status enum, date/number format, pagination indicator, and form input is visibly clear so Step 3 (`np-contract-freeze`) can derive exact OpenAPI schemas without guesswork.
- Role-restricted buttons or sections clearly align with AuthN/AuthZ rules in `spec.md`.
- `stitch_project_id` and `stitch_screen_ids` are recorded in `docs/specs/###-feature/spec.md` frontmatter, and any new tokens/components are synced to `docs/specs/_shared/DESIGN.md`.

## 5. Prompt Contract, MVP Scope & Stitch-to-Git Parity
- Every Stitch MCP generation/edit call passed `designSystem`, `deviceType`, `modelId`, and a Human-previewed 4-part prompt (Design System tokens, holistic numbered layout bands, concrete domain copy, explicit `DO NOT INCLUDE` bans; isolated deltas for `edit_screens`).
- Lesson step numbering, modal vs. page patterns (e.g., `AuthModal` vs. standalone `AuthShell`), and semantic color boundaries (`Completed` green vs. `Active` teal vs. `Recording` red) match `docs/PRD.md` and `docs/specs/###-feature/spec.md`.
- Out-of-scope or Phase 2 elements visible in Stitch specimens (e.g., `Upgrade`, `Ctrl+K` search, deferred tracks) are explicitly banned from Step 3/4 scope.
- Canonical `docs/specs/_shared/DESIGN.md` is the sole Design System source in Git (no root `./DESIGN.md` duplicate) and matches Stitch `list_design_systems` `theme.designMd`.
