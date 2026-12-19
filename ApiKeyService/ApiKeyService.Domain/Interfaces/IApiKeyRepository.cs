using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Domain.Interfaces;

public interface IApiKeyRepository
{
    Task<ApiKey?> GetByIdAsync(ApiKeyId id, CancellationToken ct = default);
    Task<ApiKey?> GetByKeyHashAsync(string keyHash, CancellationToken ct = default);
    Task<List<ApiKey>> GetByUserIdAsync(UserId userId, CancellationToken ct = default);
    Task<ApiKey> InsertAsync(ApiKey apiKey, CancellationToken ct = default);
    Task UpdateAsync(ApiKey apiKey, CancellationToken ct = default);
    Task DeleteAsync(ApiKey apiKey, CancellationToken ct = default);
    Task BulkUpdateLastUsedAsync(Dictionary<int, DateTime> updates, CancellationToken ct = default);
}
