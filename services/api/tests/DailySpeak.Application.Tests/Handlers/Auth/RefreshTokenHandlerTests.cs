using DailySpeak.Application.Commands.Auth;
using DailySpeak.Application.Handlers.Auth;
using DailySpeak.Application.Settings;
using DailySpeak.Domain.Auth.interfaces;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Exceptions;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DailySpeak.Application.Tests.Handlers.Auth;

public class RefreshTokenHandlerTests
{
    private readonly Mock<IOptionsSnapshot<Jwt>> _mockJwtOptions = new();
    private readonly Mock<IJwtTokenGenerator> _mockJwtTokenGenerator = new();
    private readonly Mock<IRefreshTokenRepository> _mockRefreshRepo = new();
    private readonly Mock<IUserService> _mockUserService = new();
    private readonly Mock<ILogger<RefreshTokenHandler>> _mockLogger = new();
    private readonly RefreshTokenHandler _handler;

    public RefreshTokenHandlerTests()
    {
        const string testKey = "unit-test-signing-material-32-chars!";
        var jwtSettings = new Jwt
        {
            RefreshKey = testKey,
            Issuer = "TestIssuer",
            Audience = "TestAudience"
        };

        _mockJwtOptions.Setup(o => o.Value).Returns(jwtSettings);

        _handler = new RefreshTokenHandler(
            _mockJwtOptions.Object,
            _mockJwtTokenGenerator.Object,
            _mockRefreshRepo.Object,
            _mockUserService.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ShouldRotateTokens_WhenRefreshTokenIsActiveInStore()
    {
        var userId = Guid.NewGuid();
        var rawToken = CreateRefreshJwt(userId);
        var user = new User { id = userId, email = "learner@dailyspeak.test", displayName = "learner" };
        var stored = new RefreshToken(Guid.NewGuid())
        {
            UserId = userId,
            TokenHash = "hash-old",
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            RevokedAtUtc = null
        };
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _mockJwtTokenGenerator.Setup(g => g.HashToken(rawToken)).Returns("hash-old");
        _mockJwtTokenGenerator.Setup(g => g.HashToken("new-refresh-token")).Returns("hash-new");
        _mockRefreshRepo.Setup(r => r.GetByTokenHashAsync("hash-old", It.IsAny<CancellationToken>())).ReturnsAsync(stored);
        _mockUserService.Setup(u => u.GetByIdAsync(userId.ToString())).ReturnsAsync(user);
        _mockJwtTokenGenerator.Setup(g => g.GenerateAccessToken(user)).Returns(new JwtTokenResult("new-access-token", expiresAt));
        _mockJwtTokenGenerator.Setup(g => g.GenerateRefreshTokenWithExpiry(user)).Returns(new JwtTokenResult("new-refresh-token", expiresAt.AddDays(7)));

        var result = await _handler.Handle(new RefreshTokenCommand(rawToken), CancellationToken.None);

        Assert.Equal("new-access-token", result.AccessToken);
        Assert.Equal("new-refresh-token", result.RefreshToken);
        _mockRefreshRepo.Verify(r => r.RevokeAsync(stored.Id, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockRefreshRepo.Verify(r => r.AddAsync(It.Is<RefreshToken>(t => t.TokenHash == "hash-new"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow401_WhenRefreshTokenWasAlreadyRevoked()
    {
        var userId = Guid.NewGuid();
        var rawToken = CreateRefreshJwt(userId);
        var stored = new RefreshToken(Guid.NewGuid())
        {
            UserId = userId,
            TokenHash = "hash-revoked",
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            RevokedAtUtc = DateTime.UtcNow.AddMinutes(-1)
        };

        _mockJwtTokenGenerator.Setup(g => g.HashToken(rawToken)).Returns("hash-revoked");
        _mockRefreshRepo.Setup(r => r.GetByTokenHashAsync("hash-revoked", It.IsAny<CancellationToken>())).ReturnsAsync(stored);

        var ex = await Assert.ThrowsAsync<TokenInvalidException>(() =>
            _handler.Handle(new RefreshTokenCommand(rawToken), CancellationToken.None));
        Assert.Equal(401, ex.ErrorCode);
    }

    private static string CreateRefreshJwt(Guid userId)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim("token_type", "refresh")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("unit-test-signing-material-32-chars!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "TestIssuer",
            audience: "TestAudience",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
