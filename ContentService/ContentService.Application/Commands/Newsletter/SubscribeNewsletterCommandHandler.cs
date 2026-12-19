using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Commands.Newsletter;

/// <summary>
/// Handler for SubscribeNewsletterCommand.
/// </summary>
public class SubscribeNewsletterCommandHandler : IRequestHandler<SubscribeNewsletterCommand, Result<SubscribeNewsletterResponse>>
{
    private readonly INewsletterRepository _newsletterRepository;
    private readonly ILogger<SubscribeNewsletterCommandHandler> _logger;

    public SubscribeNewsletterCommandHandler(
        INewsletterRepository newsletterRepository,
        ILogger<SubscribeNewsletterCommandHandler> logger)
    {
        _newsletterRepository = newsletterRepository;
        _logger = logger;
    }

    public async Task<Result<SubscribeNewsletterResponse>> Handle(SubscribeNewsletterCommand request, CancellationToken ct)
    {
        try
        {
            // Check for duplicate email
            var existingNewsletter = await _newsletterRepository.GetByEmailAsync(request.Email, ct);
            
            if (existingNewsletter != null)
            {
                // Email already exists, return success message (don't reveal duplicate)
                _logger.LogInformation("Newsletter subscription: Duplicate email found (returning success), email: {Email}", 
                    request.Email.Substring(0, Math.Min(50, request.Email.Length)));

                return Result<SubscribeNewsletterResponse>.Success(new SubscribeNewsletterResponse
                {
                    Id = existingNewsletter.Id,
                    Message = "Thank you for subscribing!"
                });
            }

            // Create newsletter subscription
            var newsletter = Domain.Entities.Newsletter.Create(
                request.Email,
                request.UserId,
                request.RequestIp);

            var createdNewsletter = await _newsletterRepository.AddAsync(newsletter, ct);

            _logger.LogInformation("Newsletter subscription created successfully, newsletter_id: {NewsletterId}, email: {Email}",
                createdNewsletter.Id,
                request.Email.Substring(0, Math.Min(50, request.Email.Length)));

            return Result<SubscribeNewsletterResponse>.Success(new SubscribeNewsletterResponse
            {
                Id = createdNewsletter.Id,
                Message = "Thank you for subscribing!"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Newsletter subscription error, email: {Email}", 
                request.Email.Substring(0, Math.Min(50, request.Email.Length)));

            return Result<SubscribeNewsletterResponse>.Failure(
                "An error occurred while processing your subscription. Please try again later.");
        }
    }
}

