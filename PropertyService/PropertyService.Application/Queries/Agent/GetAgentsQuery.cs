using PropertyService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Query to get all agents for a configuration.
/// </summary>
public class GetAgentsQuery : IRequest<Result<AgentListResponseModel>>
{
    public int ConfigurationId { get; set; }
    public bool? Order { get; set; }
    public bool? OrderAZRetail { get; set; }
}

