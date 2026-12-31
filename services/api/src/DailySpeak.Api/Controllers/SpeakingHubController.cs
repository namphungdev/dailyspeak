using DailySpeak.Application.Helpers;
using DailySpeak.Application.Queries.SpeakingHub;
using DailySpeak.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DailySpeak.Api.Controllers;

[Route("api/speaking")]
[ApiController]
public class SpeakingHubController : BaseApiController
{
    private readonly IMediator _mediator;

    public SpeakingHubController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpGet("topics")]
    public async Task<IActionResult> GetPublicTopics(
        [FromQuery] string? level,
        [FromQuery] string targetLang = "en",
        [FromQuery] string nativeLang = "vi",
        [FromQuery] SpeakingTrack track = SpeakingTrack.Lessons,
        CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(
            new GetPublicSpeakingTopicsQuery(level, targetLang, nativeLang, track),
            cancellationToken);

        return Ok(ResponseHelper.Success(response));
    }

    [AllowAnonymous]
    [HttpGet("topics/{topicSlug}")]
    public async Task<IActionResult> GetPublicTopicDetail(
        [FromRoute] string topicSlug,
        CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(
            new GetPublicSpeakingTopicDetailQuery(topicSlug),
            cancellationToken);

        return Ok(ResponseHelper.Success(response));
    }

    [HttpGet("me/topics")]
    public async Task<IActionResult> GetLearnerTopics(
        [FromQuery] string? level,
        [FromQuery] string targetLang = "en",
        [FromQuery] string nativeLang = "vi",
        [FromQuery] SpeakingTrack track = SpeakingTrack.Lessons,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var response = await _mediator.Send(
            new GetLearnerSpeakingTopicsQuery(userId, level, targetLang, nativeLang, track),
            cancellationToken);

        return Ok(ResponseHelper.Success(response));
    }

    [HttpGet("me/topics/{topicSlug}/roadmap")]
    public async Task<IActionResult> GetLearnerTopicRoadmap(
        [FromRoute] string topicSlug,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var response = await _mediator.Send(
            new GetLearnerTopicRoadmapQuery(userId, topicSlug),
            cancellationToken);

        return Ok(ResponseHelper.Success(response));
    }

    [HttpGet("me/streak")]
    public async Task<IActionResult> GetLearnerStreak(
        [FromQuery] string? timezone,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var response = await _mediator.Send(
            new GetLearnerStreakQuery(userId, timezone),
            cancellationToken);

        return Ok(ResponseHelper.Success(response));
    }
}
