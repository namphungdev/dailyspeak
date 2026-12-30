using DailySpeak.Domain.Entities;

namespace DailySpeak.Domain.Interfaces.Services;

public interface ISpeakingHubService
{
    LearnerTopicSummaryModel BuildLearnerTopicSummary(
        SpeakingTopicDetailModel topicDetail,
        IReadOnlyDictionary<Guid, DateTime> completedLessons);

    LearnerTopicRoadmapModel BuildLearnerTopicRoadmap(
        SpeakingTopicDetailModel topicDetail,
        IReadOnlyDictionary<Guid, DateTime> completedLessons);

    LearnerStreakSummaryModel ComputeStreak(
        IReadOnlyList<DateTime> completedAtUtcDescending,
        string? ianaTimeZone,
        DateTime utcNow);
}
