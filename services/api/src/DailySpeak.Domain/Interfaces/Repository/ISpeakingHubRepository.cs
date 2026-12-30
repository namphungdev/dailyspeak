using DailySpeak.Domain.Entities;

namespace DailySpeak.Domain.Interfaces.Repository;

public interface ISpeakingHubRepository
{
    Task<IReadOnlyList<SpeakingTopicDetailModel>> GetPublishedTopicsWithLessonsAsync(
        string targetLanguageCode,
        string nativeLanguageCode,
        SpeakingTrack track,
        string? proficiencyLevel,
        CancellationToken cancellationToken = default);

    Task<SpeakingTopicDetailModel?> GetPublishedTopicBySlugAsync(
        string topicSlug,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, DateTime>> GetUserCompletedLessonsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DateTime>> GetUserCompletionTimestampsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
