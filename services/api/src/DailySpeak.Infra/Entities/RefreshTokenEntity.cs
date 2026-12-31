using System.ComponentModel.DataAnnotations.Schema;

namespace DailySpeak.Infra.Entities;

[Table("RefreshTokens")]
public class RefreshTokenEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public UserEntity User { get; set; } = null!;
}
