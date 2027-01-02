namespace DailySpeak.Domain.Entities;

public enum UserRole
{
    USER,
    ADMIN
}

public enum SpeakingTrack
{
    Lessons
}

public enum LessonProgressStatus
{
    Completed,
    Current,
    Locked
}

public enum StreakStatus
{
    Zero,
    PendingToday,
    CompletedToday
}

public sealed record SpeakingLessonSummaryModel(
    Guid Id,
    string Slug,
    string TitleTarget,
    string TitleNative,
    string DescriptionTarget,
    string DescriptionNative,
    string CategoryTag,
    int SortOrder,
    int EstimatedMinutes);

public sealed record SpeakingTopicSummaryModel(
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

public sealed record SpeakingTopicDetailModel(
    SpeakingTopicSummaryModel Topic,
    IReadOnlyList<SpeakingLessonSummaryModel> Lessons);

public sealed record LearnerTopicSummaryModel(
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

public sealed record LearnerRoadmapLessonModel(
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

public sealed record LearnerTopicRoadmapModel(
    LearnerTopicSummaryModel Topic,
    IReadOnlyList<LearnerRoadmapLessonModel> Lessons,
    bool IsTopicCompleted);

public sealed record WeeklyStreakDayModel(
    int DayOfWeek,
    DateOnly LocalDate,
    bool IsToday,
    bool HasCompleted);

public sealed record LearnerStreakSummaryModel(
    int StreakDays,
    StreakStatus Status,
    bool CompletedToday,
    string ResolvedTimezone,
    DateTime? LastCompletedAtUtc,
    IReadOnlyList<WeeklyStreakDayModel> WeeklyActivity);
