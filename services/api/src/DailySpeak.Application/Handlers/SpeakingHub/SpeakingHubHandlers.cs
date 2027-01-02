using DailySpeak.Application.DTOs.Response.SpeakingHub;
using DailySpeak.Application.Queries.SpeakingHub;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Net;

namespace DailySpeak.Application.Handlers.SpeakingHub;

internal static class SpeakingHubDtoMapper
{
    public static PublicTopicSummaryDto ToPublicTopicSummaryDto(SpeakingTopicSummaryModel m) => new(
        m.Id, m.Slug, m.TargetLanguageCode, m.NativeLanguageCode, m.SpeechLocale,
        m.TitleTarget, m.TitleNative, m.DescriptionTarget, m.DescriptionNative,
        m.ProficiencyLevel, m.Track, m.SortOrder, m.TotalLessons);

    public static PublicLessonSummaryDto ToPublicLessonSummaryDto(SpeakingLessonSummaryModel l) => new(
        l.Id, l.Slug, l.TitleTarget, l.TitleNative, l.DescriptionTarget,
        l.DescriptionNative, l.CategoryTag, l.SortOrder, l.EstimatedMinutes);

    public static LearnerTopicSummaryDto ToLearnerTopicSummaryDto(LearnerTopicSummaryModel m) => new(
        m.Id, m.Slug, m.TargetLanguageCode, m.NativeLanguageCode, m.SpeechLocale,
        m.TitleTarget, m.TitleNative, m.DescriptionTarget, m.DescriptionNative,
        m.ProficiencyLevel, m.Track, m.SortOrder, m.TotalLessons,
        m.CompletedLessons, m.CurrentLessonSlug, m.IsTopicCompleted);

    public static LearnerRoadmapLessonDto ToLearnerRoadmapLessonDto(LearnerRoadmapLessonModel l) => new(
        l.Id, l.Slug, l.TitleTarget, l.TitleNative, l.DescriptionTarget,
        l.DescriptionNative, l.CategoryTag, l.SortOrder, l.EstimatedMinutes,
        l.Status, l.CompletedAtUtc.HasValue ? DateTime.SpecifyKind(l.CompletedAtUtc.Value, DateTimeKind.Utc) : null);
}

