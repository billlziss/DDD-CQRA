using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces;

public interface IOtpRepository
{
    Task<UserOtpCheck?> GetUserMobileOtpAsync(int userId, CancellationToken ct = default);
    Task UpsertUserMobileOtpAsync(UserOtpCheck record, CancellationToken ct = default);
    Task AddUserMobileOtpHistoryAsync(UserOtpCheckHistory history, CancellationToken ct = default);

    Task<EmailOtpVerification?> GetEmailOtpAsync(string email, CancellationToken ct = default);
    Task UpsertEmailOtpAsync(EmailOtpVerification record, CancellationToken ct = default);
}



