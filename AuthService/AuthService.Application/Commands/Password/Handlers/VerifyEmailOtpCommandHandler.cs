using AuthService.Application.Models.Password;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class VerifyEmailOtpCommandHandler : IRequestHandler<VerifyEmailOtpCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserVerificationRepository _userVerificationRepository;
    private readonly IUserContactMappingRepository _userContactMappingRepository;
    private readonly IOtpRepository _otpRepository;
    private readonly ILogger<VerifyEmailOtpCommandHandler> _logger;

    public VerifyEmailOtpCommandHandler(
        IUserRepository userRepository,
        IUserVerificationRepository userVerificationRepository,
        IUserContactMappingRepository userContactMappingRepository,
        IOtpRepository otpRepository,
        ILogger<VerifyEmailOtpCommandHandler> logger)
    {
        _userRepository = userRepository;
        _userVerificationRepository = userVerificationRepository;
        _userContactMappingRepository = userContactMappingRepository;
        _otpRepository = otpRepository;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(VerifyEmailOtpCommand request, CancellationToken ct)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Otp))
        {
            return PasswordResponse.Fail("Validation error", 422, new { otp = "otp is required" });
        }

        var otpRecord = await _otpRepository.GetEmailOtpAsync(request.Email, ct);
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

        if (otpRecord.RetryCount >= 3)
        {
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

        var otpTrimmed = request.Otp.Trim();
        if (!string.Equals(otpRecord.Otp, otpTrimmed, StringComparison.Ordinal))
        {
            otpRecord.RetryCount += 1;
            otpRecord.LastModifiedAt = DateTime.UtcNow;
            await _otpRepository.UpsertEmailOtpAsync(otpRecord, ct);

            if (otpRecord.RetryCount >= 3)
            {
                var verification = await _userVerificationRepository.GetOrCreateAsync(request.UserId, null, ct);
                verification.IsEmailVerified = null;
                await _userVerificationRepository.UpdateAsync(verification, ct);

                var mapping = await _userContactMappingRepository.GetLatestByUserIdAsync(request.UserId, ct);
                if (mapping != null)
                {
                    mapping.Status = 2;
                    await _userContactMappingRepository.UpdateAsync(mapping, ct);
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

        // Expire after 2 minutes (legacy uses LastModifiedAt)
        var sentAt = otpRecord.LastModifiedAt ?? otpRecord.CreatedDate;
        if (DateTime.UtcNow > sentAt.AddMinutes(2))
        {
            return new PasswordResponse
            {
                Status = "failed",
                Message = "Your OTP has been expired.",
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>()
            };
        }

        var user = await _userRepository.GetByIdWithContactMappingAsync(UserId.From(request.UserId), ct);
        if (user == null)
        {
            return PasswordResponse.Fail("We can't find a user with that user id.", 404);
        }

        var verificationUpdate = await _userVerificationRepository.GetOrCreateAsync(request.UserId, user.ConfigurationId, ct);
        verificationUpdate.IsEmailVerified = true;
        verificationUpdate.EmailVerifiedBy = request.UserId;
        verificationUpdate.EmailVerifiedDatetime = DateTime.UtcNow;
        await _userVerificationRepository.UpdateAsync(verificationUpdate, ct);

        var mapping2 = await _userContactMappingRepository.GetLatestByUserIdAsync(request.UserId, ct);
        if (mapping2 != null)
        {
            mapping2.Status = 1;
            await _userContactMappingRepository.UpdateAsync(mapping2, ct);
        }

        otpRecord.IsVerified = true;
        otpRecord.RetryCount = 0;
        otpRecord.LastModifiedAt = DateTime.UtcNow;
        await _otpRepository.UpsertEmailOtpAsync(otpRecord, ct);

        return new PasswordResponse
        {
            Status = "success",
            Message = "OTP verify has been successfully.",
            Errors = Array.Empty<string>(),
            Data = Array.Empty<string>(),
            Account = 1
        };
    }
}



