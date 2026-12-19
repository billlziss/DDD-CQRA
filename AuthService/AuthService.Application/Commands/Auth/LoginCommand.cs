using AuthService.Application.Models;
using AuthService.Application.Models.Auth;
using MediatR;

namespace AuthService.Application.Commands;

/// <summary>
/// Command to authenticate a user and generate tokens.
/// Returns login response with tokens and user status flags for backward compatibility with datum_api.
/// Validation is handled by FluentValidation (LoginCommandValidator), not DataAnnotations.
/// </summary>
public class LoginCommand : IRequest<AuthResult<LoginResponseModel>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Fingerprint { get; set; }
    public string ApiContext { get; set; } = "parent";
    public int? ConfigurationId { get; set; }
    public bool IsSocialLogin { get; set; } = false;
}

