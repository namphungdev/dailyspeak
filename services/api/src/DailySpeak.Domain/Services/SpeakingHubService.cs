using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Interfaces.Services;

namespace DailySpeak.Domain.Services;

public class SpeakingHubService : ISpeakingHubService
{
    public LearnerTopicSummaryModel BuildLearnerTopicSummary(
        SpeakingTopicDetailModel topicDetail,
        IReadOnlyDictionary<Guid, DateTime> completedLessons)
    {
        var orderedLessons = topicDetail.Lessons.OrderBy(l => l.SortOrder).ToList();
        var completedCount = 0;
        string? currentLessonSlug = null;

        foreach (var lesson in orderedLessons)
        {
            if (completedLessons.ContainsKey(lesson.Id))
            {
                completedCount++;
            }
            else if (currentLessonSlug is null)
            {
                currentLessonSlug = lesson.Slug;
            }
        }

        var isTopicCompleted = orderedLessons.Count > 0 && completedCount == orderedLessons.Count;
        var topic = topicDetail.Topic;

        return new LearnerTopicSummaryModel(
            Id: topic.Id,
            Slug: topic.Slug,
            TargetLanguageCode: topic.TargetLanguageCode,
            NativeLanguageCode: topic.NativeLanguageCode,
            SpeechLocale: topic.SpeechLocale,
            TitleTarget: topic.TitleTarget,
            TitleNative: topic.TitleNative,
            DescriptionTarget: topic.DescriptionTarget,
            DescriptionNative: topic.DescriptionNative,
            ProficiencyLevel: topic.ProficiencyLevel,
            Track: topic.Track,
            SortOrder: topic.SortOrder,
            TotalLessons: orderedLessons.Count,
            CompletedLessons: completedCount,
            CurrentLessonSlug: currentLessonSlug,
            IsTopicCompleted: isTopicCompleted);
    }

    public LearnerTopicRoadmapModel BuildLearnerTopicRoadmap(
        SpeakingTopicDetailModel topicDetail,
        IReadOnlyDictionary<Guid, DateTime> completedLessons)
    {
        var orderedLessons = topicDetail.Lessons.OrderBy(l => l.SortOrder).ToList();
        var roadmapLessons = new List<LearnerRoadmapLessonModel>(orderedLessons.Count);
        var currentAssigned = false;

        foreach (var lesson in orderedLessons)
        {
            LessonProgressStatus status;
            DateTime? completedAtUtc = null;

            if (completedLessons.TryGetValue(lesson.Id, out var completedTimestamp))
            {
                status = LessonProgressStatus.Completed;
                completedAtUtc = completedTimestamp;
            }
            else if (!currentAssigned)
            {
                status = LessonProgressStatus.Current;
                currentAssigned = true;
            }
            else
            {
                status = LessonProgressStatus.Locked;
            }

            roadmapLessons.Add(new LearnerRoadmapLessonModel(
                Id: lesson.Id,
                Slug: lesson.Slug,
                TitleTarget: lesson.TitleTarget,
                TitleNative: lesson.TitleNative,
                DescriptionTarget: lesson.DescriptionTarget,
                DescriptionNative: lesson.DescriptionNative,
                CategoryTag: lesson.CategoryTag,
                SortOrder: lesson.SortOrder,
                EstimatedMinutes: lesson.EstimatedMinutes,
                Status: status,
                CompletedAtUtc: completedAtUtc));
        }

        var summary = BuildLearnerTopicSummary(topicDetail, completedLessons);
        return new LearnerTopicRoadmapModel(
            Topic: summary,
            Lessons: roadmapLessons,
            IsTopicCompleted: summary.IsTopicCompleted);
    }

