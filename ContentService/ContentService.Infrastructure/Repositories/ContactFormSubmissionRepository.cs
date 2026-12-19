using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;

namespace ContentService.Infrastructure.Repositories;

public class ContactFormSubmissionRepository : IContactFormSubmissionRepository
{
    private readonly ContentServiceDbContext _context;

    public ContactFormSubmissionRepository(ContentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<ContactFormSubmission> AddAsync(ContactFormSubmission submission, CancellationToken ct = default)
    {
        await _context.ContactFormSubmissions.AddAsync(submission, ct);
        await _context.SaveChangesAsync(ct);
        return submission;
    }
}

