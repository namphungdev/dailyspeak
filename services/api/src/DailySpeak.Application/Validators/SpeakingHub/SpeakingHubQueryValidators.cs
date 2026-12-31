using DailySpeak.Application.Queries.SpeakingHub;
using FluentValidation;

namespace DailySpeak.Application.Validators.SpeakingHub;

public class GetPublicSpeakingTopicsValidator : AbstractValidator<GetPublicSpeakingTopicsQuery>
{
    public GetPublicSpeakingTopicsValidator()
    {
        RuleFor(x => x.Level).MaximumLength(16).When(x => x.Level != null);
        RuleFor(x => x.TargetLang).NotEmpty().MaximumLength(10);
        RuleFor(x => x.NativeLang).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Track).IsInEnum();
    }
}

public class GetPublicSpeakingTopicDetailValidator : AbstractValidator<GetPublicSpeakingTopicDetailQuery>
{
    public GetPublicSpeakingTopicDetailValidator()
    {
        RuleFor(x => x.TopicSlug).NotEmpty().MaximumLength(120);
    }
}

public class GetLearnerSpeakingTopicsValidator : AbstractValidator<GetLearnerSpeakingTopicsQuery>
{
    public GetLearnerSpeakingTopicsValidator()
    {
        RuleFor(x => x.Level).MaximumLength(16).When(x => x.Level != null);
        RuleFor(x => x.TargetLang).NotEmpty().MaximumLength(10);
        RuleFor(x => x.NativeLang).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Track).IsInEnum();
    }
}

public class GetLearnerTopicRoadmapValidator : AbstractValidator<GetLearnerTopicRoadmapQuery>
{
    public GetLearnerTopicRoadmapValidator()
    {
        RuleFor(x => x.TopicSlug).NotEmpty().MaximumLength(120);
    }
}
