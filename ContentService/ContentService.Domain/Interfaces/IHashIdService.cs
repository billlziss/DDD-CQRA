namespace ContentService.Domain.Interfaces;

/// <summary>
/// Service for encoding and decoding HashIds.
/// Matches PHP Hashids implementation with custom alphabet and separators.
/// </summary>
public interface IHashIdService
{
    /// <summary>
    /// Encodes an integer ID to a HashId string.
    /// </summary>
    string Encode(int id, int minHashLength = 0);

    /// <summary>
    /// Decodes a HashId string to an integer ID.
    /// </summary>
    int? Decode(string hashId);
}

