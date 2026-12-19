using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Services;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

public class AgentRepository : IAgentRepository
{
    private readonly IUserInfoService _userInfoService;
    private readonly PropertyServiceDbContext _context;

    public AgentRepository(IUserInfoService userInfoService, PropertyServiceDbContext context)
    {
        _userInfoService = userInfoService;
        _context = context;
    }

    public async Task<Agent?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var results = await _userInfoService.GetAgentsByIdsAsync(new[] { id }, ct);
        var info = results.FirstOrDefault();
        if (info == null) return null;

        var enriched = await EnrichAgentsAsync(new[] { info }, ct);
        return enriched.FirstOrDefault();
    }

    public async Task<Agent?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        var info = await _userInfoService.GetAgentByUsernameAsync(username, ct);
        if (info == null) return null;

        var enriched = await EnrichAgentsAsync(new[] { info }, ct);
        return enriched.FirstOrDefault();
    }

    public async Task<IEnumerable<Agent>> GetAgentsAsync(
        int configurationId,
        bool? orderByTitle = null,
        bool? orderAZRetail = null,
        CancellationToken ct = default)
    {
        var agentInfoList = await _userInfoService.GetAgentsByConfigurationIdAsync(
            configurationId, orderByTitle, orderAZRetail, ct);

        return await EnrichAgentsAsync(agentInfoList, ct);
    }

    public async Task<(IEnumerable<Agent> Agents, Agent? SuperAdmin)> GetAgentsChildSiteAsync(
        int configurationId,
        int? userTypeId = null,
        int? limit = null,
        bool? rikiSuperAdmin = null,
        CancellationToken ct = default)
    {
        var result = await _userInfoService.GetAgentsByChildSiteAsync(
            configurationId, userTypeId, limit, rikiSuperAdmin, ct);

        // Collect all infos to enrich in one batch
        var allInfos = result.Agents.ToList();
        if (result.SuperAdmin != null)
            allInfos.Add(result.SuperAdmin);

        var enrichedAll = (await EnrichAgentsAsync(allInfos, ct)).ToDictionary(a => a.Id);

        var agents = result.Agents
            .Where(i => enrichedAll.ContainsKey(i.Id))
            .Select(i => enrichedAll[i.Id]);

        Agent? superAdmin = result.SuperAdmin != null && enrichedAll.TryGetValue(result.SuperAdmin.Id, out var sa)
            ? sa
            : null;

        return (agents, superAdmin);
    }

    public async Task<IEnumerable<Agent>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();
        if (!idList.Any()) return Enumerable.Empty<Agent>();

        var agentInfoList = await _userInfoService.GetAgentsByIdsAsync(idList, ct);
        return await EnrichAgentsAsync(agentInfoList, ct);
    }

    private async Task<IEnumerable<Agent>> EnrichAgentsAsync(
        IEnumerable<AgentInfo> agentInfoList,
        CancellationToken ct)
    {
        var infoList = agentInfoList.ToList();
        if (!infoList.Any())
            return Enumerable.Empty<Agent>();

        var agentIds = infoList.Select(a => a.Id).ToList();

        // Load PropertyService-owned data in parallel
        var licensesTask = _context.UserLicenses
            .Where(l => agentIds.Contains(l.UserId))
            .ToListAsync(ct);

        var teamCategoriesTask = _context.UserTeamCategories
            .Include(tc => tc.TeamSubCategory)
            .Where(tc => agentIds.Contains(tc.UserId))
            .ToListAsync(ct);

        await Task.WhenAll(licensesTask, teamCategoriesTask);

        var licensesByUserId = (await licensesTask)
            .GroupBy(l => l.UserId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var teamCatsByUserId = (await teamCategoriesTask)
            .GroupBy(tc => tc.UserId)
            .ToDictionary(g => g.Key, g => g.ToList());

        return infoList.Select(info => MapToAgent(info, licensesByUserId, teamCatsByUserId));
    }

    private static Agent MapToAgent(
        AgentInfo info,
        Dictionary<int, List<UserLicense>> licensesByUserId,
        Dictionary<int, List<UserTeamCategory>> teamCatsByUserId)
    {
        UserAddressDetails? addressDetails = null;
        if (info.Street != null || info.City != null || info.WorkPhone != null || info.MobilePhone != null)
        {
            addressDetails = new UserAddressDetails
            {
                UserId = info.Id,
                Street = info.Street,
                Suite = info.Suite,
                City = info.City,
                State = info.State,
                ZipCode = info.ZipCode,
                Address = info.Address,
                Country = info.Country,
                WorkPhone = info.WorkPhone,
                MobilePhone = info.MobilePhone
            };
        }

        return new Agent
        {
            Id = info.Id,
            FirstName = info.FirstName,
            LastName = info.LastName,
            Email = info.Email,
            Title = info.Title,
            ProfileImage = info.ProfileImage,
            Username = info.Username,
            Bio = info.Bio,
            LinkedIn = info.LinkedIn,
            UserTypeId = info.UserTypeId,
            Status = info.Status,
            ConfigurationId = info.ConfigurationId,
            IsSuperAuthorizedAccount = info.IsSuperAuthorizedAccount,
            IsWebsiteVisibility = info.IsWebsiteVisibility,
            DisplayOrder = info.DisplayOrder,
            AddressDetails = addressDetails,
            Licenses = licensesByUserId.GetValueOrDefault(info.Id) ?? new List<UserLicense>(),
            TeamCategories = teamCatsByUserId.GetValueOrDefault(info.Id) ?? new List<UserTeamCategory>()
        };
    }
}
