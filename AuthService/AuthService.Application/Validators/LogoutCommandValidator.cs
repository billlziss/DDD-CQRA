using AuthService.Application.Commands;
using AuthService.Domain.ValueObjects;
using FluentValidation;

namespace AuthService.Application.Validators;

/// <summary>
/// Validator for LogoutCommand.
/// Note: UserId is extracted from JWT claims by the handler, so no validation needed here.
/// Uses domain value objects for validation to avoid duplication while providing early feedback.
/// </summary>
public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        // UserId is extracted from HttpContext by handler - no validation needed here

        // Use domain value object validation (defense in depth - domain layer also validates)
        // ApiContext is optional for logout, so allow empty/null
        RuleFor(x => x.ApiContext)
            .Must(context => string.IsNullOrEmpty(context) || ApiContext.IsValid(context))
            .WithMessage("ApiContext must be 'parent', 'child', or 'dashboard'");
    }
}

