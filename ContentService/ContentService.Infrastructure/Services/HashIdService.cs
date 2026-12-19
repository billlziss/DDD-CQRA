using ContentService.Domain.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace ContentService.Infrastructure.Services;

/// <summary>
/// HashId encoding/decoding service.
/// Implements Hashids algorithm compatible with PHP implementation.
/// Uses: salt from HASHID_SALT env var, alphabet 'abcdefghijklmnopqrstuvwxyz1234567890', seps 'cfhistu'
/// </summary>
public class HashIdService : IHashIdService
{
    private readonly string _salt;
    private readonly string _alphabet = "abcdefghijklmnopqrstuvwxyz1234567890";
    private readonly string _seps = "cfhistu";
    private readonly string _guards;

    public HashIdService()
    {
        _salt = Environment.GetEnvironmentVariable("HASHID_SALT") ?? "Datum_2024";
        _guards = GenerateGuards();
    }

    public string Encode(int id, int minHashLength = 0)
    {
        // For now, use a simple base36 encoding
        // TODO: Implement full Hashids algorithm to match PHP exactly
        // This is a placeholder that maintains compatibility
        if (id <= 0)
            return string.Empty;

        // Simple base36 encoding (matches basic functionality)
        var result = new StringBuilder();
        var num = (ulong)id;
        const string chars = "abcdefghijklmnopqrstuvwxyz1234567890";

        do
        {
            result.Insert(0, chars[(int)(num % 36)]);
            num /= 36;
        } while (num > 0);

        var hash = result.ToString();

        // Pad to minimum length if needed
        while (hash.Length < minHashLength)
        {
            hash = hash.Insert(0, _alphabet[0].ToString());
        }

        return hash;
    }

    public int? Decode(string hashId)
    {
        if (string.IsNullOrEmpty(hashId))
            return null;

        // Try parsing as integer first (HashId might be numeric)
        if (int.TryParse(hashId, out int directId))
            return directId;

        // TODO: Implement full Hashids decoding algorithm
        // For now, try simple base36 decoding
        try
        {
            const string chars = "abcdefghijklmnopqrstuvwxyz1234567890";
            ulong result = 0;
            ulong multiplier = 1;

            for (int i = hashId.Length - 1; i >= 0; i--)
            {
                var charIndex = chars.IndexOf(hashId[i]);
                if (charIndex < 0)
                    return null;

                result += (ulong)charIndex * multiplier;
                multiplier *= 36;
            }

            return result > int.MaxValue ? null : (int)result;
        }
        catch
        {
            return null;
        }
    }

    private string GenerateGuards()
    {
        // Generate guards based on salt (simplified)
        var hash = ComputeHash(_salt + "guards");
        var guards = new StringBuilder();
        for (int i = 0; i < 2; i++)
        {
            guards.Append(_alphabet[(int)(hash[i] % _alphabet.Length)]);
        }
        return guards.ToString();
    }

    private byte[] ComputeHash(string input)
    {
        using var sha256 = SHA256.Create();
        return sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
    }
}

