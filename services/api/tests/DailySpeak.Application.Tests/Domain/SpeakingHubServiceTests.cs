using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Services;

namespace DailySpeak.Application.Tests.Domain;

public class SpeakingHubServiceTests
{
    private readonly SpeakingHubService _service = new();

    [Fact]
    public void BuildLearnerTopicRoadmap_ShouldEnforceSequentialUnlockIndependently()
    {
        var lesson1Id = Guid.NewGuid();
        var lesson2Id = Guid.NewGuid();
        var lesson3Id = Guid.NewGuid();
        var completedAt = new DateTime(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc);

        var detail = CreateTopicDetail("daily-conversations", [lesson1Id, lesson2Id, lesson3Id]);
        var completed = new Dictionary<Guid, DateTime> { [lesson1Id] = completedAt };

        var roadmap = _service.BuildLearnerTopicRoadmap(detail, completed);

        Assert.False(roadmap.IsTopicCompleted);
        Assert.Equal(1, roadmap.Topic.CompletedLessons);
        Assert.Equal("daily-conversations-lesson-2", roadmap.Topic.CurrentLessonSlug);
        Assert.Equal(LessonProgressStatus.Completed, roadmap.Lessons[0].Status);
        Assert.Equal(LessonProgressStatus.Current, roadmap.Lessons[1].Status);
        Assert.Equal(LessonProgressStatus.Locked, roadmap.Lessons[2].Status);
    }

    [Fact]
    public void BuildLearnerTopicRoadmap_ShouldMarkTopicCompleted_WhenAllLessonsCompleted()
    {
        var l1 = Guid.NewGuid();
        var l2 = Guid.NewGuid();
        var detail = CreateTopicDetail("travel-and-dining", [l1, l2]);
        var completed = new Dictionary<Guid, DateTime>
        {
            [l1] = DateTime.UtcNow.AddDays(-1),
            [l2] = DateTime.UtcNow
        };

        var roadmap = _service.BuildLearnerTopicRoadmap(detail, completed);

        Assert.True(roadmap.IsTopicCompleted);
        Assert.Null(roadmap.Topic.CurrentLessonSlug);
        Assert.All(roadmap.Lessons, l => Assert.Equal(LessonProgressStatus.Completed, l.Status));
    }

    [Fact]
    public void ComputeStreak_ShouldReturnZero_WhenNoLogs()
    {
        var result = _service.ComputeStreak([], "Asia/Ho_Chi_Minh", new DateTime(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc));

        Assert.Equal(0, result.StreakDays);
        Assert.Equal(StreakStatus.Zero, result.Status);
        Assert.False(result.CompletedToday);
        Assert.Equal("Asia/Ho_Chi_Minh", result.ResolvedTimezone);
        Assert.Null(result.LastCompletedAtUtc);
        Assert.Equal(7, result.WeeklyActivity.Count);
        Assert.Equal(new DateOnly(2026, 12, 28), result.WeeklyActivity[0].LocalDate);
        Assert.Equal(1, result.WeeklyActivity[0].DayOfWeek);
        Assert.Equal(3, result.WeeklyActivity.Single(d => d.IsToday).DayOfWeek); // 2026-12-30 is Wednesday
        Assert.All(result.WeeklyActivity, day => Assert.False(day.HasCompleted));
    }

    [Fact]
    public void ComputeStreak_ShouldMarkSameWeekCompletion_EvenWhenStreakIsExpired()
    {
        // Now: Friday 2027-01-01 10:00 UTC; last completion was Monday 2026-12-28 10:00 UTC (streak expired => 0)
        var utcNow = new DateTime(2027, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var logs = new[] { new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc) };

        var result = _service.ComputeStreak(logs, "UTC", utcNow);

        Assert.Equal(0, result.StreakDays);
        Assert.Equal(StreakStatus.Zero, result.Status);
        Assert.Equal(7, result.WeeklyActivity.Count);
        Assert.True(result.WeeklyActivity[0].HasCompleted); // Monday T2
        Assert.True(result.WeeklyActivity[4].IsToday);      // Friday T6
        Assert.False(result.WeeklyActivity[4].HasCompleted);
    }

