using ContentService.Application.Models;
using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

public class CheckInsightPageAccessQueryHandler : IRequestHandler<CheckInsightPageAccessQuery, Result<InsightPageAccessResponseModel>>
{
    private readonly IInsightPageAccessRepository _accessRepository;

    public CheckInsightPageAccessQueryHandler(IInsightPageAccessRepository accessRepository)
    {
        _accessRepository = accessRepository;
    }

    public async Task<Result<InsightPageAccessResponseModel>> Handle(CheckInsightPageAccessQuery request, CancellationToken ct)
    {
        // If no user, check default access for all industry roles
        if (!request.UserId.HasValue)
        {
            var defaultAccess = await _accessRepository.GetDefaultAccessByConfigurationAsync(request.ConfigurationId, ct);
            var hasAccess = defaultAccess.Count(a => a.HasDefaultAccess == true) >= 3;

            return Result<InsightPageAccessResponseModel>.Success(new InsightPageAccessResponseModel
            {
                Type = hasAccess ? "Approved" : "userNotlogin"
            });
        }

        // Check user's industry role access
        if (request.IndustryRoleId.HasValue)
        {
            var roleAccess = await _accessRepository.GetByIndustryRoleAsync(request.IndustryRoleId.Value, request.ConfigurationId, ct);

            if (roleAccess != null && roleAccess.HasDefaultAccess == true)
            {
                return Result<InsightPageAccessResponseModel>.Success(new InsightPageAccessResponseModel
                {
                    Type = "Approved"
                });
            }
        }

        // Check specific user access
        var userAccess = await _accessRepository.GetByUserIdAsync(request.UserId.Value, request.ConfigurationId, ct);

        if (userAccess == null)
        {
            // Create access request if requested
            if (request.IsRequest)
            {
                var newAccess = InsightPageAccess.Create(request.UserId.Value, request.ConfigurationId);
                await _accessRepository.AddAsync(newAccess, ct);
                return Result<InsightPageAccessResponseModel>.Success(new InsightPageAccessResponseModel { Type = "Requested" });
            }
            return Result<InsightPageAccessResponseModel>.Success(new InsightPageAccessResponseModel { Type = "Pending" });
        }

        var type = userAccess.Access switch
        {
            1 or 4 when request.IsRequest => "Requested",
            1 or 4 => "Pending",
            2 => "Requested",
            3 => "Approved",
            _ => "Pending"
        };

        // If requesting and currently pending/denied, update to requested
        if (request.IsRequest && (userAccess.Access == 1 || userAccess.Access == 4))
        {
            // Update access request - this would be done through a command
        }

        return Result<InsightPageAccessResponseModel>.Success(new InsightPageAccessResponseModel { Type = type });
    }
}
