using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Infrastructure.Repositories;

public class NewsletterRepository : INewsletterRepository
{
    private readonly ContentServiceDbContext _context;

    public NewsletterRepository(ContentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<Newsletter?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _context.Newsletters
            .FirstOrDefaultAsync(n => n.Email == email.ToLowerInvariant().Trim(), ct);
    }

    public async Task<Newsletter> AddAsync(Newsletter newsletter, CancellationToken ct = default)
    {
        await _context.Newsletters.AddAsync(newsletter, ct);
        await _context.SaveChangesAsync(ct);
        return newsletter;
    }
}

