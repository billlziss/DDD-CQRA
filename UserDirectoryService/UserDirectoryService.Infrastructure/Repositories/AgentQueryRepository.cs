using Microsoft.EntityFrameworkCore;
using UserDirectoryService.Application.Interfaces;
using UserDirectoryService.Application.Models;
using UserDirectoryService.Infrastructure.Context;

namespace UserDirectoryService.Infrastructure.Repositories;

/// <summary>
/// Repository for querying agent data from shared datum_api database tables.
/// Joins Users + UserContactMapping + UserAddressDetails.
/// </summary>
public class AgentQueryRepository : IAgentQueryRepository
{
    private readonly UserDirectoryDbContext _context;

    // Excluded user IDs (from original PHP code)
    private static readonly int[] ExcludedUserIds = { 4114, 5235, 3953, 3704, 4956, 4957 };

    public AgentQueryRepository(UserDirectoryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AgentDto>> GetByConfigurationIdAsync(
        int configurationId,
        bool? orderByTitle = null,
        bool? orderAZRetail = null,
        CancellationToken ct = default)
    {
        var query = from u in _context.Users
                    join ucm in _context.UserContactMappings on u.Id equals ucm.UserId
                    join uad in _context.UserAddressDetails on u.Id equals uad.UserId into addrGroup
                    from addr in addrGroup.DefaultIfEmpty()
                    where ucm.ConfigurationId == configurationId
                        && ucm.Status == 1
                        && ucm.UserTypeId != 4
                        && u.IsSuperAuthorizedAccount != true
                        && !ExcludedUserIds.Contains(u.Id)
                        && u.IsWebsiteVisibility == true
                    select new AgentDto
                    {
                        Id = u.Id,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Email = u.Email,
                        Title = u.Title,
                        ProfileImage = u.ProfileImage,
                        Username = u.UserName,
                        Bio = u.Bio,
                        LinkedIn = u.LinkedIn,
                        UserTypeId = ucm.UserTypeId,
                        Status = ucm.Status,
                        ConfigurationId = ucm.ConfigurationId,
                        IsSuperAuthorizedAccount = u.IsSuperAuthorizedAccount,
                        IsWebsiteVisibility = u.IsWebsiteVisibility,
                        DisplayOrder = u.DisplayOrder,
                        Street = addr != null ? addr.Street : null,
                        Suite = addr != null ? addr.Suite : null,
                        City = addr != null ? addr.City : null,
                        State = addr != null ? addr.State : null,
                        ZipCode = addr != null ? addr.ZipCode : null,
                        Address = addr != null ? addr.Address : null,
                        Country = addr != null ? addr.Country : null,
                        WorkPhone = addr != null ? addr.WorkPhone : null,
                        MobilePhone = addr != null ? addr.MobilePhone : null
                    };

        if (orderAZRetail == true)
        {
            query = query.OrderBy(a => a.DisplayOrder == null ? 1 : 0)
                         .ThenBy(a => a.DisplayOrder);
        }
        else
        {
            query = query.OrderBy(a => a.LastName);
        }

        return await query.ToListAsync(ct);
    }

    public async Task<(IEnumerable<AgentDto> Agents, AgentDto? SuperAdmin)> GetByChildSiteAsync(
        int configurationId,
        int? userTypeId = null,
        int? limit = null,
        bool? rikiSuperAdmin = null,
        CancellationToken ct = default)
    {
        var baseQuery = from u in _context.Users
                        join ucm in _context.UserContactMappings on u.Id equals ucm.UserId
                        join uad in _context.UserAddressDetails on u.Id equals uad.UserId into addrGroup
                        from addr in addrGroup.DefaultIfEmpty()
                        where ucm.Status == 1
                            && ucm.ConfigurationId == configurationId
                            && u.IsSuperAuthorizedAccount != true
                            && u.IsWebsiteVisibility == true
                        select new AgentDto
                        {
                            Id = u.Id,
                            FirstName = u.FirstName,
                            LastName = u.LastName,
                            Email = u.Email,
                            Title = u.Title,
                            ProfileImage = u.ProfileImage,
                            Username = u.UserName,
                            Bio = u.Bio,
                            LinkedIn = u.LinkedIn,
                            UserTypeId = ucm.UserTypeId,
                            Status = ucm.Status,
                            ConfigurationId = ucm.ConfigurationId,
                            IsSuperAuthorizedAccount = u.IsSuperAuthorizedAccount,
                            IsWebsiteVisibility = u.IsWebsiteVisibility,
                            DisplayOrder = u.DisplayOrder,
                            Street = addr != null ? addr.Street : null,
                            Suite = addr != null ? addr.Suite : null,
                            City = addr != null ? addr.City : null,
                            State = addr != null ? addr.State : null,
                            ZipCode = addr != null ? addr.ZipCode : null,
                            Address = addr != null ? addr.Address : null,
                            Country = addr != null ? addr.Country : null,
                            WorkPhone = addr != null ? addr.WorkPhone : null,
                            MobilePhone = addr != null ? addr.MobilePhone : null
                        };

        IQueryable<AgentDto> filteredQuery;
        if (userTypeId.HasValue && userTypeId.Value != 0)
        {
            filteredQuery = baseQuery.Where(a => a.UserTypeId == 1);
        }
        else
        {
            filteredQuery = baseQuery.Where(a => a.UserTypeId != 4 && a.UserTypeId != 1);
        }

        filteredQuery = filteredQuery.OrderBy(a => a.LastName);

        IEnumerable<AgentDto> agents;
        if (limit.HasValue && limit.Value > 0)
        {
            agents = await filteredQuery.Take(limit.Value).ToListAsync(ct);
        }
        else
        {
            agents = await filteredQuery.ToListAsync(ct);
        }

        AgentDto? superAdmin = null;
        if (rikiSuperAdmin == true)
        {
            superAdmin = await (from u in _context.Users
                                join ucm in _context.UserContactMappings on u.Id equals ucm.UserId
                                join uad in _context.UserAddressDetails on u.Id equals uad.UserId into addrGroup
                                from addr in addrGroup.DefaultIfEmpty()
                                where ucm.UserTypeId == 1
                                    && ucm.Status == 1
                                    && ucm.ConfigurationId == configurationId
                                    && u.IsSuperAuthorizedAccount != true
                                    && u.IsWebsiteVisibility == true
                                orderby u.LastName
                                select new AgentDto
                                {
                                    Id = u.Id,
                                    FirstName = u.FirstName,
                                    LastName = u.LastName,
                                    Email = u.Email,
                                    Title = u.Title,
                                    ProfileImage = u.ProfileImage,
                                    Username = u.UserName,
                                    Bio = u.Bio,
                                    LinkedIn = u.LinkedIn,
                                    UserTypeId = ucm.UserTypeId,
                                    Status = ucm.Status,
                                    ConfigurationId = ucm.ConfigurationId,
                                    IsSuperAuthorizedAccount = u.IsSuperAuthorizedAccount,
                                    IsWebsiteVisibility = u.IsWebsiteVisibility,
                                    DisplayOrder = u.DisplayOrder,
                                    Street = addr != null ? addr.Street : null,
                                    Suite = addr != null ? addr.Suite : null,
                                    City = addr != null ? addr.City : null,
                                    State = addr != null ? addr.State : null,
                                    ZipCode = addr != null ? addr.ZipCode : null,
                                    Address = addr != null ? addr.Address : null,
                                    Country = addr != null ? addr.Country : null,
                                    WorkPhone = addr != null ? addr.WorkPhone : null,
                                    MobilePhone = addr != null ? addr.MobilePhone : null
                                }).FirstOrDefaultAsync(ct);
        }

        return (agents, superAdmin);
    }

    public async Task<AgentDto?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        return await (from u in _context.Users
                      join ucm in _context.UserContactMappings on u.Id equals ucm.UserId
                      join uad in _context.UserAddressDetails on u.Id equals uad.UserId into addrGroup
                      from addr in addrGroup.DefaultIfEmpty()
                      where u.UserName == username && ucm.Status != 3
                      select new AgentDto
                      {
                          Id = u.Id,
                          FirstName = u.FirstName,
                          LastName = u.LastName,
                          Email = u.Email,
                          Title = u.Title,
                          ProfileImage = u.ProfileImage,
                          Username = u.UserName,
                          Bio = u.Bio,
                          LinkedIn = u.LinkedIn,
                          UserTypeId = ucm.UserTypeId,
                          Status = ucm.Status,
                          ConfigurationId = ucm.ConfigurationId,
                          IsSuperAuthorizedAccount = u.IsSuperAuthorizedAccount,
                          IsWebsiteVisibility = u.IsWebsiteVisibility,
                          DisplayOrder = u.DisplayOrder,
                          Street = addr != null ? addr.Street : null,
                          Suite = addr != null ? addr.Suite : null,
                          City = addr != null ? addr.City : null,
                          State = addr != null ? addr.State : null,
                          ZipCode = addr != null ? addr.ZipCode : null,
                          Address = addr != null ? addr.Address : null,
                          Country = addr != null ? addr.Country : null,
                          WorkPhone = addr != null ? addr.WorkPhone : null,
                          MobilePhone = addr != null ? addr.MobilePhone : null
                      }).FirstOrDefaultAsync(ct);
    }

