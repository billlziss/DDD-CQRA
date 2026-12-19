using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Services;
using PropertyService.Domain.ValueObjects;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for UserNotification entity.
/// </summary>
public class UserNotificationRepository : IUserNotificationRepository
{
    private readonly PropertyServiceDbContext _context;
    private readonly IUserInfoService _userInfoService;

    public UserNotificationRepository(PropertyServiceDbContext context, IUserInfoService userInfoService)
    {
        _context = context;
        _userInfoService = userInfoService;
    }

    public async Task CreateListingPageAccessNotificationAsync(
        int userId,
        int relatedUserId,
        int listingPageId,
        int configurationId,
        CancellationToken ct = default)
    {
        var notification = UserNotification.CreateListingPageAccessNotification(
            userId,
            relatedUserId,
            listingPageId,
            configurationId);

        _context.UserNotifications.Add(notification);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<int>> GetAdminUserIdsAsync(
        int configurationId,
        CancellationToken ct = default)
    {
        return await _userInfoService.GetAdminUserIdsAsync(configurationId, ct);
    }

    public async Task CreatePrivacyPageAccessNotificationAsync(
        int userId,
        int relatedUserId,
        int propertyId,
        int privacyPageRequestedId,
        int configurationId,
        CancellationToken ct = default)
    {
        var notification = UserNotification.CreatePrivacyPageAccessNotification(
            userId,
            relatedUserId,
            propertyId,
            privacyPageRequestedId,
            configurationId);

        _context.UserNotifications.Add(notification);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<int>> GetPropertyAgentUserIdsAsync(
        int propertyId,
        CancellationToken ct = default)
    {
        var pid = PropertyId.From(propertyId);
        var agentIds = await _context.PropertyAgents
            .Where(pa =>
                pa.PropertyId == pid &&
                pa.IsNotificationEnabled &&
                pa.EntityStatusId == 1)
            .Select(pa => pa.AgentId)
            .ToListAsync(ct);

        return agentIds;
    }
}
