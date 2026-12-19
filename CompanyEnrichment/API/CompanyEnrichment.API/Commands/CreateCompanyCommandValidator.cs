using FluentValidation;

namespace CompanyEnrichment.API.Commands;

public sealed class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Company name is required")
            .MaximumLength(500).WithMessage("Company name cannot exceed 500 characters");

        RuleFor(x => x.Domain)
            .MaximumLength(255).WithMessage("Domain cannot exceed 255 characters")
            .Must(BeValidDomainOrNull).WithMessage("Invalid domain format")
            .When(x => !string.IsNullOrEmpty(x.Domain));
    }

    private static bool BeValidDomainOrNull(string? domain) =>
        string.IsNullOrEmpty(domain) || domain.Contains('.');
}
