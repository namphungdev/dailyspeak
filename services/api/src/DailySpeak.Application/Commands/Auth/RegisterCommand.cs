using DailySpeak.Application.DTOs.Response.Auth;
using MediatR;

namespace DailySpeak.Application.Commands.Auth;

public record RegisterCommand(string Email, string Password, string ConfirmPassword) : IRequest<AuthSessionDataDto>;
