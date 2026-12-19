using ContentService.Application.Models;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

public class CheckInsightPageTokenQueryHandler : IRequestHandler<CheckInsightPageTokenQuery, Result<CheckInsightPageResponseModel>>
{
    private readonly IInsightsPageTrackHistoryRepository _historyRepository;

    public CheckInsightPageTokenQueryHandler(IInsightsPageTrackHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
    }

    public async Task<Result<CheckInsightPageResponseModel>> Handle(CheckInsightPageTokenQuery request, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(request.Token))
        {
            return Result<CheckInsightPageResponseModel>.Failure("Token is required");
        }

        var history = await _historyRepository.GetByTokenAsync(request.Token, ct);

        if (history == null || history.Status != 1)
        {
            return Result<CheckInsightPageResponseModel>.Failure("Invalid or expired token");
        }

        // Mark token as used
        history.MarkAsUsed();
        await _historyRepository.UpdateAsync(history, ct);

        var response = new CheckInsightPageResponseModel
        {
            InsightId = history.InsightId,
            ConfigurationId = history.ConfigurationId,
            HostedConfigurationId = history.HostedConfigurationId
        };

        // Determine login type
        if (history.UserId.HasValue)
        {
            if (request.CurrentUserId.HasValue && history.UserId == request.CurrentUserId)
            {
                response.Type = "same";
                response.UserId = request.CurrentUserId;
            }
            else
            {
                response.Type = "needToUserlogin";
                response.UserId = history.UserId;
            }
        }
        else
        {
            if (request.CurrentUserId.HasValue)
            {
                response.Type = "same";
                response.UserId = request.CurrentUserId;
            }
            else
            {
                response.Type = "NoAnyLogin";
                response.UserId = null;
            }
        }

        return Result<CheckInsightPageResponseModel>.Success(response);
    }
}
