using DailySpeak.Application.Commands.Auth;
using DailySpeak.Application.Handlers.Auth;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace DailySpeak.Application.Tests.Handlers.Auth;

public class LoginHandlerTests
{
    private readonly Mock<IUserService> _mockUserService = new();
    private readonly Mock<IJwtTokenGenerator> _mockJwtTokenGenerator = new();
    private readonly Mock<IRefreshTokenRepository> _mockRefreshRepo = new();
    private readonly Mock<ILogger<LoginHandler>> _mockLogger = new();
    private readonly LoginHandler _handler;

    public LoginHandlerTests()
    {
        _handler = new LoginHandler(
            _mockUserService.Object,
            _mockJwtTokenGenerator.Object,
            _mockRefreshRepo.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsSession()
    {
        var command = new LoginCommand("Test@Example.com", "Password123!");
        var user = new User
        {
            id = Guid.NewGuid(),
            email = "test@example.com",
            displayName = "test",
            userName = "test",
            passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            role = "USER"
        };
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _mockUserService
            .Setup(x => x.GetByEmailAsync("test@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _mockJwtTokenGenerator.Setup(x => x.GenerateAccessToken(user))
            .Returns(new JwtTokenResult("access_token", expiresAt));
        _mockJwtTokenGenerator.Setup(x => x.GenerateRefreshTokenWithExpiry(user))
            .Returns(new JwtTokenResult("refresh_token", expiresAt.AddDays(7)));
        _mockJwtTokenGenerator.Setup(x => x.HashToken("refresh_token"))
            .Returns("hashed_refresh");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal("access_token", result.AccessToken);
        Assert.Equal("refresh_token", result.RefreshToken);
        Assert.Equal("test@example.com", result.User.Email);
        Assert.Equal("TE", result.User.Initials);
        Assert.Equal(expiresAt, result.ExpiresAtUtc);
        _mockRefreshRepo.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidPassword_Throws401DomainException()
    {
        var command = new LoginCommand("test@example.com", "WrongPass!");
        var user = new User
        {
            email = "test@example.com",
            passwordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPass!")
        };

        _mockUserService
            .Setup(x => x.GetByEmailAsync("test@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var ex = await Assert.ThrowsAsync<DomainException>(() => _handler.Handle(command, CancellationToken.None));
        Assert.Equal(401, ex.ErrorCode);
    }

    [Fact]
    public async Task Handle_UnknownEmail_Throws401DomainException()
    {
        var command = new LoginCommand("missing@example.com", "AnyPass!");
        _mockUserService
            .Setup(x => x.GetByEmailAsync("missing@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var ex = await Assert.ThrowsAsync<DomainException>(() => _handler.Handle(command, CancellationToken.None));
        Assert.Equal(401, ex.ErrorCode);
        Assert.Equal("Invalid email or password.", ex.Message);
    }
}
