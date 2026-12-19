using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces;

public interface IUserVerificationRepository
{
    Task<UserVerification?> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<UserVerification> GetOrCreateAsync(int userId, int? configurationId, CancellationToken ct = default);
    Task UpdateAsync(UserVerification verification, CancellationToken ct = default);
}



