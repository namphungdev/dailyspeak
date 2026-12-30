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

public class RegisterHandlerTests
{
    private readonly Mock<IUserService> _userServiceMock = new();
    private readonly Mock<IJwtTokenGenerator> _jwtMock = new();
    private readonly Mock<IRefreshTokenRepository> _refreshRepoMock = new();
    private readonly Mock<ILogger<RegisterHandler>> _loggerMock = new();
    private readonly RegisterHandler _handler;

    public RegisterHandlerTests()
    {
        _handler = new RegisterHandler(
            _userServiceMock.Object,
            _jwtMock.Object,
            _refreshRepoMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateUserAndIssueSession_WhenEmailIsUnique()
    {
        var command = new RegisterCommand("NewUser@Example.com", "Password123!", "Password123!");
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _userServiceMock
            .Setup(s => s.GetByEmailAsync("newuser@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _userServiceMock
            .Setup(s => s.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);

        _jwtMock.Setup(j => j.GenerateAccessToken(It.IsAny<User>()))
            .Returns(new JwtTokenResult("access-123", expiresAt));
        _jwtMock.Setup(j => j.GenerateRefreshTokenWithExpiry(It.IsAny<User>()))
            .Returns(new JwtTokenResult("refresh-456", expiresAt.AddDays(7)));
        _jwtMock.Setup(j => j.HashToken("refresh-456"))
            .Returns("hashed-refresh");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal("access-123", result.AccessToken);
        Assert.Equal("refresh-456", result.RefreshToken);
        Assert.Equal("newuser@example.com", result.User.Email);
        Assert.Equal("newuser", result.User.DisplayName);
        Assert.Equal("NE", result.User.Initials);
        Assert.Equal(UserRole.USER, result.User.Role);
        Assert.Equal("en", result.User.PreferredTargetLanguageCode);
        Assert.Equal("vi", result.User.PreferredNativeLanguageCode);
        _refreshRepoMock.Verify(r => r.AddAsync(It.Is<RefreshToken>(t => t.TokenHash == "hashed-refresh"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow409Conflict_WhenEmailAlreadyExists()
    {
        var command = new RegisterCommand("learner@dailyspeak.test", "Password123!", "Password123!");
        _userServiceMock
            .Setup(s => s.GetByEmailAsync("learner@dailyspeak.test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { email = "learner@dailyspeak.test" });

        var ex = await Assert.ThrowsAsync<DomainException>(() => _handler.Handle(command, CancellationToken.None));
        Assert.Equal(409, ex.ErrorCode);
    }
}
