using DailySpeak.Application.DTOs.Response.SpeakingHub;
using DailySpeak.Domain.Entities;
using MediatR;

namespace DailySpeak.Application.Queries.SpeakingHub;

public sealed record GetPublicSpeakingTopicsQuery(
    string? Level,
    string TargetLang = "en",
    string NativeLang = "vi",
    SpeakingTrack Track = SpeakingTrack.Lessons) : IRequest<IReadOnlyList<PublicTopicSummaryDto>>;

public sealed record GetPublicSpeakingTopicDetailQuery(
    string TopicSlug) : IRequest<PublicTopicDetailDto>;

public sealed record GetLearnerSpeakingTopicsQuery(
    Guid UserId,
    string? Level,
    string TargetLang = "en",
    string NativeLang = "vi",
    SpeakingTrack Track = SpeakingTrack.Lessons) : IRequest<IReadOnlyList<LearnerTopicSummaryDto>>;

public sealed record GetLearnerTopicRoadmapQuery(
    Guid UserId,
    string TopicSlug) : IRequest<LearnerTopicRoadmapDto>;

public sealed record GetLearnerStreakQuery(
    Guid UserId,
    string? Timezone) : IRequest<LearnerStreakSummaryDto>;
