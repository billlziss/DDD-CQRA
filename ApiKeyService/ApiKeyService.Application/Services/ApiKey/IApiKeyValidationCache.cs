using ApiKeyService.Application.Models.Auth;

namespace ApiKeyService.Application.Services;

public interface IApiKeyValidationCache
{
    bool TryGetValidationResult(string keyHash, out ApiKeyValidationResult? result);
    void SetValidationResult(string keyHash, int apiKeyId, ApiKeyValidationResult result);
    void InvalidateByApiKeyId(int apiKeyId);
    void Remove(string keyHash);
}
