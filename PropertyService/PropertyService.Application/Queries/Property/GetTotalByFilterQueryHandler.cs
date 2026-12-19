using Datum.Shared.Api;
using Datum.Shared.Application;
using PropertyService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting total count of properties matching filter criteria.
/// </summary>
public class GetTotalByFilterQueryHandler : IRequestHandler<GetTotalByFilterQuery, Result<int>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetTotalByFilterQueryHandler> _logger;

    public GetTotalByFilterQueryHandler(
        IPropertyRepository propertyRepository,
        ILogger<GetTotalByFilterQueryHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<int>> Handle(GetTotalByFilterQuery request, CancellationToken ct)
    {
        try
        {
            // TODO: Implement advanced filtering logic in repository
            // For now, return basic count
            var count = await _propertyRepository.GetTotalByFilterAsync(
                request.ConfigurationId,
                request.PropertyStatusId,
                request.EntityStatusId,
                request.IsFeatured,
                ct);

            return Result<int>.Success(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting total count by filter");
            return Result<int>.Failure("Failed to get total count");
        }
    }
}

