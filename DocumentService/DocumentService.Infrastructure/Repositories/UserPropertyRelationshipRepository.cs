using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using DocumentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure.Repositories;

public class UserPropertyRelationshipRepository : IUserPropertyRelationshipRepository
{
    private readonly DocumentServiceDbContext _context;

    public UserPropertyRelationshipRepository(DocumentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<UserPropertyRelationship?> GetByIdAsync(UserPropertyRelationshipId id, CancellationToken ct = default)
    {
        return await _context.UserPropertyRelationships
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<UserPropertyRelationship?> GetByUserAndPropertyAsync(int userId, int propertyId, CancellationToken ct = default)
    {
        return await _context.UserPropertyRelationships
            .FirstOrDefaultAsync(x => x.UserId == userId && x.PropertyId == propertyId, ct);
    }

    public async Task<IEnumerable<UserPropertyRelationship>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.UserPropertyRelationships
            .Where(x => x.UserId == userId)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<UserPropertyRelationship>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.UserPropertyRelationships
            .Where(x => x.PropertyId == propertyId)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<UserPropertyRelationship>> GetPendingDDRequestsAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.UserPropertyRelationships
            .Where(x => x.PropertyId == propertyId && x.DueDiligenceRequestStatus == DDRequestStatus.Requested)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<bool> HasUserSignedNdaAsync(int userId, int propertyId, CancellationToken ct = default)
    {
        return await _context.UserPropertyRelationships
            .AnyAsync(x => x.UserId == userId && x.PropertyId == propertyId && x.NdaSigned, ct);
    }

    public async Task<bool> HasUserDDAccessAsync(int userId, int propertyId, CancellationToken ct = default)
    {
        return await _context.UserPropertyRelationships
            .AnyAsync(x => x.UserId == userId && x.PropertyId == propertyId && x.DdApproved, ct);
    }

    public async Task AddAsync(UserPropertyRelationship relationship, CancellationToken ct = default)
    {
        _context.UserPropertyRelationships.Add(relationship);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(UserPropertyRelationship relationship, CancellationToken ct = default)
    {
        _context.UserPropertyRelationships.Update(relationship);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<UserPropertyRelationship> GetOrCreateAsync(
        int userId,
        int propertyId,
        int? configurationId = null,
        CancellationToken ct = default)
    {
        var existing = await GetByUserAndPropertyAsync(userId, propertyId, ct);
        if (existing != null)
            return existing;

        var relationship = UserPropertyRelationship.Create(userId, propertyId, configurationId);
        await AddAsync(relationship, ct);
        return relationship;
    }
}
