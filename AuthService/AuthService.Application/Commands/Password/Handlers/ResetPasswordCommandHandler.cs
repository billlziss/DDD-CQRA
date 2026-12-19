using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserVerificationRepository _userVerificationRepository;
    private readonly IUserContactMappingRepository _userContactMappingRepository;
    private readonly IPasswordResetRepository _passwordResetRepository;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly ILogger<ResetPasswordCommandHandler> _logger;

    public ResetPasswordCommandHandler(
        IUserRepository userRepository,
        IUserVerificationRepository userVerificationRepository,
        IUserContactMappingRepository userContactMappingRepository,
        IPasswordResetRepository passwordResetRepository,
        IPasswordService passwordService,
        ITokenService tokenService,
        ILogger<ResetPasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _userVerificationRepository = userVerificationRepository;
        _userContactMappingRepository = userContactMappingRepository;
        _passwordResetRepository = passwordResetRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(ResetPasswordCommand request, CancellationToken ct)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.ReenterPassword))
        {
            return PasswordResponse.Fail("The given data was invalid.", 422);
        }

        if (!string.Equals(request.Password, request.ReenterPassword, StringComparison.Ordinal))
        {
            return PasswordResponse.Fail("The given data was invalid.", 422, new { reenter_password = "reenter_password must match password" });
        }

        var user = await _userRepository.GetByIdWithContactMappingAsync(UserId.From(request.UserId), ct);
        if (user == null)
        {
            return PasswordResponse.Fail("We can't find a user with that user id.", 404);
        }

        var passwordReset = await _passwordResetRepository.GetByUserIdAsync(request.UserId, ct);
        if (passwordReset == null)
        {
            return PasswordResponse.Fail("The given data was invalid.", 404);
        }

        var now = DateTime.UtcNow;
        var validUntil = passwordReset.OneTimePasswordExpiryDate.AddMinutes(30);
        if (now > validUntil)
        {
            passwordReset.Attempt = 0;
            passwordReset.ResendAttempts = 0;
            passwordReset.UpdatedDate = now;
            await _passwordResetRepository.UpsertAsync(passwordReset, ct);
        }

        var verification = await _userVerificationRepository.GetByUserIdAsync(user.Id, ct);
        var verifiedUser = verification?.IsEmailVerified ?? false;
        if (!verifiedUser && passwordReset.Attempt >= 3)
        {
            return PasswordResponse.Fail("Your account has been temporarily locked, please try again after 30 minutes.", 404);
        }

        if (now > validUntil)
        {
            return PasswordResponse.Fail("One-Time Password has expired.", 404);
        }

        // For legacy MD5 accounts, prevent reusing the exact same MD5 hash
        if (user.HasMd5Password)
        {
            var newMd5 = _passwordService.HashMd5Password(request.Password);
            if (string.Equals(user.PasswordHash, newMd5, StringComparison.OrdinalIgnoreCase))
            {
                return PasswordResponse.Fail("You cannot use a password that you have used in the past.", 422, new { password = "You cannot use a password that you have used in the past." });
            }
        }

        // Store the new password using ASP.NET Core Identity password hasher (same as datum_api);
        // old MD5 hashes are still verified and migrated on login
        var newHash = _passwordService.HashPassword(user, request.Password);
        user.UpdatePassword(newHash, 2);
        await _userRepository.UpdateAsync(user, ct);

        // If not verified (email and mobile), return message prompting verification (legacy behavior)
        if (verification != null && verification.IsEmailVerified != true && verification.IsMobileVerified != true)
        {
            return new PasswordResponse
            {
                Status = "failed",
                Message = "Your password update has been successfully. Please verify login and verify your account.",
                HttpStatusCode = 200,
                Errors = Array.Empty<string>(),
                Data = new
                {
                    user = new
                    {
                        Id = user.Id,
                        firstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        IsAccountVerified = false
                    }
                }
            };
        }

        var mapping = await _userContactMappingRepository.GetLatestByUserIdAsync(user.Id, ct);
        if (mapping?.Status == 2)
        {
            return new PasswordResponse
            {
                Status = "failed",
                Message = "Your account is locked. Please contact the website administrator or another member of the team.",
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>()
            };
        }

        if (mapping?.Status == 3)
        {
            return new PasswordResponse
            {
                Status = "success",
                Message = "Your account is deleted. Please contact administrator",
                Errors = Array.Empty<string>(),
                Data = new
                {
                    user = new
                    {
                        Id = user.Id,
                        firstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        IsAccountVerified = false
                    }
                }
            };
        }

        // Active user -> issue tokens and delete password reset record
        var roles = await _userRepository.GetRolesAsync(user, ct);
        if (!roles.Any())
            roles = new List<string> { "User" };

        var tokens = await _tokenService.GenerateTokensAsync(user, roles, null, ApiContext.Child);
        await _passwordResetRepository.DeleteAsync(passwordReset, ct);

        return new PasswordResponse
        {
            Status = "success",
            Message = "Password update successfully.",
            Errors = Array.Empty<string>(),
            Data = new
            {
                Id = user.Id,
                access_token = tokens.AccessToken,
                refresh_token = tokens.RefreshToken,
                token_type = tokens.TokenType
            }
        };
    }
}



