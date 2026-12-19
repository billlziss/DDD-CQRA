using AuthService.Application.Queries;
using FluentValidation;

namespace AuthService.Application.Validators;

/// <summary>
/// Validator for GetCurrentUserQuery.
/// Note: AccessToken is extracted from HttpContext by the handler, so no validation needed here.
/// Token validation happens in the handler.
/// </summary>
public class GetCurrentUserQueryValidator : AbstractValidator<GetCurrentUserQuery>
{
    public GetCurrentUserQueryValidator()
    {
        // No validation needed - handler extracts token from HttpContext
        // Token validation is done in GetCurrentUserQueryHandler
    }
}

