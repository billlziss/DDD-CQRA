using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces;

public interface IUserContactMappingRepository
{
    Task<UserContactMapping?> GetLatestByUserIdAsync(int userId, CancellationToken ct = default);
    Task UpdateAsync(UserContactMapping mapping, CancellationToken ct = default);
}



