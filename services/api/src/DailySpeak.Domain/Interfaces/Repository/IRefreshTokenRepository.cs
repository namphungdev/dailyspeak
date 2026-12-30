using DailySpeak.Domain.Entities;

namespace DailySpeak.Domain.Interfaces.Repository;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task RevokeAsync(Guid tokenId, DateTime revokedAtUtc, CancellationToken cancellationToken = default);
    Task RevokeAllForUserAsync(Guid userId, DateTime revokedAtUtc, CancellationToken cancellationToken = default);
}
