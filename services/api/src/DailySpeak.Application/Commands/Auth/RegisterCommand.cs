using DailySpeak.Application.DTOs.Response.Auth;
using MediatR;

namespace DailySpeak.Application.Commands.Auth
{
    public class RegisterCommand: IRequest<RegisterResponseDto>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
