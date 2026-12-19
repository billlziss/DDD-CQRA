using PropertyService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Query to get an agent by username.
/// </summary>
public class GetAgentByUsernameQuery : IRequest<Result<AgentResponseModel>>
{
    public string Username { get; set; } = string.Empty;
    public int ConfigurationId { get; set; }
}

