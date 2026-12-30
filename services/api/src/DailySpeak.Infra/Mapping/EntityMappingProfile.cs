using AutoMapper;
using DailySpeak.Domain.Entities;
using DailySpeak.Infra.Entities;

namespace DailySpeak.Infra.Mapping;

public class EntityMappingProfile : Profile
{
    public EntityMappingProfile()
    {
        CreateMap<UserEntity, User>()
            .ForMember(d => d.id, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.userName, o => o.MapFrom(s => s.UserName))
            .ForMember(d => d.passwordHash, o => o.MapFrom(s => s.PasswordHash))
            .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.displayName, o => o.MapFrom(s => s.DisplayName))
            .ForMember(d => d.avatarUrl, o => o.MapFrom(s => s.AvatarUrl))
            .ForMember(d => d.role, o => o.MapFrom(s => s.Role))
            .ForMember(d => d.preferredTargetLanguageCode, o => o.MapFrom(s => s.PreferredTargetLanguageCode))
            .ForMember(d => d.preferredNativeLanguageCode, o => o.MapFrom(s => s.PreferredNativeLanguageCode))
            .ForMember(d => d.createdAtUtc, o => o.MapFrom(s => s.CreatedAtUtc))
            .ReverseMap()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.id))
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.userName))
            .ForMember(d => d.PasswordHash, o => o.MapFrom(s => s.passwordHash))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.email))
            .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.displayName))
            .ForMember(d => d.AvatarUrl, o => o.MapFrom(s => s.avatarUrl))
            .ForMember(d => d.Role, o => o.MapFrom(s => s.role))
            .ForMember(d => d.PreferredTargetLanguageCode, o => o.MapFrom(s => s.preferredTargetLanguageCode))
            .ForMember(d => d.PreferredNativeLanguageCode, o => o.MapFrom(s => s.preferredNativeLanguageCode))
            .ForMember(d => d.CreatedAtUtc, o => o.MapFrom(s => s.createdAtUtc))
            .ForMember(d => d.RefreshTokens, o => o.Ignore())
            .ForMember(d => d.LessonProgresses, o => o.Ignore())
            .ForMember(d => d.LessonCompletionLogs, o => o.Ignore())
            .ForMember(d => d.RolePlayCompletions, o => o.Ignore())
            .ForMember(d => d.ConversationSessions, o => o.Ignore());

        CreateMap<RefreshTokenEntity, RefreshToken>()
            .ReverseMap()
            .ForMember(d => d.User, o => o.Ignore());
    }
}