public class GetPublicSpeakingTopicsHandler
    : IRequestHandler<GetPublicSpeakingTopicsQuery, IReadOnlyList<PublicTopicSummaryDto>>
{
    private readonly ISpeakingHubRepository _repository;

    public GetPublicSpeakingTopicsHandler(ISpeakingHubRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<PublicTopicSummaryDto>> Handle(
        GetPublicSpeakingTopicsQuery request,
        CancellationToken cancellationToken)
    {
        var topics = await _repository.GetPublishedTopicsWithLessonsAsync(
            request.TargetLang,
            request.NativeLang,
            request.Track,
            request.Level,
            cancellationToken);

        return topics
            .Select(t => SpeakingHubDtoMapper.ToPublicTopicSummaryDto(t.Topic))
            .ToList();
    }
}

public class GetPublicSpeakingTopicDetailHandler
    : IRequestHandler<GetPublicSpeakingTopicDetailQuery, PublicTopicDetailDto>
{
    private readonly ISpeakingHubRepository _repository;
    private readonly ILogger<GetPublicSpeakingTopicDetailHandler> _logger;

    public GetPublicSpeakingTopicDetailHandler(
        ISpeakingHubRepository repository,
        ILogger<GetPublicSpeakingTopicDetailHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PublicTopicDetailDto> Handle(
        GetPublicSpeakingTopicDetailQuery request,
        CancellationToken cancellationToken)
    {
        var detail = await _repository.GetPublishedTopicBySlugAsync(request.TopicSlug, cancellationToken);
        if (detail is null)
        {
            _logger.LogWarning("SpeakingTopicNotFound {TopicSlug}", request.TopicSlug);
            throw new DomainException($"Topic '{request.TopicSlug}' was not found.", (int)HttpStatusCode.NotFound);
        }

        return new PublicTopicDetailDto(
            SpeakingHubDtoMapper.ToPublicTopicSummaryDto(detail.Topic),
            detail.Lessons.Select(SpeakingHubDtoMapper.ToPublicLessonSummaryDto).ToList());
    }
}

public class GetLearnerSpeakingTopicsHandler
    : IRequestHandler<GetLearnerSpeakingTopicsQuery, IReadOnlyList<LearnerTopicSummaryDto>>
{
    private readonly ISpeakingHubRepository _repository;
    private readonly ISpeakingHubService _speakingHubService;

    public GetLearnerSpeakingTopicsHandler(
        ISpeakingHubRepository repository,
        ISpeakingHubService speakingHubService)
    {
        _repository = repository;
        _speakingHubService = speakingHubService;
    }

    public async Task<IReadOnlyList<LearnerTopicSummaryDto>> Handle(
        GetLearnerSpeakingTopicsQuery request,
        CancellationToken cancellationToken)
    {
        var topics = await _repository.GetPublishedTopicsWithLessonsAsync(
            request.TargetLang,
            request.NativeLang,
            request.Track,
            request.Level,
            cancellationToken);

        var completedLessons = await _repository.GetUserCompletedLessonsAsync(request.UserId, cancellationToken);

        return topics
            .Select(t => SpeakingHubDtoMapper.ToLearnerTopicSummaryDto(
                _speakingHubService.BuildLearnerTopicSummary(t, completedLessons)))
            .ToList();
    }
}

public class GetLearnerTopicRoadmapHandler
    : IRequestHandler<GetLearnerTopicRoadmapQuery, LearnerTopicRoadmapDto>
{
    private readonly ISpeakingHubRepository _repository;
    private readonly ISpeakingHubService _speakingHubService;
    private readonly ILogger<GetLearnerTopicRoadmapHandler> _logger;

    public GetLearnerTopicRoadmapHandler(
        ISpeakingHubRepository repository,
        ISpeakingHubService speakingHubService,
        ILogger<GetLearnerTopicRoadmapHandler> logger)
    {
        _repository = repository;
        _speakingHubService = speakingHubService;
        _logger = logger;
    }

    public async Task<LearnerTopicRoadmapDto> Handle(
        GetLearnerTopicRoadmapQuery request,
        CancellationToken cancellationToken)
    {
        var detail = await _repository.GetPublishedTopicBySlugAsync(request.TopicSlug, cancellationToken);
        if (detail is null)
        {
            _logger.LogWarning("SpeakingTopicNotFound {TopicSlug}", request.TopicSlug);
            throw new DomainException($"Topic '{request.TopicSlug}' was not found.", (int)HttpStatusCode.NotFound);
        }

        var completedLessons = await _repository.GetUserCompletedLessonsAsync(request.UserId, cancellationToken);
        var roadmap = _speakingHubService.BuildLearnerTopicRoadmap(detail, completedLessons);

        return new LearnerTopicRoadmapDto(
            SpeakingHubDtoMapper.ToLearnerTopicSummaryDto(roadmap.Topic),
            roadmap.Lessons.Select(SpeakingHubDtoMapper.ToLearnerRoadmapLessonDto).ToList(),
            roadmap.IsTopicCompleted);
    }
}

public class GetLearnerStreakHandler
    : IRequestHandler<GetLearnerStreakQuery, LearnerStreakSummaryDto>
{
    private readonly ISpeakingHubRepository _repository;
    private readonly ISpeakingHubService _speakingHubService;

    public GetLearnerStreakHandler(
        ISpeakingHubRepository repository,
        ISpeakingHubService speakingHubService)
    {
        _repository = repository;
        _speakingHubService = speakingHubService;
    }

    public async Task<LearnerStreakSummaryDto> Handle(
        GetLearnerStreakQuery request,
        CancellationToken cancellationToken)
    {
        var timestamps = await _repository.GetUserCompletionTimestampsAsync(request.UserId, cancellationToken);
        var streak = _speakingHubService.ComputeStreak(timestamps, request.Timezone, DateTime.UtcNow);

        var weeklyActivity = streak.WeeklyActivity
            .Select(day => new WeeklyStreakDayDto(
                day.DayOfWeek,
                day.LocalDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                day.IsToday,
                day.HasCompleted))
            .ToList();

        return new LearnerStreakSummaryDto(
            streak.StreakDays,
            streak.Status,
            streak.CompletedToday,
            streak.ResolvedTimezone,
            streak.LastCompletedAtUtc.HasValue
                ? DateTime.SpecifyKind(streak.LastCompletedAtUtc.Value, DateTimeKind.Utc)
                : null,
            weeklyActivity);
    }
}
