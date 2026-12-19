using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Application.Models.Auth;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Handlers;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResult<LoginResponseModel>>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;
    private readonly ITenantResolutionService _tenantResolutionService;
    private readonly ILogger<LoginCommandHandler> _logger;

    public LoginCommandHandler(
        IUserRepository userRepository,
        ITokenService tokenService,
        IPasswordService passwordService,
        ITenantResolutionService tenantResolutionService,
        ILogger<LoginCommandHandler> logger)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _passwordService = passwordService;
        _tenantResolutionService = tenantResolutionService;
        _logger = logger;
    }

    public async Task<AuthResult<LoginResponseModel>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Validate fingerprint format if provided
        if (!AuthToken.IsValidFingerprintFormat(request.Fingerprint))
        {
            _logger.LogWarning("Login attempt with invalid fingerprint format");
            return AuthResult<LoginResponseModel>.BadRequest("Invalid fingerprint format");
        }

        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("Login attempt for non-existent user: {Email}", request.Email);
            return AuthResult<LoginResponseModel>.Unauthorized(AuthConstants.InvalidCredentialsError);
        }

        // Match old app behavior: 
        // - datum_api: Filters deleted users in query (UserContactMapping.Status != Deleted)
        // - datum_child_api: Allows deleted users (Status == 3) but returns message
        // Since AuthService doesn't have UserContactMapping, we'll match child_api behavior:
        // Allow deleted users to login (they might be reactivated later)
        // Only block explicitly locked users
        if (user.IsLocked)
            return AuthResult<LoginResponseModel>.Unauthorized(AuthConstants.UserLockedError);
        
        // Allow deleted users to login to match old app behavior
        // The old app returns tokens for deleted users, so we should too
        // if (user.IsDeleted)
        //     return AuthResult<TokenCreatedResult>.Unauthorized(AuthConstants.UserDeletedError);

        // Validate configuration for child site logins
        var apiContextStr = request.ApiContext ?? AuthConstants.ApiContextParent;
        var apiContext = ApiContext.From(apiContextStr);
        bool isChildSiteSuccess = false;

        if (apiContext.IsChild)
        {
            var configurationIdToValidate = request.ConfigurationId ?? user.ConfigurationId;

            if (configurationIdToValidate.HasValue)
            {
                var isConfigValid = await _tenantResolutionService.ValidateConfigurationAsync(
                    configurationIdToValidate.Value, cancellationToken);

                if (!isConfigValid)
                {
                    _logger.LogWarning(
                        "Login rejected: Configuration {ConfigurationId} is inactive or expired for user {Email}",
                        configurationIdToValidate.Value, request.Email);
                    return AuthResult<LoginResponseModel>.Unauthorized(AuthConstants.ConfigurationInactiveError);
                }
                
                isChildSiteSuccess = true; // Configuration is valid for child site
            }
        }

        if (!request.IsSocialLogin)
        {
            var passwordResult = await _passwordService.VerifyPasswordAsync(user, request.Password, cancellationToken);
            if (!passwordResult.IsValid)
            {
                _logger.LogWarning("Invalid password for user: {Email}", request.Email);
                return AuthResult<LoginResponseModel>.Unauthorized(AuthConstants.InvalidCredentialsError);
            }

            // Handle password migration if needed (done separately from authentication)
            if (passwordResult.RequiresMigration && !string.IsNullOrEmpty(passwordResult.MigratedHash))
            {
                await _passwordService.MigratePasswordAsync(user, passwordResult.MigratedHash, cancellationToken);
            }
        }

        var roles = await _userRepository.GetRolesAsync(user, cancellationToken);
        if (!roles.Any())
        {
            roles = new List<string> { AuthConstants.DefaultSignupRole };
        }

        // Record login using domain method
        user.RecordLogin();
        
        // Calculate isNotNewUser based on datum_api logic:
        // isNotNewUser = user.IsNotNewUser || (user.SubscriptionTypeId.HasValue) || user.IndustryRoleId != DASHBOARDINDUSTRYROLEID
        // Get UserContactMapping to access SubscriptionTypeId and IndustryRoleId
        var contactMapping = user.UserContactMapping.FirstOrDefault(ucm => ucm.Status != 3); // Status 3 = Deleted
        var subscriptionTypeId = contactMapping?.SubscriptionTypeId;
        var industryRoleId = contactMapping?.IndustryRoleId;
        
        var isNotNewUser = user.IsNotNewUser 
            || (subscriptionTypeId.HasValue) 
            || (industryRoleId.HasValue && industryRoleId.Value != AuthConstants.DashboardIndustryRoleId);
        
        // Update IsNotNewUser if needed (match datum_api behavior)
        if (!user.IsNotNewUser && isNotNewUser)
        {
            user.MarkAsNotNewUser();
        }
        
        await _userRepository.UpdateAsync(user, cancellationToken);

        var tokenResult = await _tokenService.GenerateTokensAsync(user, roles, request.Fingerprint, apiContext);

        // Build login response with tokens and status flags
        var response = new LoginResponseModel
        {
            Tokens = tokenResult,
            IsNotNewUser = isNotNewUser,
            IsChildSiteSuccess = isChildSiteSuccess
        };

        _logger.LogInformation("User logged in successfully: {UserId}, ApiContext: {ApiContext}, IsNotNewUser: {IsNotNewUser}", 
            user.Id, apiContext.Value, isNotNewUser);

        return AuthResult<LoginResponseModel>.Ok(response);
    }
}

