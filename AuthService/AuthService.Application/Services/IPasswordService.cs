using AuthService.Domain.Entities;

namespace AuthService.Application.Services;

/// <summary>
/// Service for password verification and hashing operations.
/// Supports multiple hash algorithms for backward compatibility with legacy systems.
/// </summary>
public interface IPasswordService
{
    /// <summary>
    /// Verifies a password against the stored hash.
    /// </summary>
    /// <param name="user">The user whose password to verify</param>
    /// <param name="password">The plaintext password to verify</param>
    /// <returns>True if password is valid, false otherwise</returns>
    Task<PasswordVerificationResult> VerifyPasswordAsync(User user, string password, CancellationToken ct = default);

    /// <summary>
    /// Hashes a password using the current secure algorithm (ASP.NET Core Identity password hasher).
    /// </summary>
    /// <param name="user">The user for whom the password is being hashed</param>
    /// <param name="password">The plaintext password to hash</param>
    /// <returns>The hashed password</returns>
    string HashPassword(User user, string password);

    /// <summary>
    /// Hashes a password using MD5 (for legacy compatibility).
    /// Note: This is only for backward compatibility with existing systems.
    /// </summary>
    /// <param name="password">The plaintext password to hash</param>
    /// <returns>The MD5 hashed password</returns>
    string HashMd5Password(string password);

    /// <summary>
    /// Migrates a user's password from legacy hash to secure hash.
    /// Should be called after successful legacy password verification.
    /// </summary>
    Task MigratePasswordAsync(User user, string newHash, CancellationToken ct = default);
}

/// <summary>
/// Result of password verification including migration status.
/// </summary>
public class PasswordVerificationResult
{
    public bool IsValid { get; init; }
    public bool RequiresMigration { get; init; }
    public string? MigratedHash { get; init; }

    public static PasswordVerificationResult Success() => new() { IsValid = true };
    public static PasswordVerificationResult SuccessWithMigration(string newHash) => new()
    {
        IsValid = true,
        RequiresMigration = true,
        MigratedHash = newHash
    };
    public static PasswordVerificationResult Failed() => new() { IsValid = false };
}

