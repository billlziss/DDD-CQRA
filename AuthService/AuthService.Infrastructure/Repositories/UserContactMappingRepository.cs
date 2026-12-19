using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

public class UserContactMappingRepository : IUserContactMappingRepository
{
    private readonly AuthDbContext _context;

    public UserContactMappingRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task<UserContactMapping?> GetLatestByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.UserContactMappings
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.UserTypeId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task UpdateAsync(UserContactMapping mapping, CancellationToken ct = default)
    {
        _context.UserContactMappings.Update(mapping);
        await _context.SaveChangesAsync(ct);
    }
}



