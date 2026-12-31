using DailySpeak.Application.Commands.Auth;
using DailySpeak.Application.DTOs.Response.Auth;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Net;

namespace DailySpeak.Application.Handlers.Auth;

public class RegisterHandler : IRequestHandler<RegisterCommand, AuthSessionDataDto>
{
    private readonly IUserService _userService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ILogger<RegisterHandler> _logger;

    public RegisterHandler(
        IUserService userService,
        IJwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenRepository refreshTokenRepository,
        ILogger<RegisterHandler> logger)
    {
        _userService = userService;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenRepository = refreshTokenRepository;
        _logger = logger;
    }

    public async Task<AuthSessionDataDto> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var existingUser = await _userService.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingUser is not null)
        {
            _logger.LogWarning("AuthRegisterDuplicateEmail");
            throw new DomainException("An account with this email already exists.", (int)HttpStatusCode.Conflict);
        }

        var displayName = User.DeriveDisplayNameFromEmail(normalizedEmail);
        var nowUtc = DateTime.UtcNow;

        var user = new User
        {
            id = Guid.NewGuid(),
            userName = displayName,
            email = normalizedEmail,
            displayName = displayName,
            passwordHash = BCrypt.Net.BCrypt.HashPassword(command.Password),
            role = UserRole.USER.ToString(),
            preferredTargetLanguageCode = "en",
            preferredNativeLanguageCode = "vi",
            createdAtUtc = nowUtc
        };

        var createdUser = await _userService.AddAsync(user);
        _logger.LogInformation("AuthRegisterSucceeded {UserId}", createdUser.id);

        return await AuthSessionHelper.IssueSessionAsync(
            createdUser,
            _jwtTokenGenerator,
            _refreshTokenRepository,
            cancellationToken);
    }
}
