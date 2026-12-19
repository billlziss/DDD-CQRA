using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserVerificationRepository _userVerificationRepository;
    private readonly IPasswordResetRepository _passwordResetRepository;
    private readonly ITenantResolutionService _tenantResolutionService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly INotificationSender _notificationSender;
    private readonly ILogger<ForgotPasswordCommandHandler> _logger;

    public ForgotPasswordCommandHandler(
        IUserRepository userRepository,
        IUserVerificationRepository userVerificationRepository,
        IPasswordResetRepository passwordResetRepository,
        ITenantResolutionService tenantResolutionService,
        IHttpContextAccessor httpContextAccessor,
        INotificationSender notificationSender,
        ILogger<ForgotPasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _userVerificationRepository = userVerificationRepository;
        _passwordResetRepository = passwordResetRepository;
        _tenantResolutionService = tenantResolutionService;
        _httpContextAccessor = httpContextAccessor;
        _notificationSender = notificationSender;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(ForgotPasswordCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return PasswordResponse.Fail("Validation error", 422, new { email = "email is required" });
        }

        var email = request.Email.Trim();
        var user = await _userRepository.GetByEmailWithContactMappingAsync(email, ct);
        if (user == null)
        {
            return PasswordResponse.Fail("An account with that email address does not exist.", 404);
        }

        // Resolve tenant from headers if present; child_api scoped to configuration
        var tenant = await TryResolveTenantFromHeaders(ct);
        if (tenant?.ConfigurationId > 0 && user.ConfigurationId.HasValue && user.ConfigurationId.Value != tenant.ConfigurationId)
        {
            return PasswordResponse.Fail("An account with that email address does not exist.", 404);
        }

        var oneTimePassword = Generate6DigitOtp();
        var existing = await _passwordResetRepository.GetByUserIdAsync(user.Id, ct);

        var now = DateTime.UtcNow;
        if (existing != null)
        {
            var validUntil = existing.OneTimePasswordExpiryDate.AddMinutes(30);
            if (now > validUntil)
            {
                existing.Attempt = 0;
                existing.ResendAttempts = 0;
            }

            var verification = await _userVerificationRepository.GetByUserIdAsync(user.Id, ct);
            var verifiedUser = verification?.IsEmailVerified ?? false;
            if (!verifiedUser && existing.Attempt >= 3)
            {
                return PasswordResponse.Fail("Your account has been temporarily locked, please try again after 30 minutes.", 404);
            }

            existing.IsForgot = true;
            existing.OneTimePasswordExpiryDate = now;
            existing.OneTimePassword = oneTimePassword;
            existing.Attempt = 0;
            existing.ResendAttempts = 0;
            existing.UpdatedDate = now;
            await _passwordResetRepository.UpsertAsync(existing, ct);
        }
        else
        {
            var reset = new PasswordReset
            {
                UserId = user.Id,
                IsForgot = true,
                OneTimePasswordExpiryDate = now,
                OneTimePassword = oneTimePassword,
                Attempt = 0,
                ResendAttempts = 0,
                CreatedDate = now,
                UpdatedDate = now
            };
            await _passwordResetRepository.UpsertAsync(reset, ct);
        }

        var siteName = tenant?.SiteName ?? "Datum";
        var subject = "Your Duxre Password Has Been Reset";
        var html = $"<p>We've sent a one-time password to {email}. Please enter it below.</p><p><b>{oneTimePassword}</b></p>";
        await _notificationSender.SendEmailAsync(email, $"{user.FirstName} {user.LastName}".Trim(), subject, html, ct);

        return new PasswordResponse
        {
            Status = "success",
            Message = $"We've sent a one-time password to {email}. Please enter it below.",
            Errors = Array.Empty<string>(),
            Data = new { Id = user.Id, Email = email },
            Step = 1,
            Email = email
        };
    }

    private async Task<Application.Models.ConfigurationInfo?> TryResolveTenantFromHeaders(CancellationToken ct)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return null;

        var activationKey = httpContext.Request.Headers["activation_key"].FirstOrDefault();
        var siteUrl = httpContext.Request.Headers["site_url"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
            return null;

        return await _tenantResolutionService.ResolveByActivationKeyAndSiteUrlAsync(activationKey!, siteUrl!, ct);
    }

    private static string Generate6DigitOtp()
        => Random.Shared.Next(100000, 999999).ToString("D6");
}



