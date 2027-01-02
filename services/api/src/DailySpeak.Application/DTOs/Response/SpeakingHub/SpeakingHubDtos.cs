using DailySpeak.Domain.Entities;

namespace DailySpeak.Application.DTOs.Response.SpeakingHub;

public sealed record PublicTopicSummaryDto(
    Guid Id,
    string Slug,
    string TargetLanguageCode,
    string NativeLanguageCode,
    string SpeechLocale,
    string TitleTarget,
    string TitleNative,
    string DescriptionTarget,
    string DescriptionNative,
    string ProficiencyLevel,
    SpeakingTrack Track,
    int SortOrder,
    int TotalLessons);

public sealed record PublicLessonSummaryDto(
    Guid Id,
    string Slug,
    string TitleTarget,
    string TitleNative,
    string DescriptionTarget,
    string DescriptionNative,
    string CategoryTag,
    int SortOrder,
    int EstimatedMinutes);

public sealed record PublicTopicDetailDto(
    PublicTopicSummaryDto Topic,
    IReadOnlyList<PublicLessonSummaryDto> Lessons);

public sealed record LearnerTopicSummaryDto(
    Guid Id,
    string Slug,
    string TargetLanguageCode,
    string NativeLanguageCode,
    string SpeechLocale,
    string TitleTarget,
    string TitleNative,
    string DescriptionTarget,
    string DescriptionNative,
    string ProficiencyLevel,
    SpeakingTrack Track,
    int SortOrder,
    int TotalLessons,
    int CompletedLessons,
    string? CurrentLessonSlug,
    bool IsTopicCompleted);

public sealed record LearnerRoadmapLessonDto(
    Guid Id,
    string Slug,
    string TitleTarget,
    string TitleNative,
    string DescriptionTarget,
    string DescriptionNative,
    string CategoryTag,
    int SortOrder,
    int EstimatedMinutes,
    LessonProgressStatus Status,
    DateTime? CompletedAtUtc);

public sealed record LearnerTopicRoadmapDto(
    LearnerTopicSummaryDto Topic,
    IReadOnlyList<LearnerRoadmapLessonDto> Lessons,
    bool IsTopicCompleted);

public sealed record WeeklyStreakDayDto(
    int DayOfWeek,
    string LocalDate,
    bool IsToday,
    bool HasCompleted);

public sealed record LearnerStreakSummaryDto(
    int StreakDays,
    StreakStatus Status,
    bool CompletedToday,
    string ResolvedTimezone,
    DateTime? LastCompletedAtUtc,
    IReadOnlyList<WeeklyStreakDayDto> WeeklyActivity);
