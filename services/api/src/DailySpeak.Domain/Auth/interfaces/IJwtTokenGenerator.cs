using DailySpeak.Domain.Entities;

namespace DailySpeak.Domain.Auth.interfaces;

public sealed record JwtTokenResult(string Token, DateTime ExpiresAtUtc);

public interface IJwtTokenGenerator
{
    JwtTokenResult GenerateAccessToken(User user);
    JwtTokenResult GenerateRefreshTokenWithExpiry(User user);
    string HashToken(string rawToken);
    string GenerateToken(User user);
    string GenerateRefreshToken(User user);
}
