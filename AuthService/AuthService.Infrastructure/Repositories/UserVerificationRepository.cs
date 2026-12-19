using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

public class UserVerificationRepository : IUserVerificationRepository
{
    private readonly AuthDbContext _context;

    public UserVerificationRepository(AuthDbContext context)
    {
        _context = context;
    }

    public Task<UserVerification?> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return _context.UserVerifications.FirstOrDefaultAsync(x => x.UserId == userId, ct);
    }

    public async Task<UserVerification> GetOrCreateAsync(int userId, int? configurationId, CancellationToken ct = default)
    {
        var existing = await _context.UserVerifications.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (existing != null)
            return existing;

        var now = DateTime.UtcNow;
        var created = new UserVerification
        {
            UserId = userId,
            IsEmailVerified = 0 == 1, // false (nullable bool in db)
            IsMobileVerified = 0 == 1, // false
            EmailVerifiedDatetime = null,
            MobileVerificationDatetime = null,
            ConfigurationId = configurationId,
            HostedConfigurationId = configurationId,
            AcquisitionCriteriaUpdatedBy = userId,
            AcquisitionCriteriaDate = now
        };

        await _context.UserVerifications.AddAsync(created, ct);
        await _context.SaveChangesAsync(ct);
        return created;
    }

    public async Task UpdateAsync(UserVerification verification, CancellationToken ct = default)
    {
        _context.UserVerifications.Update(verification);
        await _context.SaveChangesAsync(ct);
    }
}



