using AuthService.Application.Models;
using MediatR;

namespace AuthService.Application.Queries;

/// <summary>
/// Query to validate an access token.
/// Validation is handled by FluentValidation (ValidateTokenQueryValidator), not DataAnnotations.
/// </summary>
public class ValidateTokenQuery : IRequest<ValidateTokenResponse>
{
    public string AccessToken { get; set; } = string.Empty;
}

