using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

public class PasswordResetRepository : IPasswordResetRepository
{
    private readonly AuthDbContext _context;

    public PasswordResetRepository(AuthDbContext context)
    {
        _context = context;
    }

    public Task<PasswordReset?> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return _context.PasswordResets.FirstOrDefaultAsync(x => x.UserId == userId, ct);
    }

    public async Task UpsertAsync(PasswordReset reset, CancellationToken ct = default)
    {
        var existing = await _context.PasswordResets.FirstOrDefaultAsync(x => x.UserId == reset.UserId, ct);
        if (existing == null)
        {
            await _context.PasswordResets.AddAsync(reset, ct);
            await _context.SaveChangesAsync(ct);
            return;
        }

        existing.IsForgot = reset.IsForgot;
        existing.OneTimePasswordExpiryDate = reset.OneTimePasswordExpiryDate;
        existing.OneTimePassword = reset.OneTimePassword;
        existing.Attempt = reset.Attempt;
        existing.ResendAttempts = reset.ResendAttempts;
        existing.Token = reset.Token;
        existing.UpdatedDate = reset.UpdatedDate;

        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(PasswordReset reset, CancellationToken ct = default)
    {
        _context.PasswordResets.Remove(reset);
        await _context.SaveChangesAsync(ct);
    }
}



