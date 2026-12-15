using DailySpeak.Application.Commands.Users;
using DailySpeak.Application.DTOs.Response.Users;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Services;
using MediatR;
using System.Net;

namespace DailySpeak.Application.Handlers.Users
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserResponseDto>
    {
        public readonly IUserService _userService;

        public CreateUserCommandHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<UserResponseDto> Handle(CreateUserCommand command, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(command.userName) || string.IsNullOrEmpty(command.password))
                {
                    throw new InvalidUserInputException("Username and password are required.");
                }

                User user = new()
                {
                    userName = command.userName,
                    passwordHash = BCrypt.Net.BCrypt.HashPassword(command.password)
                };

                User? result = await _userService.AddAsync(user);

                UserResponseDto response = new UserResponseDto();

                if (result != null)
                {
                    response.id = result.id;
                    response.userName = result.userName;
                    response.password = result.passwordHash;
                }


                return response;
            }
            catch (Exception ex) { 
                throw new DomainException(ex.Message, (int)HttpStatusCode.InternalServerError, ex);
            }
        }
    }
}
