using DailySpeak.Infra.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailySpeak.Infra.Data.Configurations;

public class UserLessonProgressEntityConfiguration : IEntityTypeConfiguration<UserLessonProgressEntity>
{
    public void Configure(EntityTypeBuilder<UserLessonProgressEntity> builder)
    {
        builder.ToTable("UserLessonProgress");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstCompletedAtUtc).HasColumnType("datetime2(3)");
        builder.Property(x => x.LastCompletedAtUtc).HasColumnType("datetime2(3)");
        builder.Property(x => x.CompletionCount).HasDefaultValue(0).IsRequired();
        builder.Property(x => x.UpdatedAtUtc).HasColumnType("datetime2(3)").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.LessonId })
            .IsUnique()
            .HasDatabaseName("UQ_UserLessonProgress_UserId_LessonId");

        builder.HasOne(x => x.User)
            .WithMany(u => u.LessonProgresses)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Lesson)
            .WithMany()
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SelectedRole)
            .WithMany()
            .HasForeignKey(x => x.SelectedRoleId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class LessonCompletionLogEntityConfiguration : IEntityTypeConfiguration<LessonCompletionLogEntity>
{
    public void Configure(EntityTypeBuilder<LessonCompletionLogEntity> builder)
    {
        builder.ToTable("LessonCompletionLogs");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompletedAtUtc).HasColumnType("datetime2(3)").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.CompletedAtUtc })
            .IsDescending(false, true)
            .HasDatabaseName("IX_LessonCompletionLogs_UserId_CompletedAtUtc");

        builder.HasOne(x => x.User)
            .WithMany(u => u.LessonCompletionLogs)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Lesson)
            .WithMany()
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Session)
            .WithMany()
            .HasForeignKey(x => x.SessionId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class UserRolePlayCompletionEntityConfiguration : IEntityTypeConfiguration<UserRolePlayCompletionEntity>
{
    public void Configure(EntityTypeBuilder<UserRolePlayCompletionEntity> builder)
    {
        builder.ToTable("UserRolePlayCompletions");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.RunCount).HasDefaultValue(1).IsRequired();
        builder.Property(x => x.FirstCompletedAtUtc).HasColumnType("datetime2(3)").IsRequired();
        builder.Property(x => x.LastCompletedAtUtc).HasColumnType("datetime2(3)").IsRequired();

        builder.HasIndex(x => new { x.UserId, x.LessonId, x.RoleId })
            .IsUnique()
            .HasDatabaseName("UQ_UserRolePlayCompletions_UserId_LessonId_RoleId");

        builder.HasOne(x => x.User)
            .WithMany(u => u.RolePlayCompletions)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Lesson)
            .WithMany()
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Role)
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class ConversationSessionEntityConfiguration : IEntityTypeConfiguration<ConversationSessionEntity>
{
    public void Configure(EntityTypeBuilder<ConversationSessionEntity> builder)
    {
        builder.ToTable("ConversationSessions", table =>
        {
            table.HasCheckConstraint("CK_ConversationSessions_Style", "[Style] IN ('coach', 'natural')");
            table.HasCheckConstraint("CK_ConversationSessions_Status", "[Status] IN ('InProgress', 'Completed', 'Abandoned')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NativeLanguageCode).HasMaxLength(10).HasDefaultValue("vi").IsRequired();
        builder.Property(x => x.Style).HasMaxLength(16).HasDefaultValue("coach").IsRequired();
        builder.Property(x => x.Status).HasMaxLength(16).HasDefaultValue("InProgress").IsRequired();
        builder.Property(x => x.LearnerTurnCount).HasDefaultValue(0).IsRequired();
        builder.Property(x => x.GoalAchieved).HasDefaultValue(false).IsRequired();
        builder.Property(x => x.StartedAtUtc).HasColumnType("datetime2(3)").IsRequired();
        builder.Property(x => x.CompletedAtUtc).HasColumnType("datetime2(3)");

        builder.HasIndex(x => new { x.UserId, x.LessonId })
            .IsUnique()
            .HasFilter("[Status] = 'InProgress'")
            .HasDatabaseName("UQ_ConversationSessions_Active_UserId_LessonId");

        builder.HasIndex(x => new { x.UserId, x.StartedAtUtc })
            .IsDescending(false, true)
            .HasDatabaseName("IX_ConversationSessions_UserId_StartedAtUtc");

        builder.HasOne(x => x.User)
            .WithMany(u => u.ConversationSessions)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Lesson)
            .WithMany()
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Scenario)
            .WithMany()
            .HasForeignKey(x => x.ScenarioId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Role)
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class ConversationMessageEntityConfiguration : IEntityTypeConfiguration<ConversationMessageEntity>
{
    public void Configure(EntityTypeBuilder<ConversationMessageEntity> builder)
    {
        builder.ToTable("ConversationMessages", table =>
        {
            table.HasCheckConstraint("CK_ConversationMessages_Sender", "[Sender] IN ('User', 'Assistant')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Sender).HasMaxLength(16).IsRequired();
        builder.Property(x => x.ContentTarget).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.PhoneticText).HasMaxLength(600);
        builder.Property(x => x.ContentNative).HasMaxLength(2000);
        builder.Property(x => x.SuggestedReplyTarget).HasMaxLength(600);
        builder.Property(x => x.CreatedAtUtc).HasColumnType("datetime2(3)").IsRequired();

        builder.HasIndex(x => new { x.SessionId, x.CreatedAtUtc })
            .HasDatabaseName("IX_ConversationMessages_SessionId_CreatedAtUtc");

        builder.HasIndex(x => new { x.SessionId, x.Sender, x.CreatedAtUtc })
            .IsDescending(false, false, true)
            .HasDatabaseName("IX_ConversationMessages_SessionId_Sender_CreatedAtUtc");

        builder.HasOne(x => x.Session)
            .WithMany(s => s.Messages)
            .HasForeignKey(x => x.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
