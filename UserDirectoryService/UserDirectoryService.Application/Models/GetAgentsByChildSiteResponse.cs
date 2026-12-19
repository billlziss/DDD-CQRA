namespace UserDirectoryService.Application.Models;

/// <summary>
/// Response model for the get-agents-by-child-site endpoint.
/// </summary>
public sealed class GetAgentsByChildSiteResponse
{
    public IEnumerable<AgentDto> Agents { get; set; } = Enumerable.Empty<AgentDto>();
    public AgentDto? SuperAdmin { get; set; }
}
