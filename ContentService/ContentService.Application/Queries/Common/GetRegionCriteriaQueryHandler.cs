using ContentService.Application.Models;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Queries.Common;

/// <summary>
/// Handler for GetRegionCriteriaQuery.
/// Returns acquisition criteria types with subtypes filtered by region.
/// Matches datum_child_api getStateCityBaseOnPrefferedRegion endpoint.
/// </summary>
public class GetRegionCriteriaQueryHandler : IRequestHandler<GetRegionCriteriaQuery, Result<RegionCriteriaResponseModel>>
{
    private readonly IStaticDataRepository _staticDataRepository;
    private readonly ILogger<GetRegionCriteriaQueryHandler> _logger;

    // ModuleId 2 = Contact states (states/cities for contact preferences)
    private const int ContactStatesModuleId = 2;

    public GetRegionCriteriaQueryHandler(
        IStaticDataRepository staticDataRepository,
        ILogger<GetRegionCriteriaQueryHandler> logger)
    {
        _staticDataRepository = staticDataRepository;
        _logger = logger;
    }

    public async Task<Result<RegionCriteriaResponseModel>> Handle(GetRegionCriteriaQuery request, CancellationToken ct)
    {
        // Filter RegionIds: if RegionIds is not empty and doesn't include 117, filter by RegionIds
        // If RegionIds includes 117 or is empty, return all (no filtering)
        List<int>? regionIdsToFilter = null;
        if (request.RegionIds != null && request.RegionIds.Any() && !request.RegionIds.Contains(117))
        {
            regionIdsToFilter = request.RegionIds;
        }

        _logger.LogInformation("GetRegionCriteriaQuery: ModuleId={ModuleId}, RegionIds={RegionIds}, Filtering={Filtering}",
            ContactStatesModuleId,
            request.RegionIds != null ? string.Join(",", request.RegionIds) : "null",
            regionIdsToFilter != null ? string.Join(",", regionIdsToFilter) : "all");

        var acquisitionTypes = await _staticDataRepository.GetAcquisitionCriteriaTypesWithSubTypesByRegionsAsync(
            ContactStatesModuleId,
            regionIdsToFilter,
            ct);

        var response = new RegionCriteriaResponseModel
        {
            Data = acquisitionTypes.Select(t => new AcquisitionCriteriaTypeDto
            {
                Id = t.Id,
                Name = t.Name,
                ModuleId = t.ModuleId,
                RegionId = t.RegionId,
                Status = t.Status,
                SubTypes = t.SubTypes.Select(s => new AcquisitionCriteriaSubTypeDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    AcquisitionTypeId = s.AcquisitionTypeId,
                    Status = s.Status
                }).ToList()
            }).ToList()
        };

        _logger.LogInformation("GetRegionCriteriaQuery completed: {Count} acquisition criteria types returned",
            response.Data.Count);

        // TODO: Add user acquisition criteria if user is authenticated
        // This requires user context to be passed from controller
        // For now, return empty acquisition object to match PHP structure
        response.Acquisition = new UserAcquisitionCriteriaDto();

        return Result<RegionCriteriaResponseModel>.Success(response);
    }
}
