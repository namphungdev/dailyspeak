using DailySpeak.Application.DTOs.Response.Auth;
using MediatR;

namespace DailySpeak.Application.Commands.Auth;

public record LoginCommand(string Email, string Password) : IRequest<AuthSessionDataDto>;
