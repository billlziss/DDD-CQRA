using PropertyService.Application.Models.PropertyPrivacyAccess;
using PropertyService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.PropertyPrivacyAccess;

/// <summary>
/// Handler for CheckPropertyPrivacyAccessQuery.
/// Implements the logic from PdpPrivacyLevelController.checkUserPageAccessData.
/// </summary>
public class CheckPropertyPrivacyAccessQueryHandler : IRequestHandler<CheckPropertyPrivacyAccessQuery, Result<PropertyPrivacyAccessResponse>>
{
    private readonly IDocumentVaultListingPageAccessRepository _accessRepository;
    private readonly IUserNotificationRepository _userNotificationRepository;
    private readonly ILogger<CheckPropertyPrivacyAccessQueryHandler> _logger;

    public CheckPropertyPrivacyAccessQueryHandler(
        IDocumentVaultListingPageAccessRepository accessRepository,
        IUserNotificationRepository userNotificationRepository,
        ILogger<CheckPropertyPrivacyAccessQueryHandler> logger)
    {
        _accessRepository = accessRepository;
        _userNotificationRepository = userNotificationRepository;
        _logger = logger;
    }

    public async Task<Result<PropertyPrivacyAccessResponse>> Handle(CheckPropertyPrivacyAccessQuery request, CancellationToken ct)
    {
        // Check property privacy level first
        var privacyLevel = await _accessRepository.GetPropertyPrivacyLevelAsync(request.PropertyId, ct);

        // If privacy level is 1 (public), always approved
        if (privacyLevel == 1)
        {
            return Result<PropertyPrivacyAccessResponse>.Success(new PropertyPrivacyAccessResponse { Type = "Approved" });
        }

        // If user is not logged in
        if (!request.UserId.HasValue)
        {
            return Result<PropertyPrivacyAccessResponse>.Success(new PropertyPrivacyAccessResponse { Type = "userNotlogin" });
        }

        var industryRoleId = request.IndustryRoleId;
        string accessType;

        if (!industryRoleId.HasValue)
        {
            // No industry role, check user-specific access
            var userAccess = await _accessRepository.GetByUserIdOrEmailAsync(
                request.UserId.Value,
                request.Email ?? "",
                request.PropertyId,
                ct);

            if (userAccess == null)
            {
                accessType = await CheckRequestStatusAsync(
                    request.UserId.Value,
                    request.PropertyId,
                    request.ConfigurationId,
                    request.IsRequest,
                    null,
                    null,
                    ct);
            }
            else
            {
                accessType = await CheckRequestStatusAsync(
                    request.UserId.Value,
                    request.PropertyId,
                    request.ConfigurationId,
                    request.IsRequest,
                    userAccess.Access,
                    userAccess.Id,
                    ct);
            }
        }
        else
        {
            // Check industry role access
            var industryRoleAccess = await _accessRepository.GetByIndustryRoleAsync(
                industryRoleId.Value,
                request.PropertyId,
                ct);

            if (industryRoleAccess == null)
            {
                // No industry role access, check user-specific
                var userAccess = await _accessRepository.GetByUserIdOrEmailAsync(
                    request.UserId.Value,
                    request.Email ?? "",
                    request.PropertyId,
                    ct);

                if (userAccess == null)
                {
                    accessType = await CheckRequestStatusAsync(
                        request.UserId.Value,
                        request.PropertyId,
                        request.ConfigurationId,
                        request.IsRequest,
                        null,
                        null,
                        ct);
                }
                else
                {
                    accessType = await CheckRequestStatusAsync(
                        request.UserId.Value,
                        request.PropertyId,
                        request.ConfigurationId,
                        request.IsRequest,
                        userAccess.Access,
                        userAccess.Id,
                        ct);
                }
            }
            else if (industryRoleAccess.HasDefaultAccess != true)
            {
                // Industry role doesn't have default access, check user-specific
                var userAccess = await _accessRepository.GetByUserIdAsync(
                    request.UserId.Value,
                    request.PropertyId,
                    ct);

                if (userAccess == null)
                {
                    accessType = await CheckRequestStatusAsync(
                        request.UserId.Value,
                        request.PropertyId,
                        request.ConfigurationId,
                        request.IsRequest,
                        null,
                        null,
                        ct);
                }
                else
                {
                    accessType = await CheckRequestStatusAsync(
                        request.UserId.Value,
                        request.PropertyId,
                        request.ConfigurationId,
                        request.IsRequest,
                        userAccess.Access,
                        userAccess.Id,
                        ct);
                }
            }
            else
            {
                // Industry role has default access
                var userAccess = await _accessRepository.GetByUserIdAsync(
                    request.UserId.Value,
                    request.PropertyId,
                    ct);

                if (userAccess == null)
                {
                    accessType = await CheckRequestStatusAsync(
                        request.UserId.Value,
                        request.PropertyId,
                        request.ConfigurationId,
                        request.IsRequest,
                        3, // Approved due to industry role default
                        industryRoleAccess.Id,
                        ct);
                }
                else
                {
                    // If user has access=2 (Requested) but industry role has default, treat as approved
                    var effectiveAccess = userAccess.Access == 2 ? 3 : userAccess.Access;
                    accessType = await CheckRequestStatusAsync(
                        request.UserId.Value,
                        request.PropertyId,
                        request.ConfigurationId,
                        request.IsRequest,
                        effectiveAccess,
                        userAccess.Id,
                        ct);
                }
            }
        }

        return Result<PropertyPrivacyAccessResponse>.Success(new PropertyPrivacyAccessResponse { Type = accessType });
    }

    private async Task<string> CheckRequestStatusAsync(
        int userId,
        int propertyId,
        int configurationId,
        bool isRequest,
        int? access,
        int? existingId,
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
                        var newId = await _accessRepository.CreateOrUpdateAccessRequestAsync(
                            userId, propertyId, configurationId, existingId, ct);
                        await CreateNotificationsAsync(userId, propertyId, configurationId, newId, ct);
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
                var newId = await _accessRepository.CreateOrUpdateAccessRequestAsync(
                    userId, propertyId, configurationId, null, ct);
                await CreateNotificationsAsync(userId, propertyId, configurationId, newId, ct);
                return "Requested";
            }
            return "Pending";
        }
    }

    private async Task CreateNotificationsAsync(
        int userId,
        int propertyId,
        int configurationId,
        int accessRequestId,
        CancellationToken ct)
    {
        // Get property agents to notify
        var agentUserIds = await _userNotificationRepository.GetPropertyAgentUserIdsAsync(propertyId, ct);

        foreach (var agentUserId in agentUserIds)
        {
            await _userNotificationRepository.CreatePrivacyPageAccessNotificationAsync(
                agentUserId,
                userId,
                propertyId,
                accessRequestId,
                configurationId,
                ct);
        }
    }
}
