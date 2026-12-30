using DailySpeak.Infra.Entities;
using Microsoft.EntityFrameworkCore;

namespace DailySpeak.Infra.Data.Seeding;

public static class TestingFixtureSeeder
{
    public const string DefaultTestPassword = "Password123!";
    public const string LearnerEmail = "learner@dailyspeak.test";
    public const string StreakTesterEmail = "streak-tester@dailyspeak.test";
    public const string AdminEmail = "admin@dailyspeak.test";

    public static async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
    {
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(DefaultTestPassword);
        var nowUtc = DateTime.UtcNow;

        var learner = await EnsureUserAsync(
            dbContext,
            LearnerEmail,
            "learner",
            "learner",
            "USER",
            passwordHash,
            nowUtc,
            cancellationToken);

        var streakTester = await EnsureUserAsync(
            dbContext,
            StreakTesterEmail,
            "streak-tester",
            "streak-tester",
            "USER",
            passwordHash,
            nowUtc,
            cancellationToken);

        await EnsureUserAsync(
            dbContext,
            AdminEmail,
            "admin",
            "admin",
            "ADMIN",
            passwordHash,
            nowUtc,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        var firstTopicLesson = await dbContext.SpeakingLessons
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.LessonSlug == "daily-greetings-and-introductions", cancellationToken);

        if (firstTopicLesson is not null)
        {
            var hasLearnerProgress = await dbContext.UserLessonProgress
                .AnyAsync(p => p.UserId == learner.Id && p.LessonId == firstTopicLesson.Id, cancellationToken);

            if (!hasLearnerProgress)
            {
                var yesterdayUtc = nowUtc.AddDays(-1);
                dbContext.UserLessonProgress.Add(new UserLessonProgressEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = learner.Id,
                    LessonId = firstTopicLesson.Id,
                    FirstCompletedAtUtc = yesterdayUtc,
                    LastCompletedAtUtc = yesterdayUtc,
                    CompletionCount = 1,
                    UpdatedAtUtc = yesterdayUtc
                });

                dbContext.LessonCompletionLogs.Add(new LessonCompletionLogEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = learner.Id,
                    LessonId = firstTopicLesson.Id,
                    CompletedAtUtc = yesterdayUtc
                });
            }

            var hasStreakLogs = await dbContext.LessonCompletionLogs
                .AnyAsync(l => l.UserId == streakTester.Id, cancellationToken);

            if (!hasStreakLogs)
            {
                // Seed 2 consecutive local days in Asia/Ho_Chi_Minh (+07:00) ending yesterday local date,
                // including a UTC-midnight-crossing timestamp (18:00 UTC = 01:00 +07:00 next local day).
                var hcmZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
                var todayLocal = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, hcmZone).Date;
                var yesterdayLocalUtc = TimeZoneInfo.ConvertTimeToUtc(todayLocal.AddDays(-1).AddHours(1), hcmZone);
                var twoDaysAgoLocalUtc = TimeZoneInfo.ConvertTimeToUtc(todayLocal.AddDays(-2).AddHours(1), hcmZone);

                dbContext.LessonCompletionLogs.AddRange(
                    new LessonCompletionLogEntity
                    {
                        Id = Guid.NewGuid(),
                        UserId = streakTester.Id,
                        LessonId = firstTopicLesson.Id,
                        CompletedAtUtc = yesterdayLocalUtc
                    },
                    new LessonCompletionLogEntity
                    {
                        Id = Guid.NewGuid(),
                        UserId = streakTester.Id,
                        LessonId = firstTopicLesson.Id,
                        CompletedAtUtc = twoDaysAgoLocalUtc
                    });
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task<UserEntity> EnsureUserAsync(
        ApplicationDbContext dbContext,
        string email,
        string userName,
        string displayName,
        string role,
        string passwordHash,
        DateTime createdAtUtc,
        CancellationToken cancellationToken)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var existing = await dbContext.USERS.FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            Email = normalized,
            DisplayName = displayName,
            Role = role,
            PasswordHash = passwordHash,
            PreferredTargetLanguageCode = "en",
            PreferredNativeLanguageCode = "vi",
            CreatedAtUtc = createdAtUtc
        };

        dbContext.USERS.Add(user);
        return user;
    }
}
