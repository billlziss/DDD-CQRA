using ApiKeyService.Application.Commands;
using FluentValidation;

namespace ApiKeyService.Application.Commands;

public sealed class CreateApiKeyCommandValidator : AbstractValidator<CreateApiKeyCommand>
{
    public CreateApiKeyCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than zero");

        RuleFor(x => x.CreatedBy)
            .NotEmpty()
            .WithMessage("CreatedBy is required");

        RuleFor(x => x.Request.Label)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Label is required and must not exceed 100 characters");

        RuleFor(x => x.Request.Scopes)
            .NotEmpty()
            .WithMessage("At least one scope is required")
            .Must(scopes => scopes != null && scopes.Count <= 50)
            .WithMessage("Maximum 50 scopes allowed");
        // Note: Duplicate scope validation is enforced in domain layer (ApiKey.Create)

        RuleFor(x => x.Request.ExpiresAt)
            .Must(expiresAt => 
            {
                if (!expiresAt.HasValue)
                    return true;

                var now = DateTime.UtcNow;
                if (expiresAt.Value < now)
                    return false;

                // Maximum expiration: 100 years from now
                var maxExpirationDate = now.AddYears(100);
                return expiresAt.Value <= maxExpirationDate;
            })
            .WithMessage(x => 
            {
                var expiresAt = x.Request.ExpiresAt;
                if (!expiresAt.HasValue)
                    return "ExpiresAt must be in the future";
                
                var now = DateTime.UtcNow;
                if (expiresAt.Value < now)
                    return "ExpiresAt must be in the future";
                
                var maxExpirationDate = now.AddYears(100);
                return $"ExpiresAt cannot be more than 100 years in the future. Maximum allowed date is {maxExpirationDate:yyyy-MM-dd}";
            });
    }
}

