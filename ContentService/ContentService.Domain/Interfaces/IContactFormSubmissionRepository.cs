using ContentService.Domain.Entities;

namespace ContentService.Domain.Interfaces;

/// <summary>
/// Repository interface for ContactFormSubmission entities.
/// </summary>
public interface IContactFormSubmissionRepository
{
    Task<ContactFormSubmission> AddAsync(ContactFormSubmission submission, CancellationToken ct = default);
}

