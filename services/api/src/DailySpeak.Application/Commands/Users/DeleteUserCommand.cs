using MediatR;

namespace DailySpeak.Application.Commands.Users
{
    public record DeleteUserCommand(Guid UserId) : IRequest<bool>;
}
