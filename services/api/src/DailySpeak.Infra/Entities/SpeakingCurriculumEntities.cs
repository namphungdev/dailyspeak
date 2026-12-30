using System.ComponentModel.DataAnnotations.Schema;

namespace DailySpeak.Infra.Entities;

[Table("SpeakingTopics")]
public class SpeakingTopicEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Slug { get; set; } = string.Empty;
    public string TargetLanguageCode { get; set; } = "en";
    public string NativeLanguageCode { get; set; } = "vi";
    public string SpeechLocale { get; set; } = "en-US";
    public string TitleTarget { get; set; } = string.Empty;
    public string TitleNative { get; set; } = string.Empty;
    public string DescriptionTarget { get; set; } = string.Empty;
    public string DescriptionNative { get; set; } = string.Empty;
    public string ProficiencyLevel { get; set; } = "A1";
    public string Track { get; set; } = "Lessons";
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;

    public ICollection<SpeakingLessonEntity> Lessons { get; set; } = [];
}

[Table("SpeakingLessons")]
public class SpeakingLessonEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TopicId { get; set; }
    public string LessonSlug { get; set; } = string.Empty;
    public string TitleTarget { get; set; } = string.Empty;
    public string TitleNative { get; set; } = string.Empty;
    public string DescriptionTarget { get; set; } = string.Empty;
    public string DescriptionNative { get; set; } = string.Empty;
    public string ScenarioTarget { get; set; } = string.Empty;
    public string ScenarioNative { get; set; } = string.Empty;
    public string CategoryTag { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int EstimatedMinutes { get; set; } = 10;
    public bool IsPublished { get; set; } = true;

    public SpeakingTopicEntity Topic { get; set; } = null!;
    public ICollection<SpeakingLessonRoleEntity> Roles { get; set; } = [];
    public ICollection<SpeakingLessonGoalEntity> Goals { get; set; } = [];
    public ICollection<SpeakingLessonKeyPatternEntity> KeyPatterns { get; set; } = [];
    public ICollection<SpeakingLessonTurnEntity> Turns { get; set; } = [];
    public ICollection<SpeakingLessonScenarioEntity> Scenarios { get; set; } = [];
    public ICollection<SpeakingLessonRepairPhraseEntity> RepairPhrases { get; set; } = [];
}

[Table("SpeakingLessonRoles")]
public class SpeakingLessonRoleEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string TitleTarget { get; set; } = string.Empty;
    public string TitleNative { get; set; } = string.Empty;
    public string DescriptionTarget { get; set; } = string.Empty;
    public string DescriptionNative { get; set; } = string.Empty;

    public SpeakingLessonEntity Lesson { get; set; } = null!;
}

[Table("SpeakingLessonGoals")]
public class SpeakingLessonGoalEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public int SortOrder { get; set; }
    public string TextTarget { get; set; } = string.Empty;
    public string TextNative { get; set; } = string.Empty;

    public SpeakingLessonEntity Lesson { get; set; } = null!;
}

[Table("SpeakingLessonKeyPatterns")]
public class SpeakingLessonKeyPatternEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public int SortOrder { get; set; }
    public string PhraseTarget { get; set; } = string.Empty;
    public string? PhoneticText { get; set; }
    public string MeaningNative { get; set; } = string.Empty;

    public SpeakingLessonEntity Lesson { get; set; } = null!;
}

[Table("SpeakingLessonTurns")]
public class SpeakingLessonTurnEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public Guid RoleId { get; set; }
    public int TurnOrder { get; set; }
    public string TextTarget { get; set; } = string.Empty;
    public string? PhoneticText { get; set; }
    public string TextNative { get; set; } = string.Empty;

    public SpeakingLessonEntity Lesson { get; set; } = null!;
    public SpeakingLessonRoleEntity Role { get; set; } = null!;
}

[Table("SpeakingLessonScenarios")]
public class SpeakingLessonScenarioEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public string VariationCode { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string TitleTarget { get; set; } = string.Empty;
    public string TitleNative { get; set; } = string.Empty;
    public string DescriptionTarget { get; set; } = string.Empty;
    public string DescriptionNative { get; set; } = string.Empty;
    public string SystemPromptContext { get; set; } = string.Empty;

    public SpeakingLessonEntity Lesson { get; set; } = null!;
}

[Table("SpeakingLessonRepairPhrases")]
public class SpeakingLessonRepairPhraseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? LessonId { get; set; }
    public string TargetLanguageCode { get; set; } = "en";
    public string NativeLanguageCode { get; set; } = "vi";
    public int SortOrder { get; set; }
    public string PhraseTarget { get; set; } = string.Empty;
    public string? PhoneticText { get; set; }
    public string MeaningNative { get; set; } = string.Empty;

    public SpeakingLessonEntity? Lesson { get; set; }
}
