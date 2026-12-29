# Database Schema & Migration Design (`docs/specs/_shared/db-design.md`)

- **Mode:** Phase Freeze
- **Covered Specs:** `001-speaking-hub`, `002-lesson-context`, `003-shadowing-practice`, `004-scripted-roleplay`, `005-ai-conversation`
- **Contract Reference:** [contracts/openapi.yaml](../../../contracts/openapi.yaml)
- **Status:** Frozen (2026-12-29)
- **Migration Mode:** Additive

---

## 1. Tables & Columns

### Cross-Screen Domain Consolidation Notes
- **Language-Neutral `Target` / `Native` Foundation:** All curriculum and conversation text columns use `*Target` (the language being learned, e.g. `en`, `zh-CN`, `ja`, `ko`) and `*Native` (the learner's native language, e.g. `vi`), paired with `TargetLanguageCode`, `NativeLanguageCode`, `SpeechLocale` (for dynamic Web Speech TTS/STT), `ProficiencyLevel` (e.g. `A1`, `A2`, `HSK1`, `N5`, `TOPIK1`), and nullable `PhoneticText` (Pinyin/Furigana/Romanization). Phase 1 MVP seeds `en -> vi` (`A1`/`A2`, `en-US`).
- **Curriculum Content vs. Static UI i18n:** `*Native` columns store backend-delivered lesson/translation content; static interface chrome (`"01 Bối cảnh"`, `"Luyện Shadowing"`, etc.) belongs strictly to Frontend i18n dictionaries (Phase 1 renders static Vietnamese per Stitch) and is never stored in the database.
- **Globally Unique Slugs:** `SpeakingTopics.Slug` and `SpeakingLessons.LessonSlug` remain globally unique so routes stay clean (`/speaking/topics/:lessonSlug`); future non-`en-vi` courses prefix slugs with the language code (e.g. `ja-ordering-coffee`).
- `SpeakingLessonRoles` is shared across `002-lesson-context`, `003-shadowing-practice`, `004-scripted-roleplay`, and `005-ai-conversation` (single source of truth for `a` / `b` roles).
- `SpeakingLessonTurns` is shared read-only across `003-shadowing-practice` (all turns practiced) and `004-scripted-roleplay` (split into learner vs. partner bubbles by `RoleId`). No per-turn Shadowing table is created.
- `UserLessonProgress` is consolidated across `001-speaking-hub` (completion status & unlock chain), `002-lesson-context` / `004-scripted-roleplay` (`SelectedRoleId` shared across all 4 tabs), and `005-ai-conversation` (lesson completion updates).
- `LessonCompletionLogs` is append-only and shared by `001-speaking-hub` (timezone-aware Daily Streak computation) and `005-ai-conversation` (appended on qualifying AI conversation completion, including review completions).
- Zero raw audio columns exist anywhere in the schema (`ConversationSessions` and `ConversationMessages` store text only).

| Table | Column | Data Type & Length/Precision | Nullable | Default / Backfill | Owner Feature / Wave | Constraints / Notes |
| :--- | :--- | :--- | :---: | :--- | :--- | :--- |
| `Users` | `Id` | `UNIQUEIDENTIFIER` | No | Generated (`NEWSEQUENTIALID()` / `Guid.NewGuid()`) | `Auth / Wave 1` | Primary Key (existing) |
| `Users` | `UserName` | `NVARCHAR(120)` | No | Existing value / email local part | `Auth / Wave 1` | Existing column preserved |
| `Users` | `PasswordHash` | `NVARCHAR(256)` | No | Existing value | `Auth / Wave 1` | Existing column preserved (BCrypt) |
| `Users` | `Email` | `NVARCHAR(256)` | No | Backfill `CONCAT(UserName, '@local.invalid')` for legacy rows | `Auth / Wave 1` | Unique (`UQ_Users_Email`), normalized lowercase |
| `Users` | `DisplayName` | `NVARCHAR(120)` | No | Backfill from `UserName` / email local part | `Auth / Wave 1` | Derived from email local part on registration |
| `Users` | `AvatarUrl` | `NVARCHAR(512)` | Yes | `NULL` | `Auth / Wave 1` | Reserved for future Google OAuth |
| `Users` | `Role` | `NVARCHAR(20)` | No | `'USER'` | `Auth / Wave 1` | Check `Role IN ('USER', 'ADMIN')` |
| `Users` | `PreferredTargetLanguageCode` | `NVARCHAR(10)` | No | `'en'` | `Auth / Wave 1` | Default target language preference |
| `Users` | `PreferredNativeLanguageCode` | `NVARCHAR(10)` | No | `'vi'` | `Auth / Wave 1` | Default native language preference |
| `Users` | `CreatedAtUtc` | `DATETIME2(3)` | No | `SYSUTCDATETIME()` | `Auth / Wave 1` | Audit timestamp |
| `RefreshTokens` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `Auth / Wave 1` | Primary Key |
| `RefreshTokens` | `UserId` | `UNIQUEIDENTIFIER` | No | - | `Auth / Wave 1` | FK -> `Users.Id` |
| `RefreshTokens` | `TokenHash` | `NVARCHAR(128)` | No | - | `Auth / Wave 1` | Unique (`UQ_RefreshTokens_TokenHash`) |
| `RefreshTokens` | `ExpiresAtUtc` | `DATETIME2(3)` | No | - | `Auth / Wave 1` | Expiration timestamp |
| `RefreshTokens` | `RevokedAtUtc` | `DATETIME2(3)` | Yes | `NULL` | `Auth / Wave 1` | Null while active |
| `RefreshTokens` | `CreatedAtUtc` | `DATETIME2(3)` | No | `SYSUTCDATETIME()` | `Auth / Wave 1` | Audit timestamp |
| `SpeakingTopics` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `001 / Wave 1` | Primary Key |
| `SpeakingTopics` | `Slug` | `NVARCHAR(120)` | No | - | `001 / Wave 1` | Globally unique (`UQ_SpeakingTopics_Slug`) |
| `SpeakingTopics` | `TargetLanguageCode` | `NVARCHAR(10)` | No | `'en'` | `001 / Wave 1` | ISO/BCP-47 target language (`en`, `zh-CN`, `ja`, `ko`) |
| `SpeakingTopics` | `NativeLanguageCode` | `NVARCHAR(10)` | No | `'vi'` | `001 / Wave 1` | ISO native language (`vi`, `th`, `es`, ...) |
| `SpeakingTopics` | `SpeechLocale` | `NVARCHAR(16)` | No | `'en-US'` | `001-005 / Wave 1` | Dynamic Web Speech TTS/STT locale |
| `SpeakingTopics` | `TitleTarget` | `NVARCHAR(160)` | No | - | `001 / Wave 1` | Topic title in target language |
| `SpeakingTopics` | `TitleNative` | `NVARCHAR(160)` | No | - | `001 / Wave 1` | Topic title in native language |
| `SpeakingTopics` | `DescriptionTarget` | `NVARCHAR(500)` | No | - | `001 / Wave 1` | Topic summary in target language |
| `SpeakingTopics` | `DescriptionNative` | `NVARCHAR(500)` | No | - | `001 / Wave 1` | Topic summary in native language |
| `SpeakingTopics` | `ProficiencyLevel` | `NVARCHAR(16)` | No | `'A1'` | `001 / Wave 1` | Open level tag (`A1`, `A2`, `HSK1`, `N5`, `TOPIK1`) |
| `SpeakingTopics` | `Track` | `NVARCHAR(24)` | No | `'Lessons'` | `001 / Wave 1` | Check `Track IN ('Lessons')` |
| `SpeakingTopics` | `SortOrder` | `INT` | No | - | `001 / Wave 1` | Ascending display order |
| `SpeakingTopics` | `IsPublished` | `BIT` | No | `1` | `001 / Wave 1` | Visibility flag |
| `SpeakingLessons` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `001, 002 / Wave 1` | Primary Key |
| `SpeakingLessons` | `TopicId` | `UNIQUEIDENTIFIER` | No | - | `001 / Wave 1` | FK -> `SpeakingTopics.Id` |
| `SpeakingLessons` | `LessonSlug` | `NVARCHAR(120)` | No | - | `001, 002 / Wave 1` | Globally unique (`UQ_SpeakingLessons_LessonSlug`) |
| `SpeakingLessons` | `TitleTarget` | `NVARCHAR(180)` | No | - | `001, 002 / Wave 1` | Lesson title in target language |
| `SpeakingLessons` | `TitleNative` | `NVARCHAR(180)` | No | - | `001, 002 / Wave 1` | Lesson title in native language |
| `SpeakingLessons` | `DescriptionTarget` | `NVARCHAR(500)` | No | - | `001 / Wave 1` | Roadmap card summary (Target) |
| `SpeakingLessons` | `DescriptionNative` | `NVARCHAR(500)` | No | - | `001 / Wave 1` | Roadmap card summary (Native) |
| `SpeakingLessons` | `ScenarioTarget` | `NVARCHAR(800)` | No | - | `002 / Wave 1` | Context card description (Target) |
| `SpeakingLessons` | `ScenarioNative` | `NVARCHAR(800)` | No | - | `002 / Wave 1` | Context card description (Native) |
| `SpeakingLessons` | `CategoryTag` | `NVARCHAR(60)` | No | - | `001 / Wave 1` | Short tag (e.g. `Everyday`, `Travel`) |
| `SpeakingLessons` | `SortOrder` | `INT` | No | - | `001 / Wave 1` | Unique per `(TopicId, SortOrder)` |
| `SpeakingLessons` | `EstimatedMinutes` | `INT` | No | `10` | `001 / Wave 1` | Estimated duration |
| `SpeakingLessons` | `IsPublished` | `BIT` | No | `1` | `001 / Wave 1` | Visibility flag |
| `SpeakingLessonRoles` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `002-005 / Wave 1` | Primary Key |
| `SpeakingLessonRoles` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `002-005 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `SpeakingLessonRoles` | `RoleCode` | `NVARCHAR(2)` | No | - | `002, 005 / Wave 1` | Check `RoleCode IN ('a','b')`, unique per lesson |
| `SpeakingLessonRoles` | `SortOrder` | `INT` | No | - | `002 / Wave 1` | `1` or `2` |
| `SpeakingLessonRoles` | `TitleTarget` | `NVARCHAR(120)` | No | - | `002-005 / Wave 1` | Role title in target language |
| `SpeakingLessonRoles` | `TitleNative` | `NVARCHAR(120)` | No | - | `002-005 / Wave 1` | Role title in native language |
| `SpeakingLessonRoles` | `DescriptionTarget` | `NVARCHAR(300)` | No | - | `002 / Wave 1` | Role description in target language |
| `SpeakingLessonRoles` | `DescriptionNative` | `NVARCHAR(300)` | No | - | `002 / Wave 1` | Role description in native language |
| `SpeakingLessonGoals` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `002, 005 / Wave 1` | Primary Key |
| `SpeakingLessonGoals` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `002, 005 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `SpeakingLessonGoals` | `SortOrder` | `INT` | No | - | `002 / Wave 1` | Ordering (`1..N`) |
| `SpeakingLessonGoals` | `TextTarget` | `NVARCHAR(300)` | No | - | `002, 005 / Wave 1` | Communicative goal (Target) |
| `SpeakingLessonGoals` | `TextNative` | `NVARCHAR(300)` | No | - | `002, 005 / Wave 1` | Communicative goal (Native) |
| `SpeakingLessonKeyPatterns` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `002, 005 / Wave 1` | Primary Key |
| `SpeakingLessonKeyPatterns` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `002, 005 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `SpeakingLessonKeyPatterns` | `SortOrder` | `INT` | No | - | `002 / Wave 1` | Ordering (`1..N`) |
| `SpeakingLessonKeyPatterns` | `PhraseTarget` | `NVARCHAR(400)` | No | - | `002, 005 / Wave 1` | Target sentence pattern |
| `SpeakingLessonKeyPatterns` | `PhoneticText` | `NVARCHAR(600)` | Yes | `NULL` | `002 / Wave 1` | Optional Pinyin/Furigana/Romanization (`NULL` for `en`) |
| `SpeakingLessonKeyPatterns` | `MeaningNative` | `NVARCHAR(400)` | No | - | `002, 005 / Wave 1` | Meaning in native language |
| `SpeakingLessonTurns` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `003, 004 / Wave 1` | Primary Key |
| `SpeakingLessonTurns` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `003, 004 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `SpeakingLessonTurns` | `RoleId` | `UNIQUEIDENTIFIER` | No | - | `003, 004 / Wave 1` | FK -> `SpeakingLessonRoles.Id` |
| `SpeakingLessonTurns` | `TurnOrder` | `INT` | No | - | `003, 004 / Wave 1` | Unique per `(LessonId, TurnOrder)` |
| `SpeakingLessonTurns` | `TextTarget` | `NVARCHAR(600)` | No | - | `003, 004 / Wave 1` | Dialogue line in target language |
| `SpeakingLessonTurns` | `PhoneticText` | `NVARCHAR(600)` | Yes | `NULL` | `003, 004 / Wave 1` | Optional phonetic reading (`NULL` for `en`) |
| `SpeakingLessonTurns` | `TextNative` | `NVARCHAR(600)` | No | - | `003, 004 / Wave 1` | Translation in native language |
| `SpeakingLessonScenarios` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `005 / Wave 1` | Primary Key |
| `SpeakingLessonScenarios` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `005 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `SpeakingLessonScenarios` | `VariationCode` | `NVARCHAR(4)` | No | - | `005 / Wave 1` | Check `VariationCode IN ('v1','v2')`, unique per lesson |
| `SpeakingLessonScenarios` | `SortOrder` | `INT` | No | - | `005 / Wave 1` | `1` or `2` |
| `SpeakingLessonScenarios` | `TitleTarget` | `NVARCHAR(160)` | No | - | `005 / Wave 1` | Scenario title (Target) |
| `SpeakingLessonScenarios` | `TitleNative` | `NVARCHAR(160)` | No | - | `005 / Wave 1` | Scenario title (Native) |
| `SpeakingLessonScenarios` | `DescriptionTarget` | `NVARCHAR(500)` | No | - | `005 / Wave 1` | Scenario prompt shown in modal (Target) |
| `SpeakingLessonScenarios` | `DescriptionNative` | `NVARCHAR(500)` | No | - | `005 / Wave 1` | Scenario prompt shown in modal (Native) |
| `SpeakingLessonScenarios` | `SystemPromptContext` | `NVARCHAR(1500)` | No | - | `005 / Wave 1` | Bounded LLM scenario instruction |
| `SpeakingLessonRepairPhrases` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `005 / Wave 1` | Primary Key |
| `SpeakingLessonRepairPhrases` | `LessonId` | `UNIQUEIDENTIFIER` | Yes | `NULL` | `005 / Wave 1` | Nullable FK -> `SpeakingLessons.Id` (`NULL` = shared defaults) |
| `SpeakingLessonRepairPhrases` | `TargetLanguageCode` | `NVARCHAR(10)` | No | `'en'` | `005 / Wave 1` | Scopes shared default repair phrases per target language |
| `SpeakingLessonRepairPhrases` | `NativeLanguageCode` | `NVARCHAR(10)` | No | `'vi'` | `005 / Wave 1` | Scopes shared default repair phrases per native language |
| `SpeakingLessonRepairPhrases` | `SortOrder` | `INT` | No | - | `005 / Wave 1` | Ordering (`1..4`) |
| `SpeakingLessonRepairPhrases` | `PhraseTarget` | `NVARCHAR(300)` | No | - | `005 / Wave 1` | Repair phrase in target language |
| `SpeakingLessonRepairPhrases` | `PhoneticText` | `NVARCHAR(600)` | Yes | `NULL` | `005 / Wave 1` | Optional phonetic reading (`NULL` for `en`) |
| `SpeakingLessonRepairPhrases` | `MeaningNative` | `NVARCHAR(300)` | No | - | `005 / Wave 1` | Translation in native language |
| `UserLessonProgress` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `001, 002, 005 / Wave 1` | Primary Key |
| `UserLessonProgress` | `UserId` | `UNIQUEIDENTIFIER` | No | - | `001, 002, 005 / Wave 1` | FK -> `Users.Id` |
| `UserLessonProgress` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `001, 002, 005 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `UserLessonProgress` | `SelectedRoleId` | `UNIQUEIDENTIFIER` | Yes | `NULL` | `002, 004 / Wave 1` | Nullable FK -> `SpeakingLessonRoles.Id` (defaults to Role `a` when null) |
| `UserLessonProgress` | `FirstCompletedAtUtc` | `DATETIME2(3)` | Yes | `NULL` | `001, 005 / Wave 1` | Null until completed via `005`; preserved on review |
| `UserLessonProgress` | `LastCompletedAtUtc` | `DATETIME2(3)` | Yes | `NULL` | `001, 005 / Wave 1` | Updated on each completion |
| `UserLessonProgress` | `CompletionCount` | `INT` | No | `0` | `005 / Wave 1` | Incremented on each completion |
| `UserLessonProgress` | `UpdatedAtUtc` | `DATETIME2(3)` | No | `SYSUTCDATETIME()` | `002, 005 / Wave 1` | Last state update |
| `LessonCompletionLogs` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `001, 005 / Wave 1` | Primary Key |
| `LessonCompletionLogs` | `UserId` | `UNIQUEIDENTIFIER` | No | - | `001, 005 / Wave 1` | FK -> `Users.Id` |
| `LessonCompletionLogs` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `001, 005 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `LessonCompletionLogs` | `SessionId` | `UNIQUEIDENTIFIER` | Yes | `NULL` | `005 / Wave 1` | Nullable FK -> `ConversationSessions.Id` |
| `LessonCompletionLogs` | `CompletedAtUtc` | `DATETIME2(3)` | No | `SYSUTCDATETIME()` | `001, 005 / Wave 1` | UTC timestamp for timezone-aware streak calculation |
| `UserRolePlayCompletions` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `004 / Wave 1` | Primary Key |
| `UserRolePlayCompletions` | `UserId` | `UNIQUEIDENTIFIER` | No | - | `004 / Wave 1` | FK -> `Users.Id` |
| `UserRolePlayCompletions` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `004 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `UserRolePlayCompletions` | `RoleId` | `UNIQUEIDENTIFIER` | No | - | `004 / Wave 1` | FK -> `SpeakingLessonRoles.Id` |
| `UserRolePlayCompletions` | `RunCount` | `INT` | No | `1` | `004 / Wave 1` | Incremented on replay |
| `UserRolePlayCompletions` | `LastCompletedTurnCount` | `INT` | No | `0` | `004 / Wave 1` | Summary metric |
| `UserRolePlayCompletions` | `LastTotalTurnCount` | `INT` | No | `0` | `004 / Wave 1` | Summary metric |
| `UserRolePlayCompletions` | `LastSkippedTurnCount` | `INT` | No | `0` | `004 / Wave 1` | Summary metric |
| `UserRolePlayCompletions` | `LastAvgMatchPercent` | `INT` | Yes | `NULL` | `004 / Wave 1` | `0..100` nullable |
| `UserRolePlayCompletions` | `FirstCompletedAtUtc` | `DATETIME2(3)` | No | `SYSUTCDATETIME()` | `004 / Wave 1` | Preserved on replay |
| `UserRolePlayCompletions` | `LastCompletedAtUtc` | `DATETIME2(3)` | No | `SYSUTCDATETIME()` | `004 / Wave 1` | Updated on replay |
| `ConversationSessions` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `005 / Wave 1` | Primary Key |
| `ConversationSessions` | `UserId` | `UNIQUEIDENTIFIER` | No | - | `005 / Wave 1` | FK -> `Users.Id` |
| `ConversationSessions` | `LessonId` | `UNIQUEIDENTIFIER` | No | - | `005 / Wave 1` | FK -> `SpeakingLessons.Id` |
| `ConversationSessions` | `ScenarioId` | `UNIQUEIDENTIFIER` | No | - | `005 / Wave 1` | FK -> `SpeakingLessonScenarios.Id` |
| `ConversationSessions` | `RoleId` | `UNIQUEIDENTIFIER` | No | - | `005 / Wave 1` | FK -> `SpeakingLessonRoles.Id` |
| `ConversationSessions` | `NativeLanguageCode` | `NVARCHAR(10)` | No | `'vi'` | `005 / Wave 1` | Records native language used for LLM translations |
| `ConversationSessions` | `Style` | `NVARCHAR(16)` | No | `'coach'` | `005 / Wave 1` | Check `Style IN ('coach','natural')` |
| `ConversationSessions` | `Status` | `NVARCHAR(16)` | No | `'InProgress'` | `005 / Wave 1` | Check `Status IN ('InProgress','Completed','Abandoned')` |
| `ConversationSessions` | `LearnerTurnCount` | `INT` | No | `0` | `005 / Wave 1` | `0..10` |
| `ConversationSessions` | `GoalAchieved` | `BIT` | No | `0` | `005 / Wave 1` | Set true when Luka reports `goalAchieved` |
| `ConversationSessions` | `StartedAtUtc` | `DATETIME2(3)` | No | `SYSUTCDATETIME()` | `005 / Wave 1` | Session start |
| `ConversationSessions` | `CompletedAtUtc` | `DATETIME2(3)` | Yes | `NULL` | `005 / Wave 1` | Set on `Completed` or `Abandoned` |
| `ConversationMessages` | `Id` | `UNIQUEIDENTIFIER` | No | Generated | `005 / Wave 1` | Primary Key (text-only; zero audio) |
| `ConversationMessages` | `SessionId` | `UNIQUEIDENTIFIER` | No | - | `005 / Wave 1` | FK -> `ConversationSessions.Id` |
| `ConversationMessages` | `Sender` | `NVARCHAR(16)` | No | - | `005 / Wave 1` | Check `Sender IN ('User','Assistant')` |
| `ConversationMessages` | `TurnNumber` | `INT` | No | `0` | `005 / Wave 1` | `0` for opening greeting, `1..10` for turns |
| `ConversationMessages` | `ContentTarget` | `NVARCHAR(2000)` | No | - | `005 / Wave 1` | User transcript/text (`<= 500`) or Luka reply |
| `ConversationMessages` | `PhoneticText` | `NVARCHAR(600)` | Yes | `NULL` | `005 / Wave 1` | Optional phonetic reading (`NULL` for `en`) |
| `ConversationMessages` | `ContentNative` | `NVARCHAR(2000)` | Yes | `NULL` | `005 / Wave 1` | Native language translation for Luka messages |
| `ConversationMessages` | `SuggestedReplyTarget` | `NVARCHAR(600)` | Yes | `NULL` | `005 / Wave 1` | Pre-generated hint for instant `Hint` chip |
| `ConversationMessages` | `GoalAchieved` | `BIT` | No | `0` | `005 / Wave 1` | Turn-level goal evaluation |
| `ConversationMessages` | `CreatedAtUtc` | `DATETIME2(3)` | No | `SYSUTCDATETIME()` | `005 / Wave 1` | Ordering & daily quota count |

---

## 2. Foreign Keys & Indexes

### Foreign Keys
- `RefreshTokens.UserId -> Users.Id` (`ON DELETE CASCADE`)
- `SpeakingLessons.TopicId -> SpeakingTopics.Id` (`ON DELETE CASCADE`)
- `SpeakingLessonRoles.LessonId -> SpeakingLessons.Id` (`ON DELETE CASCADE`)
- `SpeakingLessonGoals.LessonId -> SpeakingLessons.Id` (`ON DELETE CASCADE`)
- `SpeakingLessonKeyPatterns.LessonId -> SpeakingLessons.Id` (`ON DELETE CASCADE`)
- `SpeakingLessonTurns.LessonId -> SpeakingLessons.Id` (`ON DELETE CASCADE`)
- `SpeakingLessonTurns.RoleId -> SpeakingLessonRoles.Id` (`ON DELETE NO ACTION` — avoids MSSQL multiple cascade paths)
- `SpeakingLessonScenarios.LessonId -> SpeakingLessons.Id` (`ON DELETE CASCADE`)
- `SpeakingLessonRepairPhrases.LessonId -> SpeakingLessons.Id` (`ON DELETE CASCADE`)
- `UserLessonProgress.UserId -> Users.Id` (`ON DELETE CASCADE`)
- `UserLessonProgress.LessonId -> SpeakingLessons.Id` (`ON DELETE CASCADE`)
- `UserLessonProgress.SelectedRoleId -> SpeakingLessonRoles.Id` (`ON DELETE NO ACTION`)
- `LessonCompletionLogs.UserId -> Users.Id` (`ON DELETE CASCADE`)
- `LessonCompletionLogs.LessonId -> SpeakingLessons.Id` (`ON DELETE NO ACTION`)
- `LessonCompletionLogs.SessionId -> ConversationSessions.Id` (`ON DELETE NO ACTION`)
- `UserRolePlayCompletions.UserId -> Users.Id` (`ON DELETE CASCADE`)
- `UserRolePlayCompletions.LessonId -> SpeakingLessons.Id` (`ON DELETE NO ACTION`)
- `UserRolePlayCompletions.RoleId -> SpeakingLessonRoles.Id` (`ON DELETE NO ACTION`)
- `ConversationSessions.UserId -> Users.Id` (`ON DELETE CASCADE`)
- `ConversationSessions.LessonId -> SpeakingLessons.Id` (`ON DELETE NO ACTION`)
- `ConversationSessions.ScenarioId -> SpeakingLessonScenarios.Id` (`ON DELETE NO ACTION`)
- `ConversationSessions.RoleId -> SpeakingLessonRoles.Id` (`ON DELETE NO ACTION`)
- `ConversationMessages.SessionId -> ConversationSessions.Id` (`ON DELETE CASCADE`)

### Indexes
- `UQ_Users_Email` (`Users.Email`, Unique) — email login and duplicate check.
- `UQ_RefreshTokens_TokenHash` (`RefreshTokens.TokenHash`, Unique) — token rotation lookup.
- `IX_RefreshTokens_UserId` (`RefreshTokens.UserId`) — user session cleanup.
- `UQ_SpeakingTopics_Slug` (`SpeakingTopics.Slug`, Unique) — globally unique topic lookup by slug.
- `IX_SpeakingTopics_Lang_Track_Level_SortOrder` (`SpeakingTopics.TargetLanguageCode, SpeakingTopics.NativeLanguageCode, SpeakingTopics.Track, SpeakingTopics.ProficiencyLevel, SpeakingTopics.SortOrder`) — multi-language Speaking Hub filtering.
- `UQ_SpeakingLessons_LessonSlug` (`SpeakingLessons.LessonSlug`, Unique) — globally unique direct lesson workspace lookup.
- `UQ_SpeakingLessons_TopicId_SortOrder` (`SpeakingLessons.TopicId, SpeakingLessons.SortOrder`, Unique) — sequential unlock ordering.
- `UQ_SpeakingLessonRoles_LessonId_RoleCode` (`SpeakingLessonRoles.LessonId, SpeakingLessonRoles.RoleCode`, Unique) — role `a`/`b` lookup.
- `UQ_SpeakingLessonTurns_LessonId_TurnOrder` (`SpeakingLessonTurns.LessonId, SpeakingLessonTurns.TurnOrder`, Unique) — ordered script loading.
- `UQ_SpeakingLessonScenarios_LessonId_VariationCode` (`SpeakingLessonScenarios.LessonId, SpeakingLessonScenarios.VariationCode`, Unique) — scenario `v1`/`v2` lookup.
- `IX_SpeakingLessonRepairPhrases_Lang_LessonId_SortOrder` (`SpeakingLessonRepairPhrases.TargetLanguageCode, SpeakingLessonRepairPhrases.NativeLanguageCode, SpeakingLessonRepairPhrases.LessonId, SpeakingLessonRepairPhrases.SortOrder`) — scoped repair phrase lookup.
- `UQ_UserLessonProgress_UserId_LessonId` (`UserLessonProgress.UserId, UserLessonProgress.LessonId`, Unique) — per-user lesson state and `SelectedRoleId`.
- `IX_LessonCompletionLogs_UserId_CompletedAtUtc` (`LessonCompletionLogs.UserId, LessonCompletionLogs.CompletedAtUtc DESC`) — Daily Streak calculation across timezones.
- `UQ_UserRolePlayCompletions_UserId_LessonId_RoleId` (`UserRolePlayCompletions.UserId, UserRolePlayCompletions.LessonId, UserRolePlayCompletions.RoleId`, Unique) — Role-Play completion tracking.
- `UQ_ConversationSessions_Active_UserId_LessonId` (`ConversationSessions.UserId, ConversationSessions.LessonId` Unique Filtered `WHERE Status = 'InProgress'`) — enforces at most 1 active `InProgress` session per `(userId, lessonId)`.
- `IX_ConversationMessages_SessionId_CreatedAtUtc` (`ConversationMessages.SessionId, ConversationMessages.CreatedAtUtc ASC`) — ordered chat history load.
- `IX_ConversationSessions_UserId_StartedAtUtc` (`ConversationSessions.UserId, ConversationSessions.StartedAtUtc DESC`) — narrows daily quota and history queries to the owning user's sessions first.
- `IX_ConversationMessages_SessionId_Sender_CreatedAtUtc` (`ConversationMessages.SessionId, ConversationMessages.Sender, ConversationMessages.CreatedAtUtc DESC`) — daily user turn quota count (`50/day`) joined by `SessionId`.

---

## 3. Domain vs. Persistence Mapping Notes
- **Domain Entities (`DailySpeak.Domain`):** Core aggregates (`User`, `SpeakingTopic`, `SpeakingLesson`, `UserLessonProgress`, `ConversationSession`) inherit `AggregateRoot<Guid>`, enforce invariants in domain methods (sequential unlock evaluation, role-belongs-to-lesson check, max-10-turn / >=4-turn+goal completion rule, streak calendar-day evaluation), and have zero EF Core or AutoMapper dependencies.
- **Persistence Entities (`DailySpeak.Infra`):** Dedicated `*Entity` classes (`UserEntity`, `SpeakingTopicEntity`, `SpeakingLessonEntity`, etc.) carry `[Table("...")]` and EF Core Fluent configurations in `ApplicationDbContext`, mapped cleanly to/from Domain entities via `EntityMappingProfile` (AutoMapper `14.0.0`).
- **API Boundary Decoupling & Runtime Serialization (Step 5):** `DailySpeak.Application` DTOs match `contracts/openapi.yaml` shapes (`BaseRequest<T>` / `BaseResponse<T>`) and never leak EF Core `*Entity` types. Step 5 Backend MUST configure `StringEnumConverter` in `AddNewtonsoftJson` (so C# enums serialize as strings matching `contracts/openapi.yaml`) and return JSON `BaseErrorResponse` for `RateLimiter.OnRejected` (`429`).

---

## 4. Migration Safety & Rollback Strategy
- **Existing Data Backfill (Additive `Users` Extension):**
  - Existing `Users` rows retain `Id`, `UserName`, and `PasswordHash`.
  - Migration sets default `'USER'` for `Role`, `'en'` for `PreferredTargetLanguageCode`, `'vi'` for `PreferredNativeLanguageCode`, `SYSUTCDATETIME()` for `CreatedAtUtc`, `UserName` for `DisplayName`, and deterministic placeholder `CONCAT(UserName, '@local.invalid')` for `Email` if any pre-existing test row lacks one before applying `UQ_Users_Email`.
- **Cross-Provider UTC Timestamp Portability (MSSQL vs. SQLite Testing DB):** Assign `*AtUtc` timestamps in C# (`DateTime.UtcNow`) at the Domain/Infra layer rather than relying on MSSQL-specific `SYSUTCDATETIME()` SQL defaults so EF Core migrations run identically on both SQLite `Testing` DB and MSSQL Production.
- **Two-Step Migration Policy:** No columns or tables are dropped in Wave 1 (`Additive` only). Any future destructive removal will follow Wave 1 (nullable + stop reading) -> soak -> Wave 2 (`DROP`).
- **Non-Breaking `M × N` Multi-Language Upgrade Path (Phase 2+):**
  - Wave 1 stores `Target` + `Native` pairs cleanly without over-joining. When expanding a single target course to `M × N` native languages without duplicating target audio/turns, introduce additive `*_Translations` tables (`TopicTranslations`, `LessonTranslations`, etc. keyed by `(EntityId, NativeLanguageCode)`), backfill from existing `*Native` columns, and read from translations by `nativeLang` — zero breaking API or schema changes required.
  - `SpeakingTopics.Slug` and `SpeakingLessons.LessonSlug` remain globally unique; non-`en-vi` courses prefix slugs (e.g. `ja-ordering-coffee`, `zh-ordering-coffee`).
  - Static UI labels remain strictly in Frontend i18n dictionaries (`vi.json`, etc.), decoupled from database `*Native` curriculum content.
- **MVP Seed Data & Isolated Test DB Fixtures:**
  - **Production / Dev Curriculum Seed (`18` Lessons):** `3` preset `Lessons`-track topics (`en -> vi`, `speechLocale = 'en-US'`, `2 A1` + `1 A2`) × `6` lessons each = `18` complete bilingual lessons, each with `2` `SpeakingLessonRoles` (`a`, `b`), `3` `SpeakingLessonGoals`, `3–4` `SpeakingLessonKeyPatterns` (`PhoneticText = NULL`), `6–8` `SpeakingLessonTurns` (`PhoneticText = NULL`), `2` `SpeakingLessonScenarios` (`v1`, `v2`), and `4` shared default `SpeakingLessonRepairPhrases` (`TargetLanguageCode = 'en'`, `NativeLanguageCode = 'vi'`).
  - **Isolated `Testing` DB Fixtures (Step 5/6 E2E):**
    - Deterministic learner accounts (`learner@dailyspeak.test` and `streak-tester@dailyspeak.test`, role `USER`, BCrypt password hash) plus an `ADMIN` seed account (`admin@dailyspeak.test`) for RBAC verification.
    - Pre-seeded `UserLessonProgress` + `LessonCompletionLogs` covering `Completed` / `Current` / `Locked` states and UTC-midnight-crossing timestamps for `Asia/Ho_Chi_Minh` (`Zero`, `PendingToday`, `CompletedToday` streak states).
    - `Testing` environment uses a deterministic `IAiTutorClient` stub (zero external Gemini network calls during automated tests).

---

## 5. 3-Way Traceability Matrix (`Screen / Spec AC -> API -> DB`)

| Screen / Spec AC | API Endpoint & Field | DB Table.Column | Notes |
| :--- | :--- | :--- | :--- |
| `001` Auth Modal (`AC-3`, `AC-4`) | `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/auth/me` -> `data.accessToken`, `data.user.{id,email,displayName,initials,avatarUrl,role,preferredTargetLanguageCode,preferredNativeLanguageCode}` | `Users.{Id,Email,PasswordHash,DisplayName,AvatarUrl,Role,PreferredTargetLanguageCode,PreferredNativeLanguageCode,CreatedAtUtc}`, `RefreshTokens.{UserId,TokenHash,ExpiresAtUtc}` | `displayName`/`initials` derived from email local part; defaults `en -> vi` |
| `001` Guest Preview (`AC-2`) | `GET /api/speaking/topics?level=&targetLang=&nativeLang=&track=`, `GET /api/speaking/topics/{topicSlug}` -> `data[].{slug,targetLanguageCode,nativeLanguageCode,speechLocale,titleTarget,titleNative,proficiencyLevel,totalLessons}`, `data.lessons[]` | `SpeakingTopics.{Slug,TargetLanguageCode,NativeLanguageCode,SpeechLocale,TitleTarget,TitleNative,ProficiencyLevel,Track,SortOrder}`, `SpeakingLessons.{LessonSlug,TitleTarget,TitleNative,CategoryTag,SortOrder}` | Public `[AllowAnonymous]` |
| `001` Learner Hub & Roadmap (`AC-5`–`AC-11`) | `GET /api/speaking/me/topics?level=&targetLang=&nativeLang=&track=`, `GET /api/speaking/me/topics/{topicSlug}/roadmap` -> `completedLessons`, `currentLessonSlug`, `lessons[].status` | `SpeakingTopics`, `SpeakingLessons`, `UserLessonProgress.{UserId,LessonId,FirstCompletedAtUtc}` | `status` derived server-side (`Completed`/`Current`/`Locked`) |
| `001` Daily Streak (`AC-12`–`AC-15`) | `GET /api/speaking/me/streak?timezone=` -> `data.{streakDays,status,completedToday,resolvedTimezone}` | `LessonCompletionLogs.{UserId,CompletedAtUtc}` | Evaluated in IANA timezone (fallback `UTC`) |
| `002` Context & Role Setup (`AC-1`–`AC-13`) | `GET /api/speaking/lessons/{lessonSlug}`, `PUT /api/speaking/lessons/{lessonSlug}/role` -> `data.{targetLanguageCode,nativeLanguageCode,speechLocale,proficiencyLevel,scenarioTarget,scenarioNative,selectedRoleId,roles,goals,keyPatterns[].{phraseTarget,phoneticText,meaningNative}}` | `SpeakingTopics.{TargetLanguageCode,NativeLanguageCode,SpeechLocale,ProficiencyLevel}`, `SpeakingLessons.{ScenarioTarget,ScenarioNative}`, `SpeakingLessonRoles`, `SpeakingLessonGoals`, `SpeakingLessonKeyPatterns.{PhraseTarget,PhoneticText,MeaningNative}`, `UserLessonProgress.SelectedRoleId` | Blocks `Locked` lessons with `403` |
| `003` Shadowing Script (`AC-1`–`AC-11`) | `GET /api/speaking/lessons/{lessonSlug}/turns` -> `data.{selectedRoleId,turns[].{turnOrder,roleId,roleTitleTarget,roleTitleNative,textTarget,phoneticText,textNative}}` | `SpeakingLessonTurns.{LessonId,RoleId,TurnOrder,TextTarget,PhoneticText,TextNative}`, `UserLessonProgress.SelectedRoleId` | Read-only; drill state is FE-only; TTS/STT uses `speechLocale` |
| `004` Scripted Role-Play (`AC-1`–`AC-12`) | `GET .../turns`, `GET .../roleplay/status`, `POST .../roleplay/complete` -> `data.{isCompleted,records[]}` | `SpeakingLessonTurns`, `UserRolePlayCompletions.{UserId,LessonId,RoleId,RunCount,LastCompletedTurnCount,LastTotalTurnCount,LastSkippedTurnCount,LastAvgMatchPercent,FirstCompletedAtUtc,LastCompletedAtUtc}` | Does NOT mark lesson `Completed` or update streak |
| `005` Readiness & Modal (`AC-1`, `AC-2`) | `GET /api/speaking/lessons/{lessonSlug}/conversation/readiness` -> `data.{scenarios,repairPhrases[].{phraseTarget,phoneticText,meaningNative},activeSession,quota}` | `SpeakingLessonScenarios`, `SpeakingLessonRepairPhrases.{TargetLanguageCode,NativeLanguageCode,PhraseTarget,PhoneticText,MeaningNative}`, `ConversationSessions`, `ConversationMessages` | Includes `50/day` quota |
| `005` Start / Resume / Reload (`AC-2`, `AC-3`) | `POST /api/speaking/lessons/{lessonSlug}/conversation/sessions`, `GET /api/speaking/conversation/sessions/{sessionId}` -> `data.{sessionId,targetLanguageCode,nativeLanguageCode,speechLocale,proficiencyLevel,status,learnerTurnCount,messages[]}` | `ConversationSessions.{Id,UserId,LessonId,ScenarioId,RoleId,NativeLanguageCode,Style,Status,LearnerTurnCount,GoalAchieved}`, `ConversationMessages.{SessionId,Sender,TurnNumber,ContentTarget,PhoneticText,ContentNative,SuggestedReplyTarget,GoalAchieved}` | Max 1 `InProgress` per `(UserId,LessonId)` |
| `005` Live Turn, Hint & Completion (`AC-4`–`AC-12`) | `POST /api/speaking/conversation/sessions/{sessionId}/turns` -> `data.{userMessage,assistantMessage.{contentTarget,phoneticText,contentNative,suggestedReplyTarget,goalAchieved},completionOutcome}` | `ConversationMessages`, `ConversationSessions.{Status,LearnerTurnCount,GoalAchieved,CompletedAtUtc}`, `UserLessonProgress.{FirstCompletedAtUtc,LastCompletedAtUtc,CompletionCount}`, `LessonCompletionLogs.{UserId,LessonId,SessionId,CompletedAtUtc}` | Completes lesson at `>= 4` + `goalAchieved` or `10/10` |
| `005` Early Exit (`AC-8`) | `POST /api/speaking/conversation/sessions/{sessionId}/abandon` -> `data.{sessionId,status,abandonedAtUtc}` | `ConversationSessions.{Status,CompletedAtUtc}` | Sets `Status='Abandoned'`; no completion log |
