using FluentValidation;

namespace ContentService.Application.Commands.Insights;

/// <summary>
/// Validator for TrackInsightDocumentCommand.
/// </summary>
public class TrackInsightDocumentCommandValidator : AbstractValidator<TrackInsightDocumentCommand>
{
    public TrackInsightDocumentCommandValidator()
    {
        RuleFor(x => x.InsightId)
            .GreaterThan(0).WithMessage("InsightId must be a valid insight ID");
    }
}
