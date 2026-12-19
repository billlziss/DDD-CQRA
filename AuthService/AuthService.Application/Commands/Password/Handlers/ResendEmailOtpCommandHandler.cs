using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class ResendEmailOtpCommandHandler : IRequestHandler<ResendEmailOtpCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserVerificationRepository _userVerificationRepository;
    private readonly IUserContactMappingRepository _userContactMappingRepository;
    private readonly IOtpRepository _otpRepository;
    private readonly ITenantResolutionService _tenantResolutionService;
    private readonly INotificationSender _notificationSender;
    private readonly ILogger<ResendEmailOtpCommandHandler> _logger;

    public ResendEmailOtpCommandHandler(
        IUserRepository userRepository,
        IUserVerificationRepository userVerificationRepository,
        IUserContactMappingRepository userContactMappingRepository,
        IOtpRepository otpRepository,
        ITenantResolutionService tenantResolutionService,
        INotificationSender notificationSender,
        ILogger<ResendEmailOtpCommandHandler> logger)
    {
        _userRepository = userRepository;
        _userVerificationRepository = userVerificationRepository;
        _userContactMappingRepository = userContactMappingRepository;
        _otpRepository = otpRepository;
        _tenantResolutionService = tenantResolutionService;
        _notificationSender = notificationSender;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(ResendEmailOtpCommand request, CancellationToken ct)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.Email))
        {
            return PasswordResponse.Fail("Validation error", 422, new { email = "email is required" });
        }

        var user = await _userRepository.GetByIdWithContactMappingAsync(UserId.From(request.UserId), ct);
        if (user == null)
        {
            return new PasswordResponse
            {
                Status = "failed",
                Message = "User not found please register first",
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>(),
                Account = 0
            };
        }

        var verification = await _userVerificationRepository.GetByUserIdAsync(request.UserId, ct);
        var contactMapping = await _userContactMappingRepository.GetLatestByUserIdAsync(request.UserId, ct);
        var contactStatus = contactMapping?.Status;

        var flag = true;
        if (contactStatus == 1 || (verification?.IsEmailVerified ?? false))
        {
            flag = false;
        }

        if (flag)
        {
            var attempts = await _otpRepository.GetEmailOtpAsync(request.Email, ct);
            if (attempts != null && attempts.RetryCount >= 3)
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
        }

        var now = DateTime.UtcNow;
        var existing = await _otpRepository.GetEmailOtpAsync(request.Email, ct);

        if (existing != null)
        {
            var validUntil = (existing.LastModifiedAt ?? now).AddHours(1);
            if (flag && existing.RetryCount >= 3 && now < validUntil)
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
        }

        var retry = existing?.RetryCount >= 3 ? 1 : (existing?.RetryCount ?? 0) + 1;
        var otp = Generate6DigitOtp();

        var siteName = "Datum";
        if (user.ConfigurationId.HasValue)
        {
            var cfg = await _tenantResolutionService.ResolveByIdAsync(ConfigurationId.From(user.ConfigurationId.Value), ct);
            if (cfg != null && !string.IsNullOrWhiteSpace(cfg.SiteName))
                siteName = cfg.SiteName!;
        }

        var subject = $"Email Verification | {siteName}";
        var html = $"<p>Please use this OTP: <b>{otp}</b> to verify your email.</p>";

        await _notificationSender.SendEmailAsync(user.Email ?? request.Email, $"{user.FirstName} {user.LastName}".Trim(), subject, html, ct);

        var record = new EmailOtpVerification
        {
            Email = request.Email.Trim(),
            Otp = otp,
            IsActive = true,
            IsVerified = false,
            RetryCount = retry,
            LastModifiedAt = now,
            CreatedDate = existing?.CreatedDate ?? now
        };

        await _otpRepository.UpsertEmailOtpAsync(record, ct);

        return new PasswordResponse
        {
            Status = "success",
            Message = "OTP has been send successfully!",
            Errors = Array.Empty<string>(),
            Data = Array.Empty<string>(),
            Account = 0
        };
    }

    private static string Generate6DigitOtp()
        => Random.Shared.Next(100000, 999999).ToString("D6");
}



