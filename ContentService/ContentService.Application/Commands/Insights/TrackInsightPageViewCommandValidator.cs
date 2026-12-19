using FluentValidation;

namespace ContentService.Application.Commands.Insights;

/// <summary>
/// Validator for TrackInsightPageViewCommand.
/// </summary>
public class TrackInsightPageViewCommandValidator : AbstractValidator<TrackInsightPageViewCommand>
{
    public TrackInsightPageViewCommandValidator()
    {
        RuleFor(x => x.InsightId)
            .GreaterThan(0).WithMessage("InsightId must be a valid insight ID");

        RuleFor(x => x.HostedConfigurationId)
            .GreaterThan(0).WithMessage("HostedConfigurationId must be a valid configuration ID")
            .When(x => x.HostedConfigurationId.HasValue);
    }
}
