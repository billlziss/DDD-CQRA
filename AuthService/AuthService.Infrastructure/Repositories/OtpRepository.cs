using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

public class OtpRepository : IOtpRepository
{
    private readonly AuthDbContext _context;

    public OtpRepository(AuthDbContext context)
    {
        _context = context;
    }

    public Task<UserOtpCheck?> GetUserMobileOtpAsync(int userId, CancellationToken ct = default)
    {
        return _context.UserOtpChecks.FirstOrDefaultAsync(x => x.UserId == userId, ct);
    }

    public async Task UpsertUserMobileOtpAsync(UserOtpCheck record, CancellationToken ct = default)
    {
        var existing = await _context.UserOtpChecks.FirstOrDefaultAsync(x => x.UserId == record.UserId, ct);
        if (existing == null)
        {
            await _context.UserOtpChecks.AddAsync(record, ct);
        }
        else
        {
            existing.Ip = record.Ip;
            existing.Otp = record.Otp;
            existing.OtpTime = record.OtpTime;
            existing.OtpLastSent = record.OtpLastSent;
            existing.OtpTries = record.OtpTries;
            existing.Status = record.Status;
            existing.VerificationAttempts = record.VerificationAttempts;
            existing.UpdatedDate = record.UpdatedDate;
        }

        await _context.SaveChangesAsync(ct);
    }

    public async Task AddUserMobileOtpHistoryAsync(UserOtpCheckHistory history, CancellationToken ct = default)
    {
        await _context.UserOtpCheckHistories.AddAsync(history, ct);
        await _context.SaveChangesAsync(ct);
    }

    public Task<EmailOtpVerification?> GetEmailOtpAsync(string email, CancellationToken ct = default)
    {
        var trimmed = (email ?? string.Empty).Trim();
        return _context.EmailOtpVerifications.FirstOrDefaultAsync(x => x.Email == trimmed, ct);
    }

    public async Task UpsertEmailOtpAsync(EmailOtpVerification record, CancellationToken ct = default)
    {
        var trimmed = (record.Email ?? string.Empty).Trim();
        var existing = await _context.EmailOtpVerifications.FirstOrDefaultAsync(x => x.Email == trimmed, ct);
        if (existing == null)
        {
            record.Email = trimmed;
            await _context.EmailOtpVerifications.AddAsync(record, ct);
        }
        else
        {
            existing.Otp = record.Otp;
            existing.IsActive = record.IsActive;
            existing.IsVerified = record.IsVerified;
            existing.RetryCount = record.RetryCount;
            existing.LastModifiedAt = record.LastModifiedAt;
        }

        await _context.SaveChangesAsync(ct);
    }
}



