using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

public class UserAddressDetailsRepository : IUserAddressDetailsRepository
{
    private readonly AuthDbContext _context;

    public UserAddressDetailsRepository(AuthDbContext context)
    {
        _context = context;
    }

    public Task<UserAddressDetails?> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return _context.UserAddressDetails.FirstOrDefaultAsync(x => x.UserId == userId, ct);
    }

    public async Task UpsertAsync(UserAddressDetails details, CancellationToken ct = default)
    {
        var existing = await _context.UserAddressDetails.FirstOrDefaultAsync(x => x.UserId == details.UserId, ct);
        if (existing == null)
        {
            await _context.UserAddressDetails.AddAsync(details, ct);
            await _context.SaveChangesAsync(ct);
            return;
        }

        existing.MobilePhone = details.MobilePhone;
        existing.WorkPhone = details.WorkPhone;
        existing.Street = details.Street;
        existing.Suite = details.Suite;
        existing.City = details.City;
        existing.State = details.State;
        existing.ZipCode = details.ZipCode;
        existing.Address = details.Address;
        existing.Country = details.Country;

        await _context.SaveChangesAsync(ct);
    }
}



