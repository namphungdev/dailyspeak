using DailySpeak.Application.DTOs.Response.Auth;
using DailySpeak.Application.Queries.Auth;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Services;
using MediatR;

namespace DailySpeak.Application.Handlers.Auth;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, AuthUserDto>
{
    private readonly IUserService _userService;

    public GetCurrentUserQueryHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<AuthUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(request.UserId.ToString());
        if (user is null || user.id == Guid.Empty)
        {
            throw new TokenInvalidException();
        }

        return AuthSessionHelper.ToAuthUserDto(user);
    }
}
