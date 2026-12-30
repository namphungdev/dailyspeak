using DailySpeak.Domain.Entities;

namespace DailySpeak.Application.DTOs.Response.Auth;

public sealed record AuthUserDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Initials,
    string? AvatarUrl,
    UserRole Role,
    string PreferredTargetLanguageCode,
    string PreferredNativeLanguageCode,
    DateTime CreatedAtUtc);

public sealed record AuthSessionDataDto(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAtUtc,
    AuthUserDto User);