    [Fact]
    public void ComputeStreak_ShouldHandleSundayToMondayUtcBoundaryInHoChiMinhWeeklyActivity()
    {
        // 2026-12-27 17:30 UTC => 2026-12-28 00:30 +07:00 (Monday T2 of week 2026-12-28..2027-01-03)
        var utcNow = new DateTime(2026, 12, 30, 1, 0, 0, DateTimeKind.Utc);
        var logs = new[] { new DateTime(2026, 12, 27, 17, 30, 0, DateTimeKind.Utc) };

        var result = _service.ComputeStreak(logs, "Asia/Ho_Chi_Minh", utcNow);

        Assert.Equal(7, result.WeeklyActivity.Count);
        Assert.Equal(new DateOnly(2026, 12, 28), result.WeeklyActivity[0].LocalDate);
        Assert.True(result.WeeklyActivity[0].HasCompleted);
        Assert.Equal(new DateOnly(2027, 1, 3), result.WeeklyActivity[6].LocalDate);
    }

    [Fact]
    public void ComputeStreak_ShouldHandleUtcMidnightCrossingInHoChiMinhTimezone()
    {
        // Now: 2026-12-30 01:00 UTC => 2026-12-30 08:00 +07:00
        var utcNow = new DateTime(2026, 12, 30, 1, 0, 0, DateTimeKind.Utc);
        var logs = new[]
        {
            // 2026-12-29 18:00 UTC => 2026-12-30 01:00 +07:00 (Today!)
            new DateTime(2026, 12, 29, 18, 0, 0, DateTimeKind.Utc),
            // 2026-12-29 17:30 UTC => 2026-12-30 00:30 +07:00 (Same local day dedup)
            new DateTime(2026, 12, 29, 17, 30, 0, DateTimeKind.Utc),
            // 2026-12-28 20:00 UTC => 2026-12-29 03:00 +07:00 (Yesterday!)
            new DateTime(2026, 12, 28, 20, 0, 0, DateTimeKind.Utc)
        };

        var result = _service.ComputeStreak(logs, "Asia/Ho_Chi_Minh", utcNow);

        Assert.Equal(2, result.StreakDays);
        Assert.Equal(StreakStatus.CompletedToday, result.Status);
        Assert.True(result.CompletedToday);
        Assert.Equal("Asia/Ho_Chi_Minh", result.ResolvedTimezone);
    }

    [Fact]
    public void ComputeStreak_ShouldReturnPendingToday_WhenLastCompletionWasYesterday()
    {
        var utcNow = new DateTime(2026, 12, 30, 10, 0, 0, DateTimeKind.Utc);
        var logs = new[]
        {
            new DateTime(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc)
        };

        var result = _service.ComputeStreak(logs, "UTC", utcNow);

        Assert.Equal(2, result.StreakDays);
        Assert.Equal(StreakStatus.PendingToday, result.Status);
        Assert.False(result.CompletedToday);
    }

    [Fact]
    public void ComputeStreak_ShouldFallbackToUtc_WhenTimezoneIsInvalid()
    {
        var utcNow = new DateTime(2026, 12, 30, 10, 0, 0, DateTimeKind.Utc);
        var logs = new[] { new DateTime(2026, 12, 30, 9, 0, 0, DateTimeKind.Utc) };

        var result = _service.ComputeStreak(logs, "Invalid/Timezone", utcNow);

        Assert.Equal(1, result.StreakDays);
        Assert.Equal(StreakStatus.CompletedToday, result.Status);
        Assert.Equal("UTC", result.ResolvedTimezone);
    }

    private static SpeakingTopicDetailModel CreateTopicDetail(string topicSlug, Guid[] lessonIds)
    {
        var topic = new SpeakingTopicSummaryModel(
            Guid.NewGuid(),
            topicSlug,
            "en",
            "vi",
            "en-US",
            "Topic",
            "Chủ đề",
            "Desc",
            "Mô tả",
            "A1",
            SpeakingTrack.Lessons,
            1,
            lessonIds.Length);

        var lessons = lessonIds.Select((id, idx) => new SpeakingLessonSummaryModel(
            id,
            $"{topicSlug}-lesson-{idx + 1}",
            $"Lesson {idx + 1}",
            $"Bài {idx + 1}",
            "Desc",
            "Mô tả",
            "Everyday",
            idx + 1,
            10)).ToList();

        return new SpeakingTopicDetailModel(topic, lessons);
    }
}
