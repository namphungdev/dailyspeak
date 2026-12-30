using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailySpeak.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class Wave1SpeakingPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                table: "Users",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "Users",
                type: "datetime2(3)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "Users",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredNativeLanguageCode",
                table: "Users",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "vi");

            migrationBuilder.AddColumn<string>(
                name: "PreferredTargetLanguageCode",
                table: "Users",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "en");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "USER");

            migrationBuilder.Sql(@"
UPDATE [Users]
SET
    [Email] = LOWER(CONCAT(LEFT(COALESCE(NULLIF([UserName], N''), N'user'), 80), N'_', LEFT(CAST([Id] AS NVARCHAR(36)), 8), N'@local.invalid')),
    [DisplayName] = LEFT(COALESCE(NULLIF([UserName], N''), N'user'), 120),
    [Role] = COALESCE(NULLIF([Role], N''), N'USER'),
    [PreferredTargetLanguageCode] = COALESCE(NULLIF([PreferredTargetLanguageCode], N''), N'en'),
    [PreferredNativeLanguageCode] = COALESCE(NULLIF([PreferredNativeLanguageCode], N''), N'vi'),
    [CreatedAtUtc] = CASE WHEN [CreatedAtUtc] = '0001-01-01T00:00:00' THEN GETUTCDATE() ELSE [CreatedAtUtc] END
WHERE [Email] IS NULL OR [Email] = N'';
");

            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "Users",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeakingTopics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    TargetLanguageCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "en"),
                    NativeLanguageCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "vi"),
                    SpeechLocale = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false, defaultValue: "en-US"),
                    TitleTarget = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    TitleNative = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    DescriptionTarget = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DescriptionNative = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProficiencyLevel = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false, defaultValue: "A1"),
                    Track = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false, defaultValue: "Lessons"),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingTopics", x => x.Id);
                    table.CheckConstraint("CK_SpeakingTopics_Track", "[Track] IN ('Lessons')");
                });

            migrationBuilder.CreateTable(
                name: "SpeakingLessons",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonSlug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    TitleTarget = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    TitleNative = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    DescriptionTarget = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DescriptionNative = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ScenarioTarget = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                    ScenarioNative = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                    CategoryTag = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    EstimatedMinutes = table.Column<int>(type: "int", nullable: false, defaultValue: 10),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingLessons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeakingLessons_SpeakingTopics_TopicId",
                        column: x => x.TopicId,
                        principalTable: "SpeakingTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeakingLessonGoals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    TextTarget = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TextNative = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingLessonGoals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeakingLessonGoals_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeakingLessonKeyPatterns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    PhraseTarget = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    PhoneticText = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    MeaningNative = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingLessonKeyPatterns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeakingLessonKeyPatterns_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeakingLessonRepairPhrases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TargetLanguageCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "en"),
                    NativeLanguageCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "vi"),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    PhraseTarget = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PhoneticText = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    MeaningNative = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingLessonRepairPhrases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeakingLessonRepairPhrases_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeakingLessonRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleCode = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    TitleTarget = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    TitleNative = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DescriptionTarget = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DescriptionNative = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingLessonRoles", x => x.Id);
                    table.CheckConstraint("CK_SpeakingLessonRoles_RoleCode", "[RoleCode] IN ('a', 'b')");
                    table.ForeignKey(
                        name: "FK_SpeakingLessonRoles_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeakingLessonScenarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VariationCode = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    TitleTarget = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    TitleNative = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    DescriptionTarget = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DescriptionNative = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SystemPromptContext = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingLessonScenarios", x => x.Id);
                    table.CheckConstraint("CK_SpeakingLessonScenarios_VariationCode", "[VariationCode] IN ('v1', 'v2')");
                    table.ForeignKey(
                        name: "FK_SpeakingLessonScenarios_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeakingLessonTurns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TurnOrder = table.Column<int>(type: "int", nullable: false),
                    TextTarget = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    PhoneticText = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    TextNative = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakingLessonTurns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeakingLessonTurns_SpeakingLessonRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "SpeakingLessonRoles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SpeakingLessonTurns_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLessonProgress",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SelectedRoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FirstCompletedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    LastCompletedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: true),
                    CompletionCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLessonProgress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLessonProgress_SpeakingLessonRoles_SelectedRoleId",
                        column: x => x.SelectedRoleId,
                        principalTable: "SpeakingLessonRoles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserLessonProgress_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserLessonProgress_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRolePlayCompletions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RunCount = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    LastCompletedTurnCount = table.Column<int>(type: "int", nullable: false),
                    LastTotalTurnCount = table.Column<int>(type: "int", nullable: false),
                    LastSkippedTurnCount = table.Column<int>(type: "int", nullable: false),
                    LastAvgMatchPercent = table.Column<int>(type: "int", nullable: true),
                    FirstCompletedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    LastCompletedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRolePlayCompletions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRolePlayCompletions_SpeakingLessonRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "SpeakingLessonRoles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserRolePlayCompletions_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserRolePlayCompletions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConversationSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ScenarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NativeLanguageCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "vi"),
                    Style = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false, defaultValue: "coach"),
                    Status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false, defaultValue: "InProgress"),
                    LearnerTurnCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    GoalAchieved = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationSessions", x => x.Id);
                    table.CheckConstraint("CK_ConversationSessions_Status", "[Status] IN ('InProgress', 'Completed', 'Abandoned')");
                    table.CheckConstraint("CK_ConversationSessions_Style", "[Style] IN ('coach', 'natural')");
                    table.ForeignKey(
                        name: "FK_ConversationSessions_SpeakingLessonRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "SpeakingLessonRoles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConversationSessions_SpeakingLessonScenarios_ScenarioId",
                        column: x => x.ScenarioId,
                        principalTable: "SpeakingLessonScenarios",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConversationSessions_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConversationSessions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConversationMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sender = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    TurnNumber = table.Column<int>(type: "int", nullable: false),
                    ContentTarget = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    PhoneticText = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    ContentNative = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SuggestedReplyTarget = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    GoalAchieved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationMessages", x => x.Id);
                    table.CheckConstraint("CK_ConversationMessages_Sender", "[Sender] IN ('User', 'Assistant')");
                    table.ForeignKey(
                        name: "FK_ConversationMessages_ConversationSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "ConversationSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LessonCompletionLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LessonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonCompletionLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LessonCompletionLogs_ConversationSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "ConversationSessions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LessonCompletionLogs_SpeakingLessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "SpeakingLessons",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LessonCompletionLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UQ_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_Role",
                table: "Users",
                sql: "[Role] IN ('USER', 'ADMIN')");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationMessages_SessionId_CreatedAtUtc",
                table: "ConversationMessages",
                columns: new[] { "SessionId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationMessages_SessionId_Sender_CreatedAtUtc",
                table: "ConversationMessages",
                columns: new[] { "SessionId", "Sender", "CreatedAtUtc" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationSessions_LessonId",
                table: "ConversationSessions",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationSessions_RoleId",
                table: "ConversationSessions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationSessions_ScenarioId",
                table: "ConversationSessions",
                column: "ScenarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationSessions_UserId_StartedAtUtc",
                table: "ConversationSessions",
                columns: new[] { "UserId", "StartedAtUtc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "UQ_ConversationSessions_Active_UserId_LessonId",
                table: "ConversationSessions",
                columns: new[] { "UserId", "LessonId" },
                unique: true,
                filter: "[Status] = 'InProgress'");

            migrationBuilder.CreateIndex(
                name: "IX_LessonCompletionLogs_LessonId",
                table: "LessonCompletionLogs",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonCompletionLogs_SessionId",
                table: "LessonCompletionLogs",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonCompletionLogs_UserId_CompletedAtUtc",
                table: "LessonCompletionLogs",
                columns: new[] { "UserId", "CompletedAtUtc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UQ_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpeakingLessonGoals_LessonId",
                table: "SpeakingLessonGoals",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_SpeakingLessonKeyPatterns_LessonId",
                table: "SpeakingLessonKeyPatterns",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_SpeakingLessonRepairPhrases_Lang_LessonId_SortOrder",
                table: "SpeakingLessonRepairPhrases",
                columns: new[] { "TargetLanguageCode", "NativeLanguageCode", "LessonId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_SpeakingLessonRepairPhrases_LessonId",
                table: "SpeakingLessonRepairPhrases",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "UQ_SpeakingLessonRoles_LessonId_RoleCode",
                table: "SpeakingLessonRoles",
                columns: new[] { "LessonId", "RoleCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_SpeakingLessons_LessonSlug",
                table: "SpeakingLessons",
                column: "LessonSlug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_SpeakingLessons_TopicId_SortOrder",
                table: "SpeakingLessons",
                columns: new[] { "TopicId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_SpeakingLessonScenarios_LessonId_VariationCode",
                table: "SpeakingLessonScenarios",
                columns: new[] { "LessonId", "VariationCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpeakingLessonTurns_RoleId",
                table: "SpeakingLessonTurns",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "UQ_SpeakingLessonTurns_LessonId_TurnOrder",
                table: "SpeakingLessonTurns",
                columns: new[] { "LessonId", "TurnOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpeakingTopics_Lang_Track_Level_SortOrder",
                table: "SpeakingTopics",
                columns: new[] { "TargetLanguageCode", "NativeLanguageCode", "Track", "ProficiencyLevel", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "UQ_SpeakingTopics_Slug",
                table: "SpeakingTopics",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserLessonProgress_LessonId",
                table: "UserLessonProgress",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLessonProgress_SelectedRoleId",
                table: "UserLessonProgress",
                column: "SelectedRoleId");

            migrationBuilder.CreateIndex(
                name: "UQ_UserLessonProgress_UserId_LessonId",
                table: "UserLessonProgress",
                columns: new[] { "UserId", "LessonId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRolePlayCompletions_LessonId",
                table: "UserRolePlayCompletions",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRolePlayCompletions_RoleId",
                table: "UserRolePlayCompletions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "UQ_UserRolePlayCompletions_UserId_LessonId_RoleId",
                table: "UserRolePlayCompletions",
                columns: new[] { "UserId", "LessonId", "RoleId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConversationMessages");

            migrationBuilder.DropTable(
                name: "LessonCompletionLogs");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "SpeakingLessonGoals");

            migrationBuilder.DropTable(
                name: "SpeakingLessonKeyPatterns");

            migrationBuilder.DropTable(
                name: "SpeakingLessonRepairPhrases");

            migrationBuilder.DropTable(
                name: "SpeakingLessonTurns");

            migrationBuilder.DropTable(
                name: "UserLessonProgress");

            migrationBuilder.DropTable(
                name: "UserRolePlayCompletions");

            migrationBuilder.DropTable(
                name: "ConversationSessions");

            migrationBuilder.DropTable(
                name: "SpeakingLessonRoles");

            migrationBuilder.DropTable(
                name: "SpeakingLessonScenarios");

            migrationBuilder.DropTable(
                name: "SpeakingLessons");

            migrationBuilder.DropTable(
                name: "SpeakingTopics");

            migrationBuilder.DropIndex(
                name: "UQ_Users_Email",
                table: "Users");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Users_Role",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PreferredNativeLanguageCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PreferredTargetLanguageCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);
        }
    }
}
