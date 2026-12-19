using PropertyService.Application.Models.UserAccess;
using PropertyService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.UserAccess;

/// <summary>
/// Handler for CheckUserPageAccessQuery.
/// Implements the logic from UserAccessController.checkUserPageAccessData.
/// </summary>
public class CheckUserPageAccessQueryHandler : IRequestHandler<CheckUserPageAccessQuery, Result<UserPageAccessResponse>>
{
    private readonly IListingPageAccessRepository _listingPageAccessRepository;
    private readonly IUserNotificationRepository _userNotificationRepository;
    private readonly ILogger<CheckUserPageAccessQueryHandler> _logger;

    public CheckUserPageAccessQueryHandler(
        IListingPageAccessRepository listingPageAccessRepository,
        IUserNotificationRepository userNotificationRepository,
        ILogger<CheckUserPageAccessQueryHandler> logger)
    {
        _listingPageAccessRepository = listingPageAccessRepository;
        _userNotificationRepository = userNotificationRepository;
        _logger = logger;
    }

    public async Task<Result<UserPageAccessResponse>> Handle(CheckUserPageAccessQuery request, CancellationToken ct)
    {
        // If user is not logged in
        if (!request.UserId.HasValue)
        {
            // Check if all industry roles (1, 2, 3) have default access
            var hasDefaultAccess = await _listingPageAccessRepository
                .CheckAllIndustryRolesHaveDefaultAccessAsync(request.ConfigurationId, ct);

            var type = hasDefaultAccess ? "Approved" : "userNotlogin";
            return Result<UserPageAccessResponse>.Success(new UserPageAccessResponse { Type = type });
        }

        var industryRoleId = request.IndustryRoleId;

        if (!industryRoleId.HasValue)
        {
            return Result<UserPageAccessResponse>.Success(new UserPageAccessResponse { Type = "Pending" });
        }

        // Check industry role access
        var industryRoleAccess = await _listingPageAccessRepository
            .GetByIndustryRoleAsync(industryRoleId.Value, request.ConfigurationId, ct);

        string accessType;

        if (industryRoleAccess == null)
        {
            // No industry role access, check user-specific access
            var userAccess = await _listingPageAccessRepository
                .GetByUserIdOrEmailAsync(request.UserId.Value, request.Email ?? "", request.ConfigurationId, ct);

            if (userAccess == null)
            {
                accessType = await CheckRequestStatusAsync(
                    request.UserId.Value,
                    request.IsRequest,
                    null,
                    null,
                    request.ConfigurationId,
                    ct);
            }
            else
            {
                accessType = await CheckRequestStatusAsync(
                    request.UserId.Value,
                    request.IsRequest,
                    userAccess.Access,
                    userAccess.Id,
                    request.ConfigurationId,
                    ct);
            }
        }
        else if (industryRoleAccess.HasDefaultAccess != true)
        {
            // Industry role doesn't have default access, check user-specific
            var userAccess = await _listingPageAccessRepository
                .GetByUserIdAsync(request.UserId.Value, request.ConfigurationId, ct);

            if (userAccess == null)
            {
                accessType = await CheckRequestStatusAsync(
                    request.UserId.Value,
                    request.IsRequest,
                    null,
                    null,
                    request.ConfigurationId,
                    ct);
            }
            else
            {
                accessType = await CheckRequestStatusAsync(
                    request.UserId.Value,
                    request.IsRequest,
                    userAccess.Access,
                    userAccess.Id,
                    request.ConfigurationId,
                    ct);
            }
        }
        else
        {
            // Industry role has default access
            var userAccess = await _listingPageAccessRepository
                .GetByUserIdAsync(request.UserId.Value, request.ConfigurationId, ct);

            if (userAccess == null)
            {
                accessType = await CheckRequestStatusAsync(
                    request.UserId.Value,
                    request.IsRequest,
                    3, // Approved
                    industryRoleAccess.Id,
                    request.ConfigurationId,
                    ct);
            }
            else
            {
                accessType = await CheckRequestStatusAsync(
                    request.UserId.Value,
                    request.IsRequest,
                    userAccess.Access,
                    userAccess.Id,
                    request.ConfigurationId,
                    ct);
            }
        }

        return Result<UserPageAccessResponse>.Success(new UserPageAccessResponse { Type = accessType });
    }

    private async Task<string> CheckRequestStatusAsync(
        int userId,
        bool isRequest,
        int? access,
        int? existingId,
        int configurationId,
        CancellationToken ct)
    {
        if (access.HasValue)
        {
            switch (access.Value)
            {
                case 1: // Pending
                case 4:
                    if (isRequest)
                    {
                        var newId = await _listingPageAccessRepository
                            .CreateOrUpdateAccessRequestAsync(userId, configurationId, existingId, ct);
                        await CreateNotificationsAsync(userId, newId, configurationId, ct);
                        return "Requested";
                    }
                    return "Pending";

                case 2: // Requested
                    return "Requested";

                case 3: // Approved
                    return "Approved";

                default:
                    return "Pending";
            }
        }
        else
        {
            if (isRequest)
            {
                var newId = await _listingPageAccessRepository
                    .CreateOrUpdateAccessRequestAsync(userId, configurationId, null, ct);
                await CreateNotificationsAsync(userId, newId, configurationId, ct);
                return "Requested";
            }
            return "Pending";
        }
    }

    private async Task CreateNotificationsAsync(
        int userId,
        int listingPageId,
        int configurationId,
        CancellationToken ct)
    {
        var adminUserIds = await _userNotificationRepository
            .GetAdminUserIdsAsync(configurationId, ct);

        foreach (var adminUserId in adminUserIds)
        {
            await _userNotificationRepository.CreateListingPageAccessNotificationAsync(
                adminUserId,
                userId,
                listingPageId,
                configurationId,
                ct);
        }
    }
}
