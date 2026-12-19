using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Handler for GetAgentsQuery.
/// </summary>
public class GetAgentsQueryHandler : IRequestHandler<GetAgentsQuery, Result<AgentListResponseModel>>
{
    private readonly IAgentRepository _agentRepository;
    private readonly ITeamSubCategoryRepository _teamSubCategoryRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GetAgentsQueryHandler> _logger;

    public GetAgentsQueryHandler(
        IAgentRepository agentRepository,
        ITeamSubCategoryRepository teamSubCategoryRepository,
        IConfiguration configuration,
        ILogger<GetAgentsQueryHandler> logger)
    {
        _agentRepository = agentRepository;
        _teamSubCategoryRepository = teamSubCategoryRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<AgentListResponseModel>> Handle(GetAgentsQuery request, CancellationToken ct)
    {
        var azureStorageCdnUrl = _configuration["AzureStorage:CdnUrl"] ?? "https://datumdoc.azureedge.net";
        var profilePicturePath = _configuration["AzureStorage:UserProfilePictureLgContainer"] ?? "datumfilecontainer/user/lg";
        var placeholderImage = "https://datumdoc.azureedge.net/datumfilecontainer/placeholders/agent-placeholder.png";

        // Performance: Fetch agents and team sub categories in parallel to avoid sequential queries
        var agentsTask = _agentRepository.GetAgentsAsync(
            request.ConfigurationId,
            request.Order,
            request.OrderAZRetail,
            ct);
        var teamSubCategoriesTask = _teamSubCategoryRepository.GetByConfigurationIdAsync(request.ConfigurationId, ct);

        await Task.WhenAll(agentsTask, teamSubCategoriesTask);

        var agents = await agentsTask;
        var teamSubCategories = (await teamSubCategoriesTask).ToList();

        // Map agents to response model
        var agentList = new List<AgentResponseModel>();
        foreach (var agent in agents)
        {
            var agentResponse = MapAgentToResponse(agent, azureStorageCdnUrl, profilePicturePath, placeholderImage);
            agentList.Add(agentResponse);
        }

        // Performance: Get all agent counts in a single batch query (prevents N+1)
        // Pass pre-fetched agent IDs so the repository doesn't need to call AuthService again
        var categoryIds = teamSubCategories.Select(c => c.Id).ToList();
        var agentIds = agents.Select(a => a.Id).ToList();
        var agentCounts = await _teamSubCategoryRepository.GetAgentCountsBatchAsync(categoryIds, agentIds, ct);

        // Map team sub categories with agent counts
        var groupList = teamSubCategories.Select(category => new TeamGroupModel
        {
            Id = category.Id,
            Name = category.Name,
            Size = agentCounts.GetValueOrDefault(category.Id, 0)
        }).ToList();

        return Result<AgentListResponseModel>.Success(new AgentListResponseModel
        {
            Group = groupList,
            Agent = agentList
        });
    }

    private AgentResponseModel MapAgentToResponse(
        Domain.Entities.Agent agent,
        string cdnUrl,
        string profilePath,
        string placeholder)
    {
        var profileImage = !string.IsNullOrEmpty(agent.ProfileImage)
            ? $"{cdnUrl}/{profilePath}/{agent.ProfileImage}"
            : placeholder;

        // Build group names and ids from team categories
        var groupNames = agent.TeamCategories?
            .Where(tc => tc.TeamSubCategory != null)
            .OrderBy(tc => tc.TeamCategoryId)
            .Select(tc => tc.TeamSubCategory!.Name)
            .ToList() ?? new List<string?>();

        var groupIds = agent.TeamCategories?
            .OrderBy(tc => tc.TeamCategoryId)
            .Select(tc => tc.TeamCategoryId.ToString())
            .ToList() ?? new List<string>();

        return new AgentResponseModel
        {
            Id = agent.Id,
            FirstName = agent.FirstName,
            LastName = agent.LastName,
            Email = agent.Email,
            Title = agent.Title,
            ProfileImage = profileImage,
            Username = agent.Username,
            Bio = agent.Bio,
            LinkedIn = agent.LinkedIn,
            Street = agent.AddressDetails?.Street,
            Suite = agent.AddressDetails?.Suite,
            City = agent.AddressDetails?.City,
            State = agent.AddressDetails?.State,
            ZipCode = agent.AddressDetails?.ZipCode,
            Address = agent.AddressDetails?.Address,
            Country = agent.AddressDetails?.Country,
            WorkPhone = agent.AddressDetails?.WorkPhone,
            MobilePhone = agent.AddressDetails?.MobilePhone,
            GroupName = string.Join(",", groupNames.Where(n => n != null)),
            GroupId = string.Join(",", groupIds),
            Licenses = agent.Licenses?.Select(l => new UserLicenseModel
            {
                UserId = l.UserId,
                State = l.State,
                Text = l.Text
            }).ToList() ?? new List<UserLicenseModel>()
        };
    }
}

