using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Handlers;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResult<UserRegistrationResult>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IPasswordService passwordService,
        UserManager<User> userManager,
        ILogger<RegisterCommandHandler> logger)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<AuthResult<UserRegistrationResult>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Check if user already exists
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            _logger.LogWarning("Registration attempt with existing email: {Email}", request.Email);
            return AuthResult<UserRegistrationResult>.BadRequest("Email is already registered");
        }

        // Create new user
        var user = User.Create(
            request.Email,
            request.FirstName,
            request.LastName,
            request.ConfigurationId,
            request.IsParentSiteUser);

        // Hash password using ASP.NET Core Identity password hasher (same algorithm as datum_api)
        var passwordHash = _passwordService.HashPassword(user, request.Password);

        // Set password hash and hash type (2 = next-generation hash; legacy MD5 is still verified and migrated on login)
        user.UpdatePassword(passwordHash, 2);

        // Insert user
        var createdUser = await _userRepository.InsertAsync(user, cancellationToken);

        // Add default role
        try
        {
            var roleResult = await _userManager.AddToRoleAsync(createdUser, AuthConstants.DefaultSignupRole);
            if (!roleResult.Succeeded)
            {
                _logger.LogWarning("Failed to add default role to user {UserId}: {Errors}",
                    createdUser.Id, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                // Continue anyway - user is created, role assignment can be retried
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding default role to user {UserId}", createdUser.Id);
            // Continue anyway - user is created
        }

        _logger.LogInformation("User registered successfully: {UserId}, Email: {Email}", createdUser.Id, request.Email);

        var result = new UserRegistrationResult
        {
            UserId = createdUser.Id,
            Email = createdUser.Email ?? string.Empty,
            FirstName = createdUser.FirstName,
            LastName = createdUser.LastName,
            Message = "User registered successfully"
        };

        return AuthResult<UserRegistrationResult>.Ok(result);
    }
}


