using ContentService.Domain.Entities;

namespace ContentService.Domain.Interfaces;

/// <summary>
/// Repository interface for Newsletter entities.
/// </summary>
public interface INewsletterRepository
{
    Task<Newsletter?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Newsletter> AddAsync(Newsletter newsletter, CancellationToken ct = default);
}

