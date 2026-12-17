using DailySpeak.Application.DTOs.Response.Users;
using DailySpeak.Application.Queries.Users;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Services;
using MediatR;
using System.Net;

namespace DailySpeak.Application.Handlers.Users
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserResponseDto>
    {
        private readonly IUserService _userService;

        public GetUserQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<UserResponseDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            try
            {
                User user = await this._userService.GetByIdAsync(request.UserId);
                UserResponseDto response = new UserResponseDto();
                if (user != null)
                {
                    response.id = user.id;
                    response.userName = user.userName;
                    response.password = user.passwordHash;
                }

                return response;
            }
            catch (Exception ex) {
                throw new DomainException(ex.Message, (int)HttpStatusCode.BadRequest, ex);
            }
        }
    }
}
