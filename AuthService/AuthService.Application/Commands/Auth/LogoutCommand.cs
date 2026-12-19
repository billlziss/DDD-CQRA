using AuthService.Application.Models;
using MediatR;

namespace AuthService.Application.Commands;

/// <summary>
/// Command to logout a user and revoke their tokens.
/// Returns Unit (void) per CQRS.
/// UserId is extracted from JWT claims by the handler.
/// </summary>
public class LogoutCommand : IRequest<AuthResult<Unit>>
{
    public string? Fingerprint { get; set; }
    public string? ApiContext { get; set; }
}

