using DailySpeak.Application.Commands.Auth;
using DailySpeak.Application.DTOs.Response.Auth;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Net;

namespace DailySpeak.Application.Handlers.Auth;

public class LoginHandler : IRequestHandler<LoginCommand, AuthSessionDataDto>
{
    private readonly IUserService _userService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ILogger<LoginHandler> _logger;

    public LoginHandler(
        IUserService userService,
        IJwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenRepository refreshTokenRepository,
        ILogger<LoginHandler> logger)
    {
        _userService = userService;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenRepository = refreshTokenRepository;
        _logger = logger;
    }

    public async Task<AuthSessionDataDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userService.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.passwordHash))
        {
            _logger.LogWarning("AuthLoginFailed");
            throw new DomainException("Invalid email or password.", (int)HttpStatusCode.Unauthorized);
        }

        _logger.LogInformation("AuthLoginSucceeded {UserId}", user.id);

        return await AuthSessionHelper.IssueSessionAsync(
            user,
            _jwtTokenGenerator,
            _refreshTokenRepository,
            cancellationToken);
    }
}
