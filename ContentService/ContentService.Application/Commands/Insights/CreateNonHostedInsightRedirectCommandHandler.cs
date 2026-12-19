using ContentService.Application.Models;
using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Commands.Insights;

public class CreateNonHostedInsightRedirectCommandHandler : IRequestHandler<CreateNonHostedInsightRedirectCommand, Result<NonHostedInsightResponseModel>>
{
    private readonly IInsightRepository _insightRepository;
    private readonly IInsightsPageTrackHistoryRepository _historyRepository;
    private readonly IAuthServiceConfigurationClient _authServiceConfigurationClient;

    public CreateNonHostedInsightRedirectCommandHandler(
        IInsightRepository insightRepository,
        IInsightsPageTrackHistoryRepository historyRepository,
        IAuthServiceConfigurationClient authServiceConfigurationClient)
    {
        _insightRepository = insightRepository;
        _historyRepository = historyRepository;
        _authServiceConfigurationClient = authServiceConfigurationClient;
    }

    public async Task<Result<NonHostedInsightResponseModel>> Handle(CreateNonHostedInsightRedirectCommand request, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(request.HashId) || !int.TryParse(request.HashId, out int hashId))
        {
            return Result<NonHostedInsightResponseModel>.Failure("Invalid HashId");
        }

        var insight = await _insightRepository.GetByHashIdAsync(hashId, ct);

        if (insight == null)
        {
            return Result<NonHostedInsightResponseModel>.Failure("Insight not found");
        }

        // Generate random token
        var token = GenerateToken();

        // Create tracking history
        var history = InsightsPageTrackHistory.Create(
            insight.Id,
            request.UserId,
            request.UserIP ?? "",
            token,
            request.ConfigurationId,
            insight.ConfigurationId ?? 0);

        await _historyRepository.AddAsync(history, ct);

        // Fetch SiteUrl from AuthService
        string siteUrl = "";
        if (insight.ConfigurationId.HasValue)
        {
            var config = await _authServiceConfigurationClient.GetByIdAsync(insight.ConfigurationId.Value, ct);
            siteUrl = config?.SiteUrl ?? "";
        }

        var url = $"https://{siteUrl}/insight/{insight.UrlSlug}/{insight.HashId}?string={token}";

        return Result<NonHostedInsightResponseModel>.Success(new NonHostedInsightResponseModel
        {
            Url = url
        });
    }

    private static string GenerateToken()
    {
        return Guid.NewGuid().ToString("N").Substring(0, 20);
    }
}
