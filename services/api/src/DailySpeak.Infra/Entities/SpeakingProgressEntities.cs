using System.ComponentModel.DataAnnotations.Schema;

namespace DailySpeak.Infra.Entities;

[Table("UserLessonProgress")]
public class UserLessonProgressEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid LessonId { get; set; }
    public Guid? SelectedRoleId { get; set; }
    public DateTime? FirstCompletedAtUtc { get; set; }
    public DateTime? LastCompletedAtUtc { get; set; }
    public int CompletionCount { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public UserEntity User { get; set; } = null!;
    public SpeakingLessonEntity Lesson { get; set; } = null!;
    public SpeakingLessonRoleEntity? SelectedRole { get; set; }
}

[Table("LessonCompletionLogs")]
public class LessonCompletionLogEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid LessonId { get; set; }
    public Guid? SessionId { get; set; }
    public DateTime CompletedAtUtc { get; set; } = DateTime.UtcNow;

    public UserEntity User { get; set; } = null!;
    public SpeakingLessonEntity Lesson { get; set; } = null!;
    public ConversationSessionEntity? Session { get; set; }
}

[Table("UserRolePlayCompletions")]
public class UserRolePlayCompletionEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid LessonId { get; set; }
    public Guid RoleId { get; set; }
    public int RunCount { get; set; } = 1;
    public int LastCompletedTurnCount { get; set; }
    public int LastTotalTurnCount { get; set; }
    public int LastSkippedTurnCount { get; set; }
    public int? LastAvgMatchPercent { get; set; }
    public DateTime FirstCompletedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime LastCompletedAtUtc { get; set; } = DateTime.UtcNow;

    public UserEntity User { get; set; } = null!;
    public SpeakingLessonEntity Lesson { get; set; } = null!;
    public SpeakingLessonRoleEntity Role { get; set; } = null!;
}

[Table("ConversationSessions")]
public class ConversationSessionEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid LessonId { get; set; }
    public Guid ScenarioId { get; set; }
    public Guid RoleId { get; set; }
    public string NativeLanguageCode { get; set; } = "vi";
    public string Style { get; set; } = "coach";
    public string Status { get; set; } = "InProgress";
    public int LearnerTurnCount { get; set; }
    public bool GoalAchieved { get; set; }
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }

    public UserEntity User { get; set; } = null!;
    public SpeakingLessonEntity Lesson { get; set; } = null!;
    public SpeakingLessonScenarioEntity Scenario { get; set; } = null!;
    public SpeakingLessonRoleEntity Role { get; set; } = null!;
    public ICollection<ConversationMessageEntity> Messages { get; set; } = [];
}

[Table("ConversationMessages")]
public class ConversationMessageEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SessionId { get; set; }
    public string Sender { get; set; } = string.Empty;
    public int TurnNumber { get; set; }
    public string ContentTarget { get; set; } = string.Empty;
    public string? PhoneticText { get; set; }
    public string? ContentNative { get; set; }
    public string? SuggestedReplyTarget { get; set; }
    public bool GoalAchieved { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ConversationSessionEntity Session { get; set; } = null!;
}
