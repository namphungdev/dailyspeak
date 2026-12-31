using DailySpeak.Application.DTOs.Response.Auth;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Interfaces.Repository;

namespace DailySpeak.Application.Handlers.Auth;

internal static class AuthSessionHelper
{
    public static AuthUserDto ToAuthUserDto(User user)
    {
        var parsedRole = Enum.TryParse<UserRole>(user.role, true, out var role)
            ? role
            : UserRole.USER;

        return new AuthUserDto(
            Id: user.id,
            Email: user.email,
            DisplayName: user.displayName,
            Initials: user.GetInitials(),
            AvatarUrl: user.avatarUrl,
            Role: parsedRole,
            PreferredTargetLanguageCode: user.preferredTargetLanguageCode,
            PreferredNativeLanguageCode: user.preferredNativeLanguageCode,
            CreatedAtUtc: DateTime.SpecifyKind(user.createdAtUtc, DateTimeKind.Utc));
    }

    public static async Task<AuthSessionDataDto> IssueSessionAsync(
        User user,
        IJwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenRepository refreshTokenRepository,
        CancellationToken cancellationToken)
    {
        var access = jwtTokenGenerator.GenerateAccessToken(user);
        var refresh = jwtTokenGenerator.GenerateRefreshTokenWithExpiry(user);

        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.id,
            TokenHash = jwtTokenGenerator.HashToken(refresh.Token),
            ExpiresAtUtc = refresh.ExpiresAtUtc,
            CreatedAtUtc = DateTime.UtcNow
        };

        await refreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);

        return new AuthSessionDataDto(
            AccessToken: access.Token,
            RefreshToken: refresh.Token,
            ExpiresAtUtc: access.ExpiresAtUtc,
            User: ToAuthUserDto(user));
    }
}
