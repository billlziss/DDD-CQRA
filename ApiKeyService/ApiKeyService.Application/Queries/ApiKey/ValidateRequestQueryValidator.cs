using FluentValidation;

namespace ApiKeyService.Application.Queries;

/// <summary>
/// Validator for ValidateRequestQuery.
/// Enforces payload constraints: required fields and maximum Route length to prevent abuse.
/// </summary>
public sealed class ValidateRequestQueryValidator : AbstractValidator<ValidateRequestQuery>
{
    /// <summary>
    /// Maximum allowed length for the Route property (e.g. path + query).
    /// Aligns with typical URL length limits and prevents oversized payload abuse.
    /// </summary>
    public const int MaxRouteLength = 2048;

    private static readonly HashSet<string> AllowedHttpMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "GET", "POST", "PUT", "PATCH", "DELETE", "HEAD", "OPTIONS", "TRACE"
    };

    public ValidateRequestQueryValidator()
    {
        RuleFor(x => x.ApiKey)
            .NotEmpty()
            .WithMessage("API key is required.");

        RuleFor(x => x.HttpMethod)
            .NotEmpty()
            .WithMessage("HTTP method is required.")
            .Must(m => AllowedHttpMethods.Contains(m))
            .WithMessage("HTTP method must be one of: GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS, TRACE.");

        RuleFor(x => x.Route)
            .NotEmpty()
            .WithMessage("Route is required.")
            .MaximumLength(MaxRouteLength)
            .WithMessage($"Route must not exceed {MaxRouteLength} characters.");
    }
}
