using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace DailySpeak.Infra.Repositories;

public class SpeakingHubRepository : ISpeakingHubRepository
{
    private readonly ApplicationDbContext _context;

    public SpeakingHubRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SpeakingTopicDetailModel>> GetPublishedTopicsWithLessonsAsync(
        string targetLanguageCode,
        string nativeLanguageCode,
        SpeakingTrack track,
        string? proficiencyLevel,
        CancellationToken cancellationToken = default)
    {
        var trackName = track.ToString();
        var query = _context.SpeakingTopics
            .AsNoTracking()
            .Where(t => t.IsPublished
                && t.TargetLanguageCode == targetLanguageCode
                && t.NativeLanguageCode == nativeLanguageCode
                && t.Track == trackName);

        if (!string.IsNullOrWhiteSpace(proficiencyLevel))
        {
            var level = proficiencyLevel.Trim();
            query = query.Where(t => t.ProficiencyLevel == level);
        }

        var rows = await query
            .OrderBy(t => t.SortOrder)
            .Select(t => new
            {
                t.Id,
                t.Slug,
                t.TargetLanguageCode,
                t.NativeLanguageCode,
                t.SpeechLocale,
                t.TitleTarget,
                t.TitleNative,
                t.DescriptionTarget,
                t.DescriptionNative,
                t.ProficiencyLevel,
                t.SortOrder,
                Lessons = t.Lessons
                    .Where(l => l.IsPublished)
                    .OrderBy(l => l.SortOrder)
                    .Select(l => new SpeakingLessonSummaryModel(
                        l.Id,
                        l.LessonSlug,
                        l.TitleTarget,
                        l.TitleNative,
                        l.DescriptionTarget,
                        l.DescriptionNative,
                        l.CategoryTag,
                        l.SortOrder,
                        l.EstimatedMinutes))
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(r => new SpeakingTopicDetailModel(
                new SpeakingTopicSummaryModel(
                    r.Id,
                    r.Slug,
                    r.TargetLanguageCode,
                    r.NativeLanguageCode,
                    r.SpeechLocale,
                    r.TitleTarget,
                    r.TitleNative,
                    r.DescriptionTarget,
                    r.DescriptionNative,
                    r.ProficiencyLevel,
                    track,
                    r.SortOrder,
                    r.Lessons.Count),
                r.Lessons))
            .ToList();
    }

    public async Task<SpeakingTopicDetailModel?> GetPublishedTopicBySlugAsync(
        string topicSlug,
        CancellationToken cancellationToken = default)
    {
        var row = await _context.SpeakingTopics
            .AsNoTracking()
            .Where(t => t.IsPublished && t.Slug == topicSlug)
            .Select(t => new
            {
                t.Id,
                t.Slug,
                t.TargetLanguageCode,
                t.NativeLanguageCode,
                t.SpeechLocale,
                t.TitleTarget,
                t.TitleNative,
                t.DescriptionTarget,
                t.DescriptionNative,
                t.ProficiencyLevel,
                t.Track,
                t.SortOrder,
                Lessons = t.Lessons
                    .Where(l => l.IsPublished)
                    .OrderBy(l => l.SortOrder)
                    .Select(l => new SpeakingLessonSummaryModel(
                        l.Id,
                        l.LessonSlug,
                        l.TitleTarget,
                        l.TitleNative,
                        l.DescriptionTarget,
                        l.DescriptionNative,
                        l.CategoryTag,
                        l.SortOrder,
                        l.EstimatedMinutes))
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null)
        {
            return null;
        }

        var parsedTrack = Enum.TryParse<SpeakingTrack>(row.Track, out var track)
            ? track
            : SpeakingTrack.Lessons;

        return new SpeakingTopicDetailModel(
            new SpeakingTopicSummaryModel(
                row.Id,
                row.Slug,
                row.TargetLanguageCode,
                row.NativeLanguageCode,
                row.SpeechLocale,
                row.TitleTarget,
                row.TitleNative,
                row.DescriptionTarget,
                row.DescriptionNative,
                row.ProficiencyLevel,
                parsedTrack,
                row.SortOrder,
                row.Lessons.Count),
            row.Lessons);
    }

    public async Task<IReadOnlyDictionary<Guid, DateTime>> GetUserCompletedLessonsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var completed = await _context.UserLessonProgress
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.FirstCompletedAtUtc != null)
            .Select(p => new { p.LessonId, CompletedAtUtc = p.FirstCompletedAtUtc!.Value })
            .ToListAsync(cancellationToken);

        return completed.ToDictionary(x => x.LessonId, x => x.CompletedAtUtc);
    }

    public async Task<IReadOnlyList<DateTime>> GetUserCompletionTimestampsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.LessonCompletionLogs
            .AsNoTracking()
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CompletedAtUtc)
            .Select(l => l.CompletedAtUtc)
            .ToListAsync(cancellationToken);
    }
}
