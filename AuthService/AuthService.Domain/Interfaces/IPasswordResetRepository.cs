using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces;

public interface IPasswordResetRepository
{
    Task<PasswordReset?> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task UpsertAsync(PasswordReset reset, CancellationToken ct = default);
    Task DeleteAsync(PasswordReset reset, CancellationToken ct = default);
}



