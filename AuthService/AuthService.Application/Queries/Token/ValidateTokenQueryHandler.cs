using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Application.Services;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;

namespace AuthService.Application.Queries.Handlers;

public class ValidateTokenQueryHandler : IRequestHandler<ValidateTokenQuery, ValidateTokenResponse>
{
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;

    public ValidateTokenQueryHandler(ITokenService tokenService, IUserRepository userRepository)
    {
        _tokenService = tokenService;
        _userRepository = userRepository;
    }

    public async Task<ValidateTokenResponse> Handle(ValidateTokenQuery request, CancellationToken cancellationToken)
    {
        // First validate the token (checks signature, expiration, blacklist)
        var validationResult = await _tokenService.ValidateTokenAsync(request.AccessToken);
        
        if (!validationResult.IsValid || validationResult.User == null)
        {
            return validationResult;
        }

        // Fetch full user from database to get FirstName and LastName (not in JWT claims)
        var userId = UserId.From(validationResult.User.Id);
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        
        if (user == null)
        {
            return new ValidateTokenResponse 
            { 
                IsValid = false, 
                Error = AuthConstants.UserNotFoundError 
            };
        }

        // Get roles from database (to ensure they're up-to-date)
        var roles = await _userRepository.GetRolesAsync(user, cancellationToken);

        // Update UserInfo with FirstName, LastName, and latest roles from database
        validationResult.User.FirstName = user.FirstName;
        validationResult.User.LastName = user.LastName;
        validationResult.User.Roles = roles;

        return validationResult;
    }
}

