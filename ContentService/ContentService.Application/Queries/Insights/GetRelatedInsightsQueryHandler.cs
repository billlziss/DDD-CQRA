using ContentService.Application.Models;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Queries.Insights;

public class GetRelatedInsightsQueryHandler : IRequestHandler<GetRelatedInsightsQuery, Result<IEnumerable<InsightListingItemModel>>>
{
    private readonly IInsightRepository _insightRepository;
    private readonly IAuthServiceConfigurationClient _authServiceConfigurationClient;
    private readonly IHashIdService _hashIdService;
    private readonly ILogger<GetRelatedInsightsQueryHandler> _logger;
    private readonly string _azureInsightsImageContainer;

    public GetRelatedInsightsQueryHandler(
        IInsightRepository insightRepository,
        IAuthServiceConfigurationClient authServiceConfigurationClient,
        IHashIdService hashIdService,
        ILogger<GetRelatedInsightsQueryHandler> logger)
    {
        _insightRepository = insightRepository;
        _authServiceConfigurationClient = authServiceConfigurationClient;
        _hashIdService = hashIdService;
        _logger = logger;
        _azureInsightsImageContainer = Environment.GetEnvironmentVariable("AZURE_STOGARGE_CONTAINER_INSIGHTS_IMAGES")
            ?? Environment.GetEnvironmentVariable("AZURE_STORAGE_CONTAINER_INSIGHTS_IMAGES") ?? "";
    }

    public async Task<Result<IEnumerable<InsightListingItemModel>>> Handle(GetRelatedInsightsQuery request, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(request.Category))
        {
            return Result<IEnumerable<InsightListingItemModel>>.Success(Enumerable.Empty<InsightListingItemModel>());
        }

        var insights = await _insightRepository.GetRelatedInsightsAsync(
            request.ConfigurationId,
            request.Category,
            request.ExcludeInsightId,
            ct);

        var insightList = insights.ToList();

        // Pre-fetch SiteUrls for cross-tenant insights in batch
        var crossTenantConfigIds = insightList
            .Where(i => i.ConfigurationId.HasValue && i.ConfigurationId != request.ConfigurationId)
            .Select(i => i.ConfigurationId!.Value)
            .Distinct()
            .ToList();

        var siteUrlMap = new Dictionary<int, string?>();
        foreach (var configId in crossTenantConfigIds)
        {
            var config = await _authServiceConfigurationClient.GetByIdAsync(configId, ct);
            if (config != null)
                siteUrlMap[configId] = config.SiteUrl;
        }

        var items = new List<InsightListingItemModel>();

        foreach (var insight in insightList)
        {
            var item = new InsightListingItemModel
            {
                Id = insight.Id,
                PostTitle = insight.PostTitle,
                PostAuthor = insight.PostAuthor?.ToString(),
                PostDate = insight.PostDate,
                PostExcerpt = insight.PostExcerpt,
                PostStatus = insight.PostStatus,
                Authors = insight.Authors,
                Category = insight.Category,
                PublishedDate = insight.PublishedDate,
                ConfigurationId = insight.ConfigurationId,
                UrlSlug = insight.UrlSlug,
                HashId = int.TryParse(insight.HashId, out var hid) ? hid : (int?)null,
                ImId = _hashIdService.Encode(insight.Id),
                Tags = insight.Tags?
                    .Where(t => t.IsSelected && !t.IsDeleted)
                    .Select(t => new InsightTagModel { InsightId = t.InsightId, TagName = t.TagName })
            };

            var titleImage = insight.Images?.FirstOrDefault(i => i.ImageMode == 1 && i.IsUploaded && !i.IsDelete);
            if (titleImage != null)
            {
                var encodedId = _hashIdService.Encode(insight.Id);
                item.SMImage = $"{_azureInsightsImageContainer}/{encodedId}/title_image/md/{titleImage.Filename}";
            }

            if (insight.ConfigurationId == request.ConfigurationId)
            {
                item.RelatedInsightLink = null;
            }
            else if (insight.ConfigurationId.HasValue && siteUrlMap.TryGetValue(insight.ConfigurationId.Value, out var siteUrl))
            {
                item.RelatedInsightLink = siteUrl;
            }

            items.Add(item);
        }

        _logger.LogInformation("GetRelatedInsightsQuery completed: {Count} related insights returned for Category {Category}, ExcludeInsightId {ExcludeInsightId}",
            items.Count, request.Category, request.ExcludeInsightId);

        return Result<IEnumerable<InsightListingItemModel>>.Success(items);
    }
}
