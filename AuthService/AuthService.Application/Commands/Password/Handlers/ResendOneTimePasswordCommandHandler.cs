using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class ResendOneTimePasswordCommandHandler : IRequestHandler<ResendOneTimePasswordCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetRepository _passwordResetRepository;
    private readonly ITenantResolutionService _tenantResolutionService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly INotificationSender _notificationSender;
    private readonly ILogger<ResendOneTimePasswordCommandHandler> _logger;

    public ResendOneTimePasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetRepository passwordResetRepository,
        ITenantResolutionService tenantResolutionService,
        IHttpContextAccessor httpContextAccessor,
        INotificationSender notificationSender,
        ILogger<ResendOneTimePasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _passwordResetRepository = passwordResetRepository;
        _tenantResolutionService = tenantResolutionService;
        _httpContextAccessor = httpContextAccessor;
        _notificationSender = notificationSender;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(ResendOneTimePasswordCommand request, CancellationToken ct)
    {
        if (request.UserId <= 0)
        {
            return PasswordResponse.Fail("Validation error", 422);
        }

        var user = await _userRepository.GetByIdAsync(UserId.From(request.UserId), ct);
        if (user == null)
        {
            return PasswordResponse.Fail("An account with that email address does not exist.", 404);
        }

        var tenant = await TryResolveTenantFromHeaders(ct);
        if (tenant?.ConfigurationId > 0 && user.ConfigurationId.HasValue && user.ConfigurationId.Value != tenant.ConfigurationId)
        {
            return PasswordResponse.Fail("An account with that email address does not exist.", 404);
        }

        var now = DateTime.UtcNow;
        var oneTimePassword = Generate6DigitOtp();
        var existing = await _passwordResetRepository.GetByUserIdAsync(user.Id, ct);

        if (existing != null)
        {
            if (existing.ResendAttempts >= 5)
            {
                return new PasswordResponse
                {
                    Status = "failed",
                    Message = "Resend link has been temporarily locked.",
                    HttpStatusCode = 404,
                    Errors = Array.Empty<string>(),
                    Data = Array.Empty<string>(),
                    Block = true
                };
            }

            existing.IsForgot = true;
            existing.OneTimePasswordExpiryDate = now;
            existing.OneTimePassword = oneTimePassword;
            existing.Attempt = 0;
            existing.ResendAttempts = existing.ResendAttempts + 1;
            existing.UpdatedDate = now;
            await _passwordResetRepository.UpsertAsync(existing, ct);

            await SendOtpEmail(user.Email ?? string.Empty, user.FirstName, user.LastName, oneTimePassword, ct);

            return new PasswordResponse
            {
                Status = "success",
                Message = $"We've sent a one-time password to {user.Email}. Please enter it below.",
                Errors = Array.Empty<string>(),
                Data = new { Id = user.Id, Email = user.Email },
                Block = existing.ResendAttempts == 5,
                Count = existing.ResendAttempts
            };
        }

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
        await SendOtpEmail(user.Email ?? string.Empty, user.FirstName, user.LastName, oneTimePassword, ct);

        return new PasswordResponse
        {
            Status = "success",
            Message = $"We've sent a one-time password to {user.Email}. Please enter it below.",
            Errors = Array.Empty<string>(),
            Data = new { Id = user.Id, Email = user.Email },
            Block = false,
            Count = reset.ResendAttempts
        };
    }

    private async Task SendOtpEmail(string toEmail, string? firstName, string? lastName, string otp, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
            return;

        var subject = "Your Duxre Password Has Been Reset";
        var html = $"<p>Your one-time password is:</p><p><b>{otp}</b></p>";
        await _notificationSender.SendEmailAsync(toEmail, $"{firstName} {lastName}".Trim(), subject, html, ct);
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



