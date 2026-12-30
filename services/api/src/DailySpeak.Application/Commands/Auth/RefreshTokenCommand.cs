using DailySpeak.Application.DTOs.Response.Auth;
using MediatR;

namespace DailySpeak.Application.Commands.Auth;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthSessionDataDto>;

public record LogoutCommand(Guid UserId, string? RefreshToken) : IRequest<Unit>;
