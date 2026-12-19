using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces;

public interface IUserAddressDetailsRepository
{
    Task<UserAddressDetails?> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task UpsertAsync(UserAddressDetails details, CancellationToken ct = default);
}



