using DailySpeak.Application.DTOs.Response.Auth;
using MediatR;

namespace DailySpeak.Application.Queries.Auth;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<AuthUserDto>;
