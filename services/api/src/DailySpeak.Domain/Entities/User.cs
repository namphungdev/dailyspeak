using DailySpeak.Domain.Common;

namespace DailySpeak.Domain.Entities;

public class User : AggregateRoot<Guid>
{
    public User() : base(Guid.NewGuid()) { }

    public Guid id { get; set; } = Guid.NewGuid();
    public string userName { get; set; } = string.Empty;
    public string passwordHash { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string displayName { get; set; } = string.Empty;
    public string? avatarUrl { get; set; }
    public string role { get; set; } = "USER";
    public string preferredTargetLanguageCode { get; set; } = "en";
    public string preferredNativeLanguageCode { get; set; } = "vi";
    public DateTime createdAtUtc { get; set; } = DateTime.UtcNow;

    public string GetInitials()
    {
        var source = !string.IsNullOrWhiteSpace(displayName) ? displayName : userName;
        if (string.IsNullOrWhiteSpace(source))
        {
            return "U";
        }

        var parts = source
            .Split([' ', '.', '_', '-'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length >= 2)
        {
            return string.Concat(char.ToUpperInvariant(parts[0][0]), char.ToUpperInvariant(parts[1][0]));
        }

        var clean = parts.Length == 1 ? parts[0] : source.Trim();
        return clean.Length >= 2
            ? clean[..2].ToUpperInvariant()
            : char.ToUpperInvariant(clean[0]).ToString();
    }

    public static string DeriveDisplayNameFromEmail(string normalizedEmail)
    {
        var atIndex = normalizedEmail.IndexOf('@');
        var localPart = atIndex > 0 ? normalizedEmail[..atIndex] : normalizedEmail;
        return string.IsNullOrWhiteSpace(localPart) ? "learner" : localPart;
    }
}
