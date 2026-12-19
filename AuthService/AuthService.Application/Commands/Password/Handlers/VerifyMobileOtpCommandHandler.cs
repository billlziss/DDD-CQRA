using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class VerifyMobileOtpCommandHandler : IRequestHandler<VerifyMobileOtpCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserVerificationRepository _userVerificationRepository;
    private readonly IUserContactMappingRepository _userContactMappingRepository;
    private readonly IOtpRepository _otpRepository;
    private readonly ITokenService _tokenService;
    private readonly ILogger<VerifyMobileOtpCommandHandler> _logger;

    public VerifyMobileOtpCommandHandler(
        IUserRepository userRepository,
        IUserVerificationRepository userVerificationRepository,
        IUserContactMappingRepository userContactMappingRepository,
        IOtpRepository otpRepository,
        ITokenService tokenService,
        ILogger<VerifyMobileOtpCommandHandler> logger)
    {
        _userRepository = userRepository;
        _userVerificationRepository = userVerificationRepository;
        _userContactMappingRepository = userContactMappingRepository;
        _otpRepository = otpRepository;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(VerifyMobileOtpCommand request, CancellationToken ct)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.Otp))
        {
            return PasswordResponse.Fail("Validation error", 422, new { otp = "otp is required" });
        }

        var otpRecord = await _otpRepository.GetUserMobileOtpAsync(request.UserId, ct);
        if (otpRecord == null)
        {
            return new PasswordResponse
            {
                Status = "failed",
                Message = "OTP has been not found. Please try to reset OTP.",
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>()
            };
        }

        var user = await _userRepository.GetByIdWithContactMappingAsync(UserId.From(request.UserId), ct);
        if (user == null)
        {
            return PasswordResponse.Fail("We can't find a user with that user id.", 404);
        }

        var verification = await _userVerificationRepository.GetOrCreateAsync(request.UserId, user.ConfigurationId, ct);
        var contactMapping = await _userContactMappingRepository.GetLatestByUserIdAsync(request.UserId, ct);

        // If wrong OTP, increment attempts and lock after 3 (legacy behavior)
        var otpTrimmed = request.Otp.Trim();
        if (!string.Equals(otpRecord.Otp, otpTrimmed, StringComparison.Ordinal))
        {
            otpRecord.VerificationAttempts = otpRecord.VerificationAttempts + 1;
            otpRecord.UpdatedDate = DateTime.UtcNow;
            await _otpRepository.UpsertUserMobileOtpAsync(otpRecord, ct);

            if (otpRecord.VerificationAttempts >= 3)
            {
                // Legacy side effect: null out IsEmailVerified and lock contact mapping
                verification.IsEmailVerified = null;
                await _userVerificationRepository.UpdateAsync(verification, ct);

                if (contactMapping != null)
                {
                    contactMapping.Status = 2;
                    await _userContactMappingRepository.UpdateAsync(contactMapping, ct);
                }

                return new PasswordResponse
                {
                    Status = "failed",
                    Message = "Your account is temporarily locked.",
                    Errors = Array.Empty<string>(),
                    Data = Array.Empty<string>(),
                    Account = 1,
                    IsDesabled = true
                };
            }

            return new PasswordResponse
            {
                Status = "failed",
                Message = "Invalid verification code. Please try again.",
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>()
            };
        }

        // Expire after 2 minutes from last sent (legacy behavior)
        var sentAt = otpRecord.OtpLastSent ?? otpRecord.OtpTime;
        if (sentAt.HasValue && DateTime.UtcNow > sentAt.Value.AddMinutes(2))
        {
            return new PasswordResponse
            {
                Status = "failed",
                Message = "Your OTP has been expired.",
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>()
            };
        }

        // Mark verified and activate mapping
        verification.IsMobileVerified = true;
        verification.MobileVerificationDatetime = DateTime.UtcNow;
        await _userVerificationRepository.UpdateAsync(verification, ct);

        if (contactMapping != null)
        {
            contactMapping.Status = 1;
            await _userContactMappingRepository.UpdateAsync(contactMapping, ct);
        }

        user.CompleteRegistration();
        await _userRepository.UpdateAsync(user, ct);

        var roles = await _userRepository.GetRolesAsync(user, ct);
        if (!roles.Any())
        {
            roles = new List<string> { "User" };
        }

        var tokens = await _tokenService.GenerateTokensAsync(user, roles, request.Fingerprint, ApiContext.Child);

        return new PasswordResponse
        {
            Status = "success",
            Message = "OTP verify has been successfully.",
            Errors = Array.Empty<string>(),
            // Match legacy response shape while including refresh token for new clients
            Data = new
            {
                user,
                access_token = tokens.AccessToken,
                refresh_token = tokens.RefreshToken,
                token_type = tokens.TokenType,
                expires_at = tokens.ExpiresAt
            },
            Account = 1
        };
    }
}



