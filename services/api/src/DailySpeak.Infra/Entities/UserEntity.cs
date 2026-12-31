using System.ComponentModel.DataAnnotations.Schema;

namespace DailySpeak.Infra.Entities;

[Table("Users")]
public class UserEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string Role { get; set; } = "USER";
    public string PreferredTargetLanguageCode { get; set; } = "en";
    public string PreferredNativeLanguageCode { get; set; } = "vi";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<RefreshTokenEntity> RefreshTokens { get; set; } = [];
    public ICollection<UserLessonProgressEntity> LessonProgresses { get; set; } = [];
    public ICollection<LessonCompletionLogEntity> LessonCompletionLogs { get; set; } = [];
    public ICollection<UserRolePlayCompletionEntity> RolePlayCompletions { get; set; } = [];
    public ICollection<ConversationSessionEntity> ConversationSessions { get; set; } = [];
}
