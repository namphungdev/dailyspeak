using DailySpeak.Application.Handlers.SpeakingHub;
using DailySpeak.Application.Queries.SpeakingHub;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace DailySpeak.Application.Tests.Handlers.SpeakingHub;

public class SpeakingHubHandlersTests
{
    private readonly Mock<ISpeakingHubRepository> _repoMock = new();
    private readonly SpeakingHubService _service = new();

    [Fact]
    public async Task GetPublicSpeakingTopicsHandler_ShouldReturnTopics()
    {
        var detail = CreateDetail("daily-conversations", Guid.NewGuid());
        _repoMock.Setup(r => r.GetPublishedTopicsWithLessonsAsync("en", "vi", SpeakingTrack.Lessons, "A1", It.IsAny<CancellationToken>()))
            .ReturnsAsync([detail]);

        var handler = new GetPublicSpeakingTopicsHandler(_repoMock.Object);
        var result = await handler.Handle(new GetPublicSpeakingTopicsQuery("A1"), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("daily-conversations", result[0].Slug);
    }

    [Fact]
    public async Task GetPublicSpeakingTopicDetailHandler_ShouldThrow404_WhenTopicNotFound()
    {
        _repoMock.Setup(r => r.GetPublishedTopicBySlugAsync("missing-slug", It.IsAny<CancellationToken>()))
            .ReturnsAsync((SpeakingTopicDetailModel?)null);

        var handler = new GetPublicSpeakingTopicDetailHandler(
            _repoMock.Object,
            new Mock<ILogger<GetPublicSpeakingTopicDetailHandler>>().Object);

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            handler.Handle(new GetPublicSpeakingTopicDetailQuery("missing-slug"), CancellationToken.None));

        Assert.Equal(404, ex.ErrorCode);
    }

    [Fact]
    public async Task GetLearnerTopicRoadmapHandler_ShouldReturnRoadmap_WhenTopicExists()
    {
        var userId = Guid.NewGuid();
        var lessonId = Guid.NewGuid();
        var detail = CreateDetail("daily-conversations", lessonId);

        _repoMock.Setup(r => r.GetPublishedTopicBySlugAsync("daily-conversations", It.IsAny<CancellationToken>()))
            .ReturnsAsync(detail);
        _repoMock.Setup(r => r.GetUserCompletedLessonsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, DateTime>());

        var handler = new GetLearnerTopicRoadmapHandler(
            _repoMock.Object,
            _service,
            new Mock<ILogger<GetLearnerTopicRoadmapHandler>>().Object);

        var result = await handler.Handle(new GetLearnerTopicRoadmapQuery(userId, "daily-conversations"), CancellationToken.None);

        Assert.Single(result.Lessons);
        Assert.Equal(LessonProgressStatus.Current, result.Lessons[0].Status);
    }

    [Fact]
    public async Task GetLearnerStreakHandler_ShouldReturnComputedStreak()
    {
        var userId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetUserCompletionTimestampsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([DateTime.UtcNow]);

        var handler = new GetLearnerStreakHandler(_repoMock.Object, _service);
        var result = await handler.Handle(new GetLearnerStreakQuery(userId, "Asia/Ho_Chi_Minh"), CancellationToken.None);

        Assert.Equal(1, result.StreakDays);
        Assert.Equal(StreakStatus.CompletedToday, result.Status);
        Assert.Equal("Asia/Ho_Chi_Minh", result.ResolvedTimezone);
    }

    private static SpeakingTopicDetailModel CreateDetail(string slug, Guid lessonId) =>
        new(
            new SpeakingTopicSummaryModel(
                Guid.NewGuid(), slug, "en", "vi", "en-US",
                "Daily Conversations", "Giao tiếp hàng ngày",
                "Desc", "Mô tả", "A1", SpeakingTrack.Lessons, 1, 1),
            [
                new SpeakingLessonSummaryModel(
                    lessonId, "lesson-1", "Greetings", "Chào hỏi",
                    "Desc", "Mô tả", "Everyday", 1, 8)
            ]);
}
