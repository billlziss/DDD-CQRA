using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Commands.ContactForm;

/// <summary>
/// Command to submit contact form.
/// </summary>
public class SubmitContactFormCommand : IRequest<Result<SubmitContactFormResponse>>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Subject { get; set; }
    public string? Message { get; set; }
    public string? FilePath { get; set; }
    public string? FileName { get; set; }
    public string? FileMimeType { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public int? ConfigurationId { get; set; }
}

/// <summary>
/// Response model for contact form submission.
/// </summary>
public class SubmitContactFormResponse
{
    public int SubmissionId { get; set; }
    public string Message { get; set; } = "A member of our team will be in touch shortly. Thank you for your interest.";
}

