using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Handler for GetAgentByUsernameQuery.
/// </summary>
public class GetAgentByUsernameQueryHandler : IRequestHandler<GetAgentByUsernameQuery, Result<AgentResponseModel>>
{
    private readonly IAgentRepository _agentRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GetAgentByUsernameQueryHandler> _logger;

    public GetAgentByUsernameQueryHandler(
        IAgentRepository agentRepository,
        IConfiguration configuration,
        ILogger<GetAgentByUsernameQueryHandler> logger)
    {
        _agentRepository = agentRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<AgentResponseModel>> Handle(GetAgentByUsernameQuery request, CancellationToken ct)
    {
        var azureStorageCdnUrl = _configuration["AzureStorage:CdnUrl"] ?? "https://datumdoc.azureedge.net";
        var profilePicturePath = _configuration["AzureStorage:UserProfilePictureLgContainer"] ?? "datumfilecontainer/user/lg";
        var placeholderImage = "https://datumdoc.azureedge.net/datumfilecontainer/placeholders/agent-placeholder.png";

        var agent = await _agentRepository.GetByUsernameAsync(request.Username, ct);

        if (agent == null)
        {
            _logger.LogWarning("Agent not found: Username={Username}", request.Username);
            return Result<AgentResponseModel>.NotFound("Agent is not found. Please try again");
        }

        var profileImage = !string.IsNullOrEmpty(agent.ProfileImage)
            ? $"{azureStorageCdnUrl}/{profilePicturePath}/{agent.ProfileImage}"
            : placeholderImage;

        var response = new AgentResponseModel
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
            TeamSubCategoryName = agent.TeamCategories?.FirstOrDefault()?.TeamSubCategory?.Name,
            Licenses = agent.Licenses?.Select(l => new UserLicenseModel
            {
                UserId = l.UserId,
                State = l.State,
                Text = l.Text
            }).ToList() ?? new List<UserLicenseModel>()
        };

        return Result<AgentResponseModel>.Success(response);
    }
}

