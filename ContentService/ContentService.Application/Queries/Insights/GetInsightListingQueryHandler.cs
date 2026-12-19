using ContentService.Application.Models;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Queries.Insights;

public class GetInsightListingQueryHandler : IRequestHandler<GetInsightListingQuery, Result<InsightListingResponseModel>>
{
    private readonly IInsightRepository _insightRepository;
    private readonly IAuthServiceConfigurationClient _authServiceConfigurationClient;
    private readonly IHashIdService _hashIdService;
    private readonly ILogger<GetInsightListingQueryHandler> _logger;
    private readonly string _azureInsightsImageContainer;

    public GetInsightListingQueryHandler(
        IInsightRepository insightRepository,
        IAuthServiceConfigurationClient authServiceConfigurationClient,
        IHashIdService hashIdService,
        ILogger<GetInsightListingQueryHandler> logger)
    {
        _insightRepository = insightRepository;
        _authServiceConfigurationClient = authServiceConfigurationClient;
        _hashIdService = hashIdService;
        _logger = logger;
        _azureInsightsImageContainer = Environment.GetEnvironmentVariable("AZURE_STOGARGE_CONTAINER_INSIGHTS_IMAGES")
            ?? Environment.GetEnvironmentVariable("AZURE_STORAGE_CONTAINER_INSIGHTS_IMAGES") ?? "";
    }

    public async Task<Result<InsightListingResponseModel>> Handle(GetInsightListingQuery request, CancellationToken ct)
    {
        var pageSize = request.Category == "latestInsight" ? 4 : request.PageSize;

        var (insights, totalCount) = await _insightRepository.GetListingAsync(
            request.ConfigurationId,
            request.Category == "latestInsight" ? null : request.Category,
            request.Page,
            pageSize,
            ct);

        var insightList = insights.ToList();

        // Pre-fetch SiteUrls for cross-tenant insights in batch to avoid per-item HTTP calls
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
                PostModified = insight.PostModified,
                PostContentFiltered = insight.PostContentFiltered,
                Authors = insight.Authors,
                FeaturedInsight = insight.FeaturedInsight.HasValue ? insight.FeaturedInsight.Value != 0 : (bool?)null,
                Category = insight.Category,
                PostTags = insight.PostTags,
                PublishedDate = insight.PublishedDate,
                KeyPhrase = insight.KeyPhrase,
                MetaDescription = insight.MetaDescription,
                DisplayOrder = insight.DisplayOrder,
                InsightVideoLink = insight.InsightVideoLink,
                ConfigurationId = insight.ConfigurationId,
                UrlSlug = insight.UrlSlug,
                HashId = int.TryParse(insight.HashId, out var hid) ? hid : (int?)null,
                ImId = _hashIdService.Encode(insight.Id),
                Tags = insight.Tags?
                    .Where(t => t.IsSelected && !t.IsDeleted)
                    .Select(t => new InsightTagModel { InsightId = t.InsightId, TagName = t.TagName })
            };

            // Set title image
            var titleImage = insight.Images?.FirstOrDefault(i => i.ImageMode == 1 && i.IsUploaded && !i.IsDelete);
            if (titleImage != null)
            {
                var encodedId = _hashIdService.Encode(insight.Id);
                item.SMImage = $"{_azureInsightsImageContainer}/{encodedId}/title_image/md/{titleImage.Filename}";
            }

            // Check if insight is from a different configuration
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

        _logger.LogInformation("GetInsightListingQuery completed: {Count} insights returned for ConfigurationId {ConfigurationId}, Category {Category}",
            items.Count, request.ConfigurationId, request.Category);

        return Result<InsightListingResponseModel>.Success(new InsightListingResponseModel
        {
            Data = items,
            CurrentPage = request.Page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }
}
