using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Application.Services;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace AuthService.Application.Queries.Handlers;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, AuthResult<UserInfo>>
{
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetCurrentUserQueryHandler(
        ITokenService tokenService,
        IUserRepository userRepository,
        IHttpContextAccessor httpContextAccessor)
    {
        _tokenService = tokenService;
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthResult<UserInfo>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        // Extract token from Authorization header (business logic belongs in handler, not controller)
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return AuthResult<UserInfo>.Unauthorized("HttpContext not available");
        }

        var authHeader = httpContext.Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return AuthResult<UserInfo>.Unauthorized("No token provided");
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        if (string.IsNullOrEmpty(token))
        {
            return AuthResult<UserInfo>.Unauthorized("No token provided");
        }

        var validationResult = await _tokenService.ValidateTokenAsync(token);
        if (!validationResult.IsValid || validationResult.User == null)
        {
            return AuthResult<UserInfo>.Unauthorized(validationResult.Error ?? AuthConstants.InvalidTokenError);
        }

        var userId = UserId.From(validationResult.User.Id);
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return AuthResult<UserInfo>.NotFound(AuthConstants.UserNotFoundError);
        }

        var roles = await _userRepository.GetRolesAsync(user, cancellationToken);

        return AuthResult<UserInfo>.Ok(new UserInfo
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles,
            IsSuperAuthorizedAccount = user.IsSuperAuthorizedAccount ?? false,
            ConfigurationId = user.ConfigurationId,
            IsParentSiteUser = user.IsParentSiteUser
        });
    }
}

