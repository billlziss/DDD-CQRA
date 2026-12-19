using AuthService.Application.Models;
using MediatR;

namespace AuthService.Application.Commands;

/// <summary>
/// Command to register a new user account.
/// Uses MD5 password hashing for backward compatibility with legacy systems.
/// </summary>
public class RegisterCommand : IRequest<AuthResult<UserRegistrationResult>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int? ConfigurationId { get; set; }
    public bool IsParentSiteUser { get; set; } = true;
}


