using DailySpeak.Domain.Common;

namespace DailySpeak.Domain.Entities;

public class RefreshToken : AggregateRoot<Guid>
{
    public RefreshToken() : base(Guid.NewGuid()) { }
    public RefreshToken(Guid id) : base(id) { }

    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsActive(DateTime utcNow) =>
        RevokedAtUtc is null && ExpiresAtUtc > utcNow;
}