    public LearnerStreakSummaryModel ComputeStreak(
        IReadOnlyList<DateTime> completedAtUtcDescending,
        string? ianaTimeZone,
        DateTime utcNow)
    {
        var (timeZone, resolvedId) = ResolveTimeZone(ianaTimeZone);
        var utcNormalizedNow = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);
        var todayLocal = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcNormalizedNow, timeZone));

        if (completedAtUtcDescending.Count == 0)
        {
            return new LearnerStreakSummaryModel(
                StreakDays: 0,
                Status: StreakStatus.Zero,
                CompletedToday: false,
                ResolvedTimezone: resolvedId,
                LastCompletedAtUtc: null,
                WeeklyActivity: BuildWeeklyActivity(todayLocal, []));
        }

        var orderedUtc = completedAtUtcDescending
            .Select(dt => DateTime.SpecifyKind(dt, DateTimeKind.Utc))
            .OrderByDescending(dt => dt)
            .ToList();

        var lastCompletedAtUtc = orderedUtc[0];

        var uniqueDates = new List<DateOnly>();
        foreach (var utcTimestamp in orderedUtc)
        {
            var localDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcTimestamp, timeZone));
            if (uniqueDates.Count == 0 || uniqueDates[^1] != localDate)
            {
                uniqueDates.Add(localDate);
            }
        }

        var weeklyActivity = BuildWeeklyActivity(todayLocal, uniqueDates);
        var mostRecentDate = uniqueDates[0];
        var completedToday = mostRecentDate == todayLocal;
        var yesterdayLocal = todayLocal.AddDays(-1);

        if (mostRecentDate < yesterdayLocal)
        {
            return new LearnerStreakSummaryModel(
                StreakDays: 0,
                Status: StreakStatus.Zero,
                CompletedToday: false,
                ResolvedTimezone: resolvedId,
                LastCompletedAtUtc: lastCompletedAtUtc,
                WeeklyActivity: weeklyActivity);
        }

        var streakDays = 1;
        var expectedDate = mostRecentDate.AddDays(-1);
        for (var i = 1; i < uniqueDates.Count; i++)
        {
            if (uniqueDates[i] == expectedDate)
            {
                streakDays++;
                expectedDate = expectedDate.AddDays(-1);
            }
            else if (uniqueDates[i] < expectedDate)
            {
                break;
            }
        }

        var status = completedToday ? StreakStatus.CompletedToday : StreakStatus.PendingToday;
        return new LearnerStreakSummaryModel(
            StreakDays: streakDays,
            Status: status,
            CompletedToday: completedToday,
            ResolvedTimezone: resolvedId,
            LastCompletedAtUtc: lastCompletedAtUtc,
            WeeklyActivity: weeklyActivity);
    }

    private static IReadOnlyList<WeeklyStreakDayModel> BuildWeeklyActivity(
        DateOnly todayLocal,
        IReadOnlyCollection<DateOnly> completedDates)
    {
        var completedSet = completedDates.Count == 0
            ? new HashSet<DateOnly>()
            : new HashSet<DateOnly>(completedDates);

        var offsetFromMonday = ((int)todayLocal.DayOfWeek + 6) % 7;
        var monday = todayLocal.AddDays(-offsetFromMonday);

        var days = new List<WeeklyStreakDayModel>(7);
        for (var i = 0; i < 7; i++)
        {
            var date = monday.AddDays(i);
            days.Add(new WeeklyStreakDayModel(
                DayOfWeek: i + 1,
                LocalDate: date,
                IsToday: date == todayLocal,
                HasCompleted: completedSet.Contains(date)));
        }

        return days;
    }

    private static (TimeZoneInfo TimeZone, string ResolvedId) ResolveTimeZone(string? ianaTimeZone)
    {
        if (string.IsNullOrWhiteSpace(ianaTimeZone))
        {
            return (TimeZoneInfo.Utc, "UTC");
        }

        var candidate = ianaTimeZone.Trim();
        if (TimeZoneInfo.TryFindSystemTimeZoneById(candidate, out var tz))
        {
            return (tz, candidate);
        }

        return (TimeZoneInfo.Utc, "UTC");
    }
}
