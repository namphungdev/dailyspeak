using DailySpeak.Infra.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailySpeak.Infra.Data.Configurations;

public class SpeakingTopicEntityConfiguration : IEntityTypeConfiguration<SpeakingTopicEntity>
{
    public void Configure(EntityTypeBuilder<SpeakingTopicEntity> builder)
    {
        builder.ToTable("SpeakingTopics", table =>
        {
            table.HasCheckConstraint("CK_SpeakingTopics_Track", "[Track] IN ('Lessons')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Slug).HasMaxLength(120).IsRequired();
        builder.Property(x => x.TargetLanguageCode).HasMaxLength(10).HasDefaultValue("en").IsRequired();
        builder.Property(x => x.NativeLanguageCode).HasMaxLength(10).HasDefaultValue("vi").IsRequired();
        builder.Property(x => x.SpeechLocale).HasMaxLength(16).HasDefaultValue("en-US").IsRequired();
        builder.Property(x => x.TitleTarget).HasMaxLength(160).IsRequired();
        builder.Property(x => x.TitleNative).HasMaxLength(160).IsRequired();
        builder.Property(x => x.DescriptionTarget).HasMaxLength(500).IsRequired();
        builder.Property(x => x.DescriptionNative).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ProficiencyLevel).HasMaxLength(16).HasDefaultValue("A1").IsRequired();
        builder.Property(x => x.Track).HasMaxLength(24).HasDefaultValue("Lessons").IsRequired();
        builder.Property(x => x.IsPublished).HasDefaultValue(true).IsRequired();

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasDatabaseName("UQ_SpeakingTopics_Slug");

        builder.HasIndex(x => new
        {
            x.TargetLanguageCode,
            x.NativeLanguageCode,
            x.Track,
            x.ProficiencyLevel,
            x.SortOrder
        }).HasDatabaseName("IX_SpeakingTopics_Lang_Track_Level_SortOrder");
    }
}

public class SpeakingLessonEntityConfiguration : IEntityTypeConfiguration<SpeakingLessonEntity>
{
    public void Configure(EntityTypeBuilder<SpeakingLessonEntity> builder)
    {
        builder.ToTable("SpeakingLessons");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.LessonSlug).HasMaxLength(120).IsRequired();
        builder.Property(x => x.TitleTarget).HasMaxLength(180).IsRequired();
        builder.Property(x => x.TitleNative).HasMaxLength(180).IsRequired();
        builder.Property(x => x.DescriptionTarget).HasMaxLength(500).IsRequired();
        builder.Property(x => x.DescriptionNative).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ScenarioTarget).HasMaxLength(800).IsRequired();
        builder.Property(x => x.ScenarioNative).HasMaxLength(800).IsRequired();
        builder.Property(x => x.CategoryTag).HasMaxLength(60).IsRequired();
        builder.Property(x => x.EstimatedMinutes).HasDefaultValue(10).IsRequired();
        builder.Property(x => x.IsPublished).HasDefaultValue(true).IsRequired();

        builder.HasIndex(x => x.LessonSlug)
            .IsUnique()
            .HasDatabaseName("UQ_SpeakingLessons_LessonSlug");

        builder.HasIndex(x => new { x.TopicId, x.SortOrder })
            .IsUnique()
            .HasDatabaseName("UQ_SpeakingLessons_TopicId_SortOrder");

        builder.HasOne(x => x.Topic)
            .WithMany(t => t.Lessons)
            .HasForeignKey(x => x.TopicId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SpeakingLessonRoleEntityConfiguration : IEntityTypeConfiguration<SpeakingLessonRoleEntity>
{
    public void Configure(EntityTypeBuilder<SpeakingLessonRoleEntity> builder)
    {
        builder.ToTable("SpeakingLessonRoles", table =>
        {
            table.HasCheckConstraint("CK_SpeakingLessonRoles_RoleCode", "[RoleCode] IN ('a', 'b')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RoleCode).HasMaxLength(2).IsRequired();
        builder.Property(x => x.TitleTarget).HasMaxLength(120).IsRequired();
        builder.Property(x => x.TitleNative).HasMaxLength(120).IsRequired();
        builder.Property(x => x.DescriptionTarget).HasMaxLength(300).IsRequired();
        builder.Property(x => x.DescriptionNative).HasMaxLength(300).IsRequired();

        builder.HasIndex(x => new { x.LessonId, x.RoleCode })
            .IsUnique()
            .HasDatabaseName("UQ_SpeakingLessonRoles_LessonId_RoleCode");

        builder.HasOne(x => x.Lesson)
            .WithMany(l => l.Roles)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SpeakingLessonGoalEntityConfiguration : IEntityTypeConfiguration<SpeakingLessonGoalEntity>
{
    public void Configure(EntityTypeBuilder<SpeakingLessonGoalEntity> builder)
    {
        builder.ToTable("SpeakingLessonGoals");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TextTarget).HasMaxLength(300).IsRequired();
        builder.Property(x => x.TextNative).HasMaxLength(300).IsRequired();

        builder.HasOne(x => x.Lesson)
            .WithMany(l => l.Goals)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SpeakingLessonKeyPatternEntityConfiguration : IEntityTypeConfiguration<SpeakingLessonKeyPatternEntity>
{
    public void Configure(EntityTypeBuilder<SpeakingLessonKeyPatternEntity> builder)
    {
        builder.ToTable("SpeakingLessonKeyPatterns");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhraseTarget).HasMaxLength(400).IsRequired();
        builder.Property(x => x.PhoneticText).HasMaxLength(600);
        builder.Property(x => x.MeaningNative).HasMaxLength(400).IsRequired();

        builder.HasOne(x => x.Lesson)
            .WithMany(l => l.KeyPatterns)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SpeakingLessonTurnEntityConfiguration : IEntityTypeConfiguration<SpeakingLessonTurnEntity>
{
    public void Configure(EntityTypeBuilder<SpeakingLessonTurnEntity> builder)
    {
        builder.ToTable("SpeakingLessonTurns");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TextTarget).HasMaxLength(600).IsRequired();
        builder.Property(x => x.PhoneticText).HasMaxLength(600);
        builder.Property(x => x.TextNative).HasMaxLength(600).IsRequired();

        builder.HasIndex(x => new { x.LessonId, x.TurnOrder })
            .IsUnique()
            .HasDatabaseName("UQ_SpeakingLessonTurns_LessonId_TurnOrder");

        builder.HasOne(x => x.Lesson)
            .WithMany(l => l.Turns)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Role)
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class SpeakingLessonScenarioEntityConfiguration : IEntityTypeConfiguration<SpeakingLessonScenarioEntity>
{
    public void Configure(EntityTypeBuilder<SpeakingLessonScenarioEntity> builder)
    {
        builder.ToTable("SpeakingLessonScenarios", table =>
        {
            table.HasCheckConstraint("CK_SpeakingLessonScenarios_VariationCode", "[VariationCode] IN ('v1', 'v2')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.VariationCode).HasMaxLength(4).IsRequired();
        builder.Property(x => x.TitleTarget).HasMaxLength(160).IsRequired();
        builder.Property(x => x.TitleNative).HasMaxLength(160).IsRequired();
        builder.Property(x => x.DescriptionTarget).HasMaxLength(500).IsRequired();
        builder.Property(x => x.DescriptionNative).HasMaxLength(500).IsRequired();
        builder.Property(x => x.SystemPromptContext).HasMaxLength(1500).IsRequired();

        builder.HasIndex(x => new { x.LessonId, x.VariationCode })
            .IsUnique()
            .HasDatabaseName("UQ_SpeakingLessonScenarios_LessonId_VariationCode");

        builder.HasOne(x => x.Lesson)
            .WithMany(l => l.Scenarios)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SpeakingLessonRepairPhraseEntityConfiguration : IEntityTypeConfiguration<SpeakingLessonRepairPhraseEntity>
{
    public void Configure(EntityTypeBuilder<SpeakingLessonRepairPhraseEntity> builder)
    {
        builder.ToTable("SpeakingLessonRepairPhrases");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TargetLanguageCode).HasMaxLength(10).HasDefaultValue("en").IsRequired();
        builder.Property(x => x.NativeLanguageCode).HasMaxLength(10).HasDefaultValue("vi").IsRequired();
        builder.Property(x => x.PhraseTarget).HasMaxLength(300).IsRequired();
        builder.Property(x => x.PhoneticText).HasMaxLength(600);
        builder.Property(x => x.MeaningNative).HasMaxLength(300).IsRequired();

        builder.HasIndex(x => new
        {
            x.TargetLanguageCode,
            x.NativeLanguageCode,
            x.LessonId,
            x.SortOrder
        }).HasDatabaseName("IX_SpeakingLessonRepairPhrases_Lang_LessonId_SortOrder");

        builder.HasOne(x => x.Lesson)
            .WithMany(l => l.RepairPhrases)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
