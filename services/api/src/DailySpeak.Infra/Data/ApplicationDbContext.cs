using DailySpeak.Infra.Entities;
using Microsoft.EntityFrameworkCore;

namespace DailySpeak.Infra.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<UserEntity> USERS { get; set; }
    public DbSet<RefreshTokenEntity> RefreshTokens { get; set; }
    public DbSet<SpeakingTopicEntity> SpeakingTopics { get; set; }
    public DbSet<SpeakingLessonEntity> SpeakingLessons { get; set; }
    public DbSet<SpeakingLessonRoleEntity> SpeakingLessonRoles { get; set; }
    public DbSet<SpeakingLessonGoalEntity> SpeakingLessonGoals { get; set; }
    public DbSet<SpeakingLessonKeyPatternEntity> SpeakingLessonKeyPatterns { get; set; }
    public DbSet<SpeakingLessonTurnEntity> SpeakingLessonTurns { get; set; }
    public DbSet<SpeakingLessonScenarioEntity> SpeakingLessonScenarios { get; set; }
    public DbSet<SpeakingLessonRepairPhraseEntity> SpeakingLessonRepairPhrases { get; set; }
    public DbSet<UserLessonProgressEntity> UserLessonProgress { get; set; }
    public DbSet<LessonCompletionLogEntity> LessonCompletionLogs { get; set; }
    public DbSet<UserRolePlayCompletionEntity> UserRolePlayCompletions { get; set; }
    public DbSet<ConversationSessionEntity> ConversationSessions { get; set; }
    public DbSet<ConversationMessageEntity> ConversationMessages { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
