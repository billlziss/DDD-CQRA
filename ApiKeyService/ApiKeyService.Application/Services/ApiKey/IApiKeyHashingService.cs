namespace ApiKeyService.Application.Services;

/// <summary>
/// Abstraction for API key hashing operations.
/// This is an infrastructure concern (cryptography) defined in the Application layer
/// so that both Application and Infrastructure can depend on it.
/// </summary>
public interface IApiKeyHashingService
{
    /// <summary>
    /// Gets a cached hash or computes a new Argon2id hash for the given plaintext key.
    /// </summary>
    Task<string> GetOrComputeHashAsync(string plaintextKey, CancellationToken ct = default);

    /// <summary>
    /// Generates a cryptographically secure random API key.
    /// </summary>
    string GenerateSecureKey();
}
