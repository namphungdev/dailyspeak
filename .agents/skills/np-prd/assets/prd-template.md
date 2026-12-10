---
product: "<Product Name>"
version: "1.0"
phase: "Phase 1 (MVP)"
status: draft # draft | locked
last_updated: "YYYY-MM-DD"
owner: "Product Owner (Human)"
---

# <Product Name> — Product Requirements Document (PRD)

> **Target Length:** Keep this living document concise (`120-180` lines; soft ceiling `< 220` lines). Detailed flows belong in `docs/specs/###-feature/spec.md`, visual tokens in `docs/specs/_shared/DESIGN.md`, and API/DB schemas in `contracts/openapi.yaml` and Step 3 DB design.

## 1. Product Vision & Success Metrics
- **Problem:** Concise statement of the user pain point being solved.
- **Vision:** What success looks like for users once the product is live.

| Metric | Target | How to Measure |
| :--- | :--- | :--- |
| `<Primary outcome metric>` | `<Numeric target; include baseline here for Phase 2+>` | `<Telemetry, log, or user-study source>` |
| `<Adoption or quality metric>` | `<Numeric target>` | `<Measurement method>` |

## 2. Target Users & Roles
| Persona / Role | Goals & Pain Points | Key Constraints |
| :--- | :--- | :--- |
| `<Role 1>` | `<Primary workflow goal and current friction>` | `<Device, browser, connectivity, skill level>` |
| `<Role 2>` | `<Primary workflow goal and current friction>` | `<Constraints>` |

## 3. Core User Journeys (Golden Paths)
Use strictly one line per end-to-end journey so Step 2 (Stitch) can connect screens without duplicating `spec.md`:
- `J1 (<Persona>): <Trigger> -> <Core Action> -> <Value/Outcome> [Maps to: C1 -> C2]`
- `J2 (<Persona>): <Trigger> -> <Core Action> -> <Value/Outcome> [Maps to: C2 -> C3]`

## 4. Core Capability Map & MVP Cutline
Do **not** add a `Status` column (prevents drift) and do **not** link to non-existent `docs/specs/` folders (use inline code slugs).

| ID | Capability | Priority | Phase | Candidate Feature Slug | Depends On | Summary |
| :--- | :--- | :---: | :---: | :--- | :--- | :--- |
| C1 | `<Capability Name>` | `P0` | `Phase 1` | `001-<slug>` | `-` | `<1-line user value>` |
| C2 | `<Capability Name>` | `P0` | `Phase 1` | `002-<slug>` | `C1` | `<1-line user value>` |
| C3 | `<Capability Name>` | `P1` | `Phase 2` | `003-<slug>` | `C2` | `<1-line user value>` |

### MVP Release Cutline
- **In MVP (`P0`):** Capabilities required for the first end-to-end usable release (`C1`, `C2`).
- **Deferred (`P1/P2`):** Capabilities explicitly postponed until after MVP validation (`C3`).

## 5. Domain Glossary & Product/UX Principles
Define business concepts in one line each; do **not** include DB column types or API field names.

| Term | Definition | Aliases to Avoid |
| :--- | :--- | :--- |
| `<Domain Term 1>` | `<1-line business definition>` | `<Deprecated or ambiguous terms>` |
| `<Domain Term 2>` | `<1-line business definition>` | `<Deprecated or ambiguous terms>` |

### Product & UX Principles
- `<Behavioral UX principle 1 — e.g., zero-setup onboarding before asking for account creation>`
- `<Behavioral UX principle 2 — e.g., immediate feedback on every user action>`
- `<Behavioral UX principle 3 — do not specify colors or fonts here; those belong in DESIGN.md>`

## 6. Non-Functional Expectations, External Dependencies & Risks
- **Authentication & Authorization:** High-level identity and role isolation model.
- **Privacy & PII:** Sensitive user data boundaries (never log PII or secrets).
- **Platform & Accessibility:** Target browsers, responsive breakpoints, hardware permissions, and accessibility baseline.
- **Performance:** Key directional latency or availability expectations.

### External Dependencies
- `<Third-party service / API name>`: `<Purpose and key quota, rate-limit, or cost constraint>`

### Assumptions & Risks
| Assumption / Risk | Impact | Mitigation |
| :--- | :--- | :--- |
| `<Key assumption or technical/product risk>` | `<High / Medium / Low + effect>` | `<Concrete fallback or validation plan>` |

## 7. Explicit Out-of-Scope Boundaries
- `<Non-goal 1 — why excluded from current phase>`
- `<Non-goal 2 — why excluded from current phase>`

## 8. Open Decisions (Resolve P0 Items Before Lock)
- [ ] `[P0]` `<Critical unresolved decision blocking MVP scope lock>`
- [ ] `[P1]` `<Non-blocking decision deferred to post-MVP or Step 1>`
