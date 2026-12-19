using ConfigurationService.Application.Models;
using Datum.Shared.Api;

namespace ConfigurationService.Application.Services;

/// <summary>
/// Handles configuration write operations (activate, add-page).
/// Encapsulates DB writes, cache eviction, and rate-limiting in one place.
/// </summary>
public interface IConfigurationCommandService
{
    Task<Result<ConfigurationInfo>> ActivateAsync(string activationKey, string siteUrl, CancellationToken ct = default);
    Task<Result<bool>> AddPageAsync(string activationKey, string? siteUrl, CancellationToken ct = default);
}
