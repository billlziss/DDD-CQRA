using Datum.Shared.Api;
using Datum.Shared.Application;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get a property by GUID.
/// </summary>
public class GetPropertyByGuidQuery : IRequest<Result<PropertyResponseModel>>
{
    public string Guid { get; set; } = string.Empty;
}

