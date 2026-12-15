using DailySpeak.Application.Commands.Auth;
using DailySpeak.Application.DTOs.Response.Auth;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net;

namespace DailySpeak.Application.Handlers.Auth
{
    public class LoginHandler: IRequestHandler<LoginCommand, LoginResponseDto>
    {
        private readonly IUserService _userService;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ILogger<LoginHandler> _logger;
        //private readonly ILoggerService _logger;

        public LoginHandler(IUserService userService, IJwtTokenGenerator jwtTokenGenerator, ILogger<LoginHandler> logger) { 
            _userService = userService;
            _jwtTokenGenerator = jwtTokenGenerator;
            _logger = logger;
        }

        public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation($"Login - {JsonConvert.SerializeObject(request)}");
                LoginResponseDto loginResponseDto = new LoginResponseDto();
                if (!string.IsNullOrEmpty(request.Username))
                {

                    User user = await _userService.GetByUserNameAsync(request.Username);
                    if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.passwordHash))
                    {
                        throw new UnauthorizedAccessException("Invalid credentials");
                    }

                    string jwt = _jwtTokenGenerator.GenerateToken(user);
                    string refreshJwt = _jwtTokenGenerator.GenerateRefreshToken(user);

                    loginResponseDto.AccessToken = jwt;
                    loginResponseDto.RefreshToken = refreshJwt;
                }

                return loginResponseDto;
            }
            catch (Exception ex) {
                throw new DomainException(ex.Message, (int)HttpStatusCode.BadRequest, ex);
            }
        }
    }
}
