using PropertyService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Query to get agents for child site.
/// </summary>
public class GetAgentsChildSiteQuery : IRequest<Result<AgentChildSiteResponseModel>>
{
    public int ConfigurationId { get; set; }
    public int? UserTypeId { get; set; }
    public int? Limit { get; set; }
    public bool? RikiSuperAdmin { get; set; }
}

