using DailySpeak.Application.Commands.Auth;
using DailySpeak.Application.DTOs.Request;
using DailySpeak.Application.DTOs.Request.Auth;
using DailySpeak.Application.Helpers;
using DailySpeak.Application.Queries.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DailySpeak.Api.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : BaseApiController
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] BaseRequest<RegisterDto> requestModel,
        CancellationToken cancellationToken)
    {
        InjectMetaIfMissing(requestModel);

        var response = await _mediator.Send(
            new RegisterCommand(
                requestModel.Payload.Email,
                requestModel.Payload.Password,
                requestModel.Payload.ConfirmPassword),
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            ResponseHelper.Success(response, StatusCodes.Status201Created));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] BaseRequest<LoginDto> requestModel,
        CancellationToken cancellationToken)
    {
        InjectMetaIfMissing(requestModel);

        var response = await _mediator.Send(
            new LoginCommand(
                requestModel.Payload.Email,
                requestModel.Payload.Password),
            cancellationToken);

        return Ok(ResponseHelper.Success(response));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        [FromBody] BaseRequest<RefreshTokenDto> requestModel,
        CancellationToken cancellationToken)
    {
        InjectMetaIfMissing(requestModel);

        var response = await _mediator.Send(
            new RefreshTokenCommand(requestModel.Payload.RefreshToken),
            cancellationToken);

        return Ok(ResponseHelper.Success(response));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromBody] BaseRequest<LogoutDto>? requestModel,
        CancellationToken cancellationToken)
    {
        if (requestModel is not null)
        {
            InjectMetaIfMissing(requestModel);
        }

        var userId = GetCurrentUserId();
        await _mediator.Send(
            new LogoutCommand(userId, requestModel?.Payload?.RefreshToken),
            cancellationToken);

        return Ok(ResponseHelper.Success<object?>(null));
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var response = await _mediator.Send(new GetCurrentUserQuery(userId), cancellationToken);
        return Ok(ResponseHelper.Success(response));
    }
}
