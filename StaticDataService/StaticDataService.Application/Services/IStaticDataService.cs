using Datum.Shared.Api;
using StaticDataService.Application.Models;

namespace StaticDataService.Application.Services;

public interface IStaticDataService
{
    Task<Result<StaticDataResponseModel>> GetStaticDataAsync(CancellationToken ct = default);
    Task<Result<RegionCriteriaResponseModel>> GetRegionCriteriaAsync(List<int>? regionIds, CancellationToken ct = default);
}
