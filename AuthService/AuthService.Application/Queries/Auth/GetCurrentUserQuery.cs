using AuthService.Application.Models;
using MediatR;

namespace AuthService.Application.Queries;

/// <summary>
/// Query to get current user information from JWT token.
/// AccessToken is extracted from Authorization header by the handler using IHttpContextAccessor.
/// </summary>
public class GetCurrentUserQuery : IRequest<AuthResult<UserInfo>>
{
    // Token is extracted from HttpContext by handler
}

