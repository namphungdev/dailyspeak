# Traceability Log: Stitch Mobile & Role-Play Design Sync

- **Date:** 2026-12-31
- **Scope:** Track A Step 2 documentation & visual-contract sync from Google Stitch (`29` screens: `14` Desktop + `15` Mobile) on branch `feat/001-speaking-hub` (zero production FE/BE, OpenAPI, or DB schema edits).
- **Stitch Source:** Project `projects/8363484811479868116` (`DailySpeak Design System`), asset `assets/canvas_node_node_7633731921273306653`.
- **Newly Added Stitch Screen IDs (16 total — 1 Desktop + 15 Mobile):**
  - `001-speaking-hub` (5 Mobile): `node_10399285475417023217` (`Luyện nói (Mobile)`), `node_839016989882767482` (`4 Kỹ năng (Mobile)`), `node_14682445135170961976` (`Luyện nói (Khách · Mobile)`), `node_6323169296233394346` (`Đăng nhập (Mobile)`), `node_15870154226620121281` (`Đăng ký (Mobile)`).
  - `002-lesson-context` (1 Mobile): `node_17058421711725321767` (`01 Bối cảnh (Mobile)`).
  - `003-shadowing-practice` (3 Mobile): `node_14382998557410701163` (`02 Shadowing (Nghe mẫu · Mobile)`), `node_11317886620601461049` (`02 Shadowing (Nhại theo · Mobile)`), `node_691697684984642215` (`02 Shadowing (So Khớp · Mobile)`).
  - `004-scripted-roleplay` (1 Desktop + 3 Mobile): `node_6706102259700813323` (`03 Role-play (Chờ ghi âm)`), `node_9245151127014305732` (`03 Role-play (Mobile)`), `node_1320095139336265681` (`03 Role-play (Đang chạy · Mobile)`), `node_11834913502853475891` (`03 Role-play (Chờ ghi âm · Mobile)`).
  - `005-ai-conversation` (3 Mobile): `node_16552578782104221288` (`04 Trò chuyện (Mobile)`), `node_7871250290515035878` (`04 Trò chuyện (Chọn tình huống · Mobile)`), `node_13373687411280058972` (`04 Trò chuyện (Trực tiếp · Mobile)`).
- **Delta Summary:**
  - Synced `docs/specs/_shared/DESIGN.md` with `surface-workspace: "#F3F4F6"`, solid `#FFFFFF` chrome rule, Seamless 2-Column Workspace, Mobile Shell (`390px`), `"4 Kỹ năng"` Bottom Sheet, Role-Play Waiting-for-Recording Bar, and Live Conversation Voice Orb / gradient pill specs (scoping user bubble status to `"Đã gửi"` without backend pronunciation grading).
  - Updated `docs/specs/001-speaking-hub/spec.md` (`v1.4`) to replace mobile 2-step drill-down with the single scrollable Mobile Shell layout + Sticky Bottom Nav + `"4 Kỹ năng"` Bottom Sheet (non-MVP items kept as showcase disabled).
  - Updated `docs/specs/004-scripted-roleplay/spec.md` (`v1.2`) and `docs/PRD.md` (`J4`, `C4`) from auto-opened mic to explicit `"Ghi âm lượt của bạn"` (`waitingForRecord` / `"Chờ ghi âm"`) with `"Tạm dừng"` and `"Bỏ qua"`.
  - Updated `docs/specs/002-lesson-context/spec.md` (`v1.2`), `docs/specs/003-shadowing-practice/spec.md` (`v1.2`), and `docs/specs/005-ai-conversation/spec.md` (`v1.2`) with Mobile screen IDs and responsive shell rules (`"Mục tiêu & Mẫu câu"` mobile accordion in `005`).
- **Reason:** Keep living specs, PRD, and shared design system aligned with Google Stitch before scheduling a dedicated mobile FE implementation task.
- **Affected Paths:** `docs/specs/_shared/DESIGN.md`, `docs/specs/001-speaking-hub/spec.md`, `docs/specs/002-lesson-context/spec.md`, `docs/specs/003-shadowing-practice/spec.md`, `docs/specs/004-scripted-roleplay/spec.md`, `docs/specs/005-ai-conversation/spec.md`, `docs/PRD.md`, `docs/log/20261231-stitch-mobile-design-sync.md`.
