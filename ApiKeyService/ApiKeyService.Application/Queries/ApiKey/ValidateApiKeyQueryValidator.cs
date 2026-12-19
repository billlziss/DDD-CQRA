using ApiKeyService.Application.Queries;
using FluentValidation;

namespace ApiKeyService.Application.Queries;

/// <summary>
/// Validator for ValidateApiKeyQuery.
/// </summary>
public sealed class ValidateApiKeyQueryValidator : AbstractValidator<ValidateApiKeyQuery>
{
    public ValidateApiKeyQueryValidator()
    {
        RuleFor(x => x.PlaintextKey)
            .NotEmpty()
            .WithMessage("API key is required");
    }
}

