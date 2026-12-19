using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using AuthService.Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _context;
    private readonly UserManager<User> _userManager;

    public UserRepository(AuthDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<User?> GetByIdAsync(UserId userId, CancellationToken ct = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId.Value, ct);
    }

    public async Task<User?> GetByIdWithContactMappingAsync(UserId userId, CancellationToken ct = default)
    {
        const int DeletedStatus = 3;

        return await _context.Users
            .Include(u => u.UserContactMapping.Where(ucm => ucm.Status != DeletedStatus))
            .FirstOrDefaultAsync(u => u.Id == userId.Value
                && u.UserContactMapping.Any(ucm => ucm.Status != DeletedStatus), ct);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        // Match datum_api behavior: filter out deleted users via UserContactMapping.Status
        // UserContactMapping.Status values: 1=Active, 2=Locked, 3=Deleted
        const int DeletedStatus = 3;

        return await _context.Users
            .Include(u => u.UserContactMapping)
            .FirstOrDefaultAsync(u => u.Email == email
                && u.UserContactMapping.Any(ucm => ucm.Status != DeletedStatus), ct);
    }

    public async Task<User?> GetByEmailWithContactMappingAsync(string email, CancellationToken ct = default)
    {
        // Get user with UserContactMapping for accessing SubscriptionTypeId and IndustryRoleId
        const int DeletedStatus = 3;

        return await _context.Users
            .Include(u => u.UserContactMapping.Where(ucm => ucm.Status != DeletedStatus))
            .FirstOrDefaultAsync(u => u.Email == email
                && u.UserContactMapping.Any(ucm => ucm.Status != DeletedStatus), ct);
    }

    public async Task<User?> GetByUserNameAsync(string userName, CancellationToken ct = default)
    {
        return await _userManager.FindByNameAsync(userName);
    }

    public async Task<IList<string>> GetRolesAsync(User user, CancellationToken ct = default)
    {
        return await _userManager.GetRolesAsync(user);
    }

    public async Task<bool> CheckPasswordAsync(User user, string password, CancellationToken ct = default)
    {
        return await _userManager.CheckPasswordAsync(user, password);
    }

    public async Task<User> InsertAsync(User user, CancellationToken ct = default)
    {
        await _context.Users.AddAsync(user, ct);
        await _context.SaveChangesAsync(ct);
        return user;
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(User user, CancellationToken ct = default)
    {
        _context.Users.Remove(user);
        await _context.SaveChangesAsync(ct);
    }
}

