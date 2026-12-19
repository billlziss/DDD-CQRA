using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Handler for GetAgentsChildSiteQuery.
/// </summary>
public class GetAgentsChildSiteQueryHandler : IRequestHandler<GetAgentsChildSiteQuery, Result<AgentChildSiteResponseModel>>
{
    private readonly IAgentRepository _agentRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GetAgentsChildSiteQueryHandler> _logger;

    public GetAgentsChildSiteQueryHandler(
        IAgentRepository agentRepository,
        IConfiguration configuration,
        ILogger<GetAgentsChildSiteQueryHandler> logger)
    {
        _agentRepository = agentRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<AgentChildSiteResponseModel>> Handle(GetAgentsChildSiteQuery request, CancellationToken ct)
    {
        var azureStorageCdnUrl = _configuration["AzureStorage:CdnUrl"] ?? "https://datumdoc.azureedge.net";
        var profilePicturePath = _configuration["AzureStorage:UserProfilePictureLgContainer"] ?? "datumfilecontainer/user/lg";
        var placeholderImage = "https://datumdoc.azureedge.net/datumfilecontainer/placeholders/agent-placeholder.png";

        var (agents, superAdmin) = await _agentRepository.GetAgentsChildSiteAsync(
            request.ConfigurationId,
            request.UserTypeId,
            request.Limit,
            request.RikiSuperAdmin,
            ct);

        var agentList = agents.Select(agent => MapAgentToResponse(agent, azureStorageCdnUrl, profilePicturePath, placeholderImage)).ToList();

        AgentResponseModel? superAdminResponse = null;
        if (superAdmin != null)
        {
            superAdminResponse = MapAgentToResponse(superAdmin, azureStorageCdnUrl, profilePicturePath, placeholderImage);
        }

        return Result<AgentChildSiteResponseModel>.Success(new AgentChildSiteResponseModel
        {
            Data = agentList,
            SuperAdmin = superAdminResponse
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
            GroupName = agent.TeamCategories?.FirstOrDefault()?.TeamSubCategory?.Name,
            GroupId = agent.TeamCategories?.FirstOrDefault()?.TeamCategoryId.ToString(),
            Licenses = agent.Licenses?.Select(l => new UserLicenseModel
            {
                UserId = l.UserId,
                State = l.State,
                Text = l.Text
            }).ToList() ?? new List<UserLicenseModel>()
        };
    }
}

