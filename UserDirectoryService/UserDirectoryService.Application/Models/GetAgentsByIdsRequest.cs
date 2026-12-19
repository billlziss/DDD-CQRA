namespace UserDirectoryService.Application.Models;

/// <summary>
/// Request model for getting multiple agents by user IDs.
/// </summary>
public sealed class GetAgentsByIdsRequest
{
    public IEnumerable<int> UserIds { get; set; } = Enumerable.Empty<int>();
}
