using System.Security.Cryptography;
using System.Text;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Services;

/// <summary>
/// Implementation of password verification and hashing operations.
/// Handles legacy MD5 passwords with automatic migration to the ASP.NET Core Identity password hasher.
/// </summary>
public class PasswordService : IPasswordService
{
    private readonly IUserRepository _userRepository;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<PasswordService> _logger;

    public PasswordService(
        IUserRepository userRepository,
        UserManager<User> userManager,
        ILogger<PasswordService> logger)
    {
        _userRepository = userRepository;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<PasswordVerificationResult> VerifyPasswordAsync(User user, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(password))
        {
            return PasswordVerificationResult.Failed();
        }

        // Since PasswordHashType column may not exist yet, try MD5 first (legacy format)
        // Most passwords in the old database are MD5
        if (user.PasswordHash != null)
        {
            // Try MD5 verification first (legacy passwords)
            if (VerifyMd5Password(password, user.PasswordHash))
            {
                // Password valid but needs migration to the current Identity hash algorithm
                var newHash = HashPassword(user, password);
                _logger.LogInformation(
                    "User {UserId} has legacy MD5 password that needs migration",
                    user.Id);
                return PasswordVerificationResult.SuccessWithMigration(newHash);
            }

            // Try BCrypt verification (new passwords)
            try
            {
                var isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
                if (isValid)
                {
                    return PasswordVerificationResult.Success();
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "BCrypt verification failed for user {UserId}, trying Identity", user.Id);
            }
        }

        // Fall back to Identity password verification
        var identityResult = await _userManager.CheckPasswordAsync(user, password);
        return identityResult
            ? PasswordVerificationResult.Success()
            : PasswordVerificationResult.Failed();
    }

    public string HashPassword(User user, string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Password cannot be null or empty", nameof(password));
        }

        // Use ASP.NET Core Identity password hasher (same as datum_api)
        return _userManager.PasswordHasher.HashPassword(user, password);
    }

    public async Task MigratePasswordAsync(User user, string newHash, CancellationToken ct = default)
    {
        user.MigratePassword(newHash);
        await _userRepository.UpdateAsync(user, ct);

        _logger.LogInformation(
            "Successfully migrated password for user {UserId} from MD5 to Identity password hasher format",
            user.Id);
    }

    public string HashMd5Password(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Password cannot be null or empty", nameof(password));
        }

        // Match old app format: ToString("x2") produces lowercase hex (e.g., "a1b2c3")
        using var md5 = MD5.Create();
        var inputBytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = md5.ComputeHash(inputBytes);
        
        // Use same format as old app: ToString("x2") for lowercase hex
        var sb = new StringBuilder();
        foreach (var b in hashBytes)
        {
            sb.Append(b.ToString("x2"));
        }
        return sb.ToString();
    }

    private static bool VerifyMd5Password(string password, string? storedHash)
    {
        if (string.IsNullOrEmpty(storedHash))
            return false;

        // Match old app format: ToString("x2") produces lowercase hex (e.g., "a1b2c3")
        // Convert.ToHexString() produces uppercase, so we use StringBuilder with "x2" format instead
        using var md5 = MD5.Create();
        var inputBytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = md5.ComputeHash(inputBytes);
        
        // Use same format as old app: ToString("x2") for lowercase hex
        var sb = new StringBuilder();
        foreach (var b in hashBytes)
        {
            sb.Append(b.ToString("x2"));
        }
        var computedHash = sb.ToString();

        return computedHash.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
    }
}

