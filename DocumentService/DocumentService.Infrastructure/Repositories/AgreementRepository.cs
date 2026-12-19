using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using DocumentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure.Repositories;

public class AgreementRepository : IAgreementRepository
{
    private readonly DocumentServiceDbContext _context;

    public AgreementRepository(DocumentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<Agreement?> GetByIdAsync(AgreementId id, CancellationToken ct = default)
    {
        return await _context.Agreements
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Agreement?> GetByUserAndPropertyAsync(int userId, int propertyId, CancellationToken ct = default)
    {
        return await _context.Agreements
            .Where(x => x.UserId == userId && x.PropertyId == propertyId && x.NdaSigned)
            .OrderByDescending(x => x.CreatedDateTime)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Agreement?> GetByDocIdAsync(string docId, CancellationToken ct = default)
    {
        return await _context.Agreements
            .FirstOrDefaultAsync(x => x.DocId == docId, ct);
    }

    public async Task<Agreement?> GetByDocIdAndUserIdAsync(string docId, int userId, CancellationToken ct = default)
    {
        return await _context.Agreements
            .Where(x => x.DocId == docId && x.UserId == userId && x.NdaSigned)
            .OrderByDescending(x => x.CreatedDateTime)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IEnumerable<Agreement>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.Agreements
            .Where(x => x.UserId == userId && x.NdaSigned)
            .OrderByDescending(x => x.CreatedDateTime)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Agreement>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.Agreements
            .Where(x => x.PropertyId == propertyId && x.NdaSigned)
            .OrderByDescending(x => x.CreatedDateTime)
            .ToListAsync(ct);
    }

    public async Task<bool> HasUserSignedAsync(int userId, int propertyId, CancellationToken ct = default)
    {
        return await _context.Agreements
            .AnyAsync(x => x.UserId == userId && x.PropertyId == propertyId && x.NdaSigned, ct);
    }

    public async Task<IEnumerable<Agreement>> GetSignedAgreementsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        return await _context.Agreements
            .Where(x => x.NdaSigned && !string.IsNullOrEmpty(x.DocId))
            .OrderByDescending(x => x.CreatedDateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Agreement agreement, CancellationToken ct = default)
    {
        _context.Agreements.Add(agreement);
        await _context.SaveChangesAsync(ct);
    }
}
