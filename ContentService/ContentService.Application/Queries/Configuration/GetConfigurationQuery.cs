using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Configuration;

/// <summary>
/// Query to get site configuration.
/// </summary>
public class GetConfigurationQuery : IRequest<Result<ConfigurationResponseModel>>
{
    public int ConfigurationId { get; set; }
}
