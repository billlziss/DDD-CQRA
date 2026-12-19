using FluentValidation;

namespace ContentService.Application.Commands.Newsletter;

/// <summary>
/// Validator for SubscribeNewsletterCommand.
/// </summary>
public class SubscribeNewsletterCommandValidator : AbstractValidator<SubscribeNewsletterCommand>
{
    public SubscribeNewsletterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email address")
            .MaximumLength(255).WithMessage("Email must not exceed 255 characters");
    }
}

