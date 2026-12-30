using DailySpeak.Application.Commands.Auth;
using DailySpeak.Application.DTOs.Response.Auth;
using DailySpeak.Application.Settings;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DailySpeak.Application.Handlers.Auth;

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, AuthSessionDataDto>
{
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserService _userService;
    private readonly Jwt _jwt;
    private readonly ILogger<RefreshTokenHandler> _logger;

    public RefreshTokenHandler(
        IOptionsSnapshot<Jwt> jwt,
        IJwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenRepository refreshTokenRepository,
        IUserService userService,
        ILogger<RefreshTokenHandler> logger)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenRepository = refreshTokenRepository;
        _userService = userService;
        _jwt = jwt.Value;
        _logger = logger;
    }

    public async Task<AuthSessionDataDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.RefreshKey));

        ClaimsPrincipal principal;
        try
        {
            principal = handler.ValidateToken(request.RefreshToken, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidIssuer = _jwt.Issuer,
                ValidAudience = _jwt.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);
        }
        catch
        {
            _logger.LogWarning("AuthRefreshRejected");
            throw new TokenInvalidException();
        }

        var tokenType = principal.Claims.FirstOrDefault(c => c.Type == "token_type")?.Value;
        if (!string.Equals(tokenType, "refresh", StringComparison.Ordinal))
        {
            _logger.LogWarning("AuthRefreshRejected");
            throw new TokenInvalidException("Invalid token type.");
        }

        var userIdClaim = principal.Claims.FirstOrDefault(c =>
            c.Type == JwtRegisteredClaimNames.Sub || c.Type == ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("AuthRefreshRejected");
            throw new TokenInvalidException();
        }

        var tokenHash = _jwtTokenGenerator.HashToken(request.RefreshToken);
        var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);
        var nowUtc = DateTime.UtcNow;

        if (storedToken is null || storedToken.UserId != userId || !storedToken.IsActive(nowUtc))
        {
            _logger.LogWarning("AuthRefreshRejected");
            throw new TokenInvalidException();
        }

        var user = await _userService.GetByIdAsync(userId.ToString());
        if (user is null || user.id == Guid.Empty)
        {
            _logger.LogWarning("AuthRefreshRejected");
            throw new TokenInvalidException();
        }

        await _refreshTokenRepository.RevokeAsync(storedToken.Id, nowUtc, cancellationToken);
        _logger.LogInformation("AuthRefreshSucceeded {UserId}", user.id);

        return await AuthSessionHelper.IssueSessionAsync(
            user,
            _jwtTokenGenerator,
            _refreshTokenRepository,
            cancellationToken);
    }
}
