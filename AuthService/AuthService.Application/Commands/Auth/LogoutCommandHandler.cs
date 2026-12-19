using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Application.Services;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Handlers;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, AuthResult<Unit>>
{
    private readonly ITokenService _tokenService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<LogoutCommandHandler> _logger;

    public LogoutCommandHandler(
        ITokenService tokenService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<LogoutCommandHandler> logger)
    {
        _tokenService = tokenService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<AuthResult<Unit>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        // Extract userId from JWT claims (business logic belongs in handler, not controller)
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.User?.Identity?.IsAuthenticated != true)
        {
            return AuthResult<Unit>.Unauthorized("User is not authenticated");
        }

        var userIdClaim = httpContext.User.FindFirst(AuthConstants.IdClaimName)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return AuthResult<Unit>.Unauthorized("Invalid token - user ID not found");
        }

        var userIdValue = UserId.From(userId);
        var apiContext = string.IsNullOrEmpty(request.ApiContext) ? null : ApiContext.From(request.ApiContext);
        await _tokenService.RevokeRefreshTokenAsync(userIdValue, request.Fingerprint, apiContext);
        _logger.LogInformation("User logged out: {UserId}", userId);
        return AuthResult<Unit>.Ok(Unit.Value);
    }
}

