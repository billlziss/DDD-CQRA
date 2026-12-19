using AuthService.Application.Queries;
using FluentValidation;

namespace AuthService.Application.Validators;

public class ValidateTokenQueryValidator : AbstractValidator<ValidateTokenQuery>
{
    public ValidateTokenQueryValidator()
    {
        RuleFor(x => x.AccessToken)
            .NotEmpty().WithMessage("AccessToken is required");
    }
}