    public async Task<IEnumerable<AgentDto>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();
        if (!idList.Any())
            return Enumerable.Empty<AgentDto>();

        return await (from u in _context.Users
                      join uad in _context.UserAddressDetails on u.Id equals uad.UserId into addrGroup
                      from addr in addrGroup.DefaultIfEmpty()
                      where idList.Contains(u.Id)
                      select new AgentDto
                      {
                          Id = u.Id,
                          FirstName = u.FirstName,
                          LastName = u.LastName,
                          Email = u.Email,
                          Title = u.Title,
                          ProfileImage = u.ProfileImage,
                          Username = u.UserName,
                          Bio = u.Bio,
                          LinkedIn = u.LinkedIn,
                          IsSuperAuthorizedAccount = u.IsSuperAuthorizedAccount,
                          IsWebsiteVisibility = u.IsWebsiteVisibility,
                          DisplayOrder = u.DisplayOrder,
                          Street = addr != null ? addr.Street : null,
                          Suite = addr != null ? addr.Suite : null,
                          City = addr != null ? addr.City : null,
                          State = addr != null ? addr.State : null,
                          ZipCode = addr != null ? addr.ZipCode : null,
                          Address = addr != null ? addr.Address : null,
                          Country = addr != null ? addr.Country : null,
                          WorkPhone = addr != null ? addr.WorkPhone : null,
                          MobilePhone = addr != null ? addr.MobilePhone : null
                      }).ToListAsync(ct);
    }

    public async Task<IEnumerable<int>> GetAdminUserIdsAsync(int configurationId, CancellationToken ct = default)
    {
        return await _context.Users
            .Where(u => u.ConfigurationId == configurationId
                && u.AdminTypeId == 1
                && u.EntityStatusId == 1)
            .Select(u => u.Id)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<int>> GetRecentlyModifiedUserIdsAsync(int sinceMinutes, CancellationToken ct = default)
    {
        var ids = new List<int>();
        // Use a dedicated connection rather than borrowing EF's shared connection,
        // which would cause InvalidOperationException if EF has an active reader or transaction.
        using var connection = new Microsoft.Data.SqlClient.SqlConnection(
            _context.Database.GetConnectionString());
        await connection.OpenAsync(ct);
        using var command = new Microsoft.Data.SqlClient.SqlCommand(
            "SELECT UserId FROM UserWatermark WHERE LastModifiedAt >= DATEADD(MINUTE, -@SinceMinutes, GETUTCDATE())",
            connection);
        command.Parameters.AddWithValue("@SinceMinutes", sinceMinutes);
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            ids.Add(reader.GetInt32(0));
        return ids;
    }
}
