using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Commands.ContactForm;

/// <summary>
/// Handler for SubmitContactFormCommand.
/// Performance: Email sending is async/non-blocking to avoid blocking request threads.
/// </summary>
public class SubmitContactFormCommandHandler : IRequestHandler<SubmitContactFormCommand, Result<SubmitContactFormResponse>>
{
    private readonly IContactFormSubmissionRepository _contactFormRepository;
    private readonly IEmailNotificationService _emailNotificationService;
    private readonly ILogger<SubmitContactFormCommandHandler> _logger;

    public SubmitContactFormCommandHandler(
        IContactFormSubmissionRepository contactFormRepository,
        IEmailNotificationService emailNotificationService,
        ILogger<SubmitContactFormCommandHandler> logger)
    {
        _contactFormRepository = contactFormRepository;
        _emailNotificationService = emailNotificationService;
        _logger = logger;
    }

    public async Task<Result<SubmitContactFormResponse>> Handle(SubmitContactFormCommand request, CancellationToken ct)
    {
        try
        {
            // Create contact form submission
            var submission = ContactFormSubmission.Create(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Phone,
                request.Subject,
                request.Message,
                request.FilePath,
                request.FileName,
                request.FileMimeType,
                request.IpAddress,
                request.UserAgent,
                request.ConfigurationId);

            var createdSubmission = await _contactFormRepository.AddAsync(submission, ct);

            _logger.LogInformation("Contact form submission saved successfully, submission_id: {SubmissionId}, email: {Email}",
                createdSubmission.Id,
                request.Email.Substring(0, Math.Min(50, request.Email.Length)));

            // Performance: Send email notification asynchronously (non-blocking)
            // This doesn't block the request thread and returns immediately
            _ = _emailNotificationService.SendContactFormNotificationAsync(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Subject,
                request.Message,
                request.FilePath,
                ct);

            return Result<SubmitContactFormResponse>.Success(new SubmitContactFormResponse
            {
                SubmissionId = createdSubmission.Id,
                Message = "A member of our team will be in touch shortly. Thank you for your interest."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Contact form submission error, email: {Email}",
                request.Email.Substring(0, Math.Min(50, request.Email.Length)));

            return Result<SubmitContactFormResponse>.Failure(
                "An error occurred while processing your submission. Please try again later.");
        }
    }
}

