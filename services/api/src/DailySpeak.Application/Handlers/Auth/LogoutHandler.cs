using DailySpeak.Application.Commands.Auth;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Interfaces.Repository;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DailySpeak.Application.Handlers.Auth;

public class LogoutHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<LogoutHandler> _logger;

    public LogoutHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<LogoutHandler> logger)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _logger = logger;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var tokenHash = _jwtTokenGenerator.HashToken(request.RefreshToken);
            var stored = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);
            if (stored is not null && stored.UserId == request.UserId && stored.RevokedAtUtc is null)
            {
                await _refreshTokenRepository.RevokeAsync(stored.Id, DateTime.UtcNow, cancellationToken);
            }
        }

        _logger.LogInformation("AuthLogoutSucceeded {UserId}", request.UserId);
        return Unit.Value;
    }
}
