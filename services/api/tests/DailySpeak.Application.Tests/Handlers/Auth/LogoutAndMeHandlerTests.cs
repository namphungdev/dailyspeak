using DailySpeak.Application.Commands.Auth;
using DailySpeak.Application.Handlers.Auth;
using DailySpeak.Application.Queries.Auth;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace DailySpeak.Application.Tests.Handlers.Auth;

public class LogoutAndMeHandlerTests
{
    [Fact]
    public async Task LogoutHandler_ShouldRevokeToken_WhenOwnedByCurrentUser()
    {
        var userId = Guid.NewGuid();
        var repo = new Mock<IRefreshTokenRepository>();
        var jwt = new Mock<IJwtTokenGenerator>();
        var logger = new Mock<ILogger<LogoutHandler>>();
        var stored = new RefreshToken(Guid.NewGuid())
        {
            UserId = userId,
            TokenHash = "hash-1",
            ExpiresAtUtc = DateTime.UtcNow.AddDays(1)
        };

        jwt.Setup(x => x.HashToken("raw-token")).Returns("hash-1");
        repo.Setup(x => x.GetByTokenHashAsync("hash-1", It.IsAny<CancellationToken>())).ReturnsAsync(stored);

        var handler = new LogoutHandler(repo.Object, jwt.Object, logger.Object);
        await handler.Handle(new LogoutCommand(userId, "raw-token"), CancellationToken.None);

        repo.Verify(x => x.RevokeAsync(stored.Id, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LogoutHandler_ShouldNotRevokeToken_WhenOwnedByDifferentUser()
    {
        var currentUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var repo = new Mock<IRefreshTokenRepository>();
        var jwt = new Mock<IJwtTokenGenerator>();
        var logger = new Mock<ILogger<LogoutHandler>>();
        var stored = new RefreshToken(Guid.NewGuid())
        {
            UserId = otherUserId,
            TokenHash = "hash-1",
            ExpiresAtUtc = DateTime.UtcNow.AddDays(1)
        };

        jwt.Setup(x => x.HashToken("raw-token")).Returns("hash-1");
        repo.Setup(x => x.GetByTokenHashAsync("hash-1", It.IsAny<CancellationToken>())).ReturnsAsync(stored);

        var handler = new LogoutHandler(repo.Object, jwt.Object, logger.Object);
        await handler.Handle(new LogoutCommand(currentUserId, "raw-token"), CancellationToken.None);

        repo.Verify(x => x.RevokeAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetCurrentUserQueryHandler_ShouldReturnAuthUser_WhenUserExists()
    {
        var userId = Guid.NewGuid();
        var userService = new Mock<IUserService>();
        userService.Setup(x => x.GetByIdAsync(userId.ToString())).ReturnsAsync(new User
        {
            id = userId,
            email = "learner@dailyspeak.test",
            displayName = "learner",
            role = "USER",
            preferredTargetLanguageCode = "en",
            preferredNativeLanguageCode = "vi",
            createdAtUtc = DateTime.UtcNow
        });

        var handler = new GetCurrentUserQueryHandler(userService.Object);
        var result = await handler.Handle(new GetCurrentUserQuery(userId), CancellationToken.None);

        Assert.Equal(userId, result.Id);
        Assert.Equal("learner@dailyspeak.test", result.Email);
        Assert.Equal("LE", result.Initials);
        Assert.Equal(UserRole.USER, result.Role);
    }

    [Fact]
    public async Task GetCurrentUserQueryHandler_ShouldThrow401_WhenUserNotFound()
    {
        var userId = Guid.NewGuid();
        var userService = new Mock<IUserService>();
        userService.Setup(x => x.GetByIdAsync(userId.ToString())).ReturnsAsync((User)null!);

        var handler = new GetCurrentUserQueryHandler(userService.Object);
        var ex = await Assert.ThrowsAsync<TokenInvalidException>(() =>
            handler.Handle(new GetCurrentUserQuery(userId), CancellationToken.None));

        Assert.Equal(401, ex.ErrorCode);
    }
}
