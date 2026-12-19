using AuthService.Application.Commands;
using FluentValidation;

namespace AuthService.Application.Validators;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("RefreshToken is required");

        RuleFor(x => x.AccessToken)
            .NotEmpty().WithMessage("AccessToken is required");
    }
}

