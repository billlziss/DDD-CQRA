using ContentService.Application.Models;
using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Queries.Insights;

public class GetInsightPageQueryHandler : IRequestHandler<GetInsightPageQuery, Result<InsightDetailModel>>
{
    private readonly IInsightRepository _insightRepository;
    private readonly IInsightPageTrackingRepository _trackingRepository;
    private readonly IAuthServiceConfigurationClient _authServiceConfigurationClient;
    private readonly IHashIdService _hashIdService;
    private readonly ILogger<GetInsightPageQueryHandler> _logger;
    private readonly string _azureInsightsImageContainer;

    public GetInsightPageQueryHandler(
        IInsightRepository insightRepository,
        IInsightPageTrackingRepository trackingRepository,
        IAuthServiceConfigurationClient authServiceConfigurationClient,
        IHashIdService hashIdService,
        ILogger<GetInsightPageQueryHandler> logger)
    {
        _insightRepository = insightRepository;
        _trackingRepository = trackingRepository;
        _authServiceConfigurationClient = authServiceConfigurationClient;
        _hashIdService = hashIdService;
        _logger = logger;
        _azureInsightsImageContainer = Environment.GetEnvironmentVariable("AZURE_STOGARGE_CONTAINER_INSIGHTS_IMAGES")
            ?? Environment.GetEnvironmentVariable("AZURE_STORAGE_CONTAINER_INSIGHTS_IMAGES") ?? "";
    }

    public async Task<Result<InsightDetailModel>> Handle(GetInsightPageQuery request, CancellationToken ct)
    {
        Insight? insight = null;

        // Try to parse as numeric HashId first
        if (int.TryParse(request.InsightId, out int hashId))
        {
            insight = await _insightRepository.GetByHashIdAsync(hashId, ct);
        }
        else if (!string.IsNullOrEmpty(request.InsightId))
        {
            // Try as URL slug
            insight = await _insightRepository.GetByUrlSlugAsync(request.InsightId, ct);
        }

        if (insight == null)
        {
            _logger.LogWarning("Insight not found: InsightId={InsightId}, ConfigurationId={ConfigurationId}",
                request.InsightId, request.ConfigurationId);
            return Result<InsightDetailModel>.Failure("Insights details not found");
        }

        _logger.LogInformation("Retrieved insight: InsightId={InsightId}, HashId={HashId}, ConfigurationId={ConfigurationId}",
            insight.Id, insight.HashId, request.ConfigurationId);

        // Track page view if requested
        if (request.IsInsightView)
        {
            var deviceCode = ParseDevice(request.Device);
            var tracking = InsightPageTracking.Create(
                insight.Id,
                request.UserId,
                request.UserIP,
                deviceCode != 0,
                request.ConfigurationId,
                insight.ConfigurationId);
            await _trackingRepository.AddAsync(tracking, ct);
        }

        // Fetch SiteUrl from AuthService if this insight belongs to a different configuration
        string? relatedInsightSiteUrl = null;
        if (insight.ConfigurationId.HasValue && insight.ConfigurationId != request.ConfigurationId)
        {
            var config = await _authServiceConfigurationClient.GetByIdAsync(insight.ConfigurationId.Value, ct);
            relatedInsightSiteUrl = config?.SiteUrl;
        }

        var result = MapToDetailModel(insight, request.ConfigurationId, relatedInsightSiteUrl);
        return Result<InsightDetailModel>.Success(result);
    }

    private InsightDetailModel MapToDetailModel(Insight insight, int currentConfigurationId, string? relatedInsightSiteUrl)
    {
        var hashIdStr = _hashIdService.Encode(insight.Id);

        var model = new InsightDetailModel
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
            ImId = hashIdStr,
            Tags = insight.Tags?
                .Where(t => t.IsSelected && !t.IsDeleted)
                .Select(t => new InsightTagModel { InsightId = t.InsightId, TagName = t.TagName }),
            Elements = insight.Elements?
                .OrderBy(e => e.ElementOrder)
                .Select(e => new InsightElementModel
                {
                    InsightId = e.InsightId,
                    InsightElementTypeId = e.InsightElementTypeId,
                    InsightElementType = e.ElementType?.Name,
                    ElementOrder = e.ElementOrder,
                    Content = e.Content
                }),
            Images = insight.Images?
                .Where(i => i.ImageMode == 5 && i.IsUploaded && !i.IsDelete)
                .Select(i => new InsightImageModel
                {
                    InsightId = i.InsightId,
                    ImageId = int.TryParse(i.ImageId, out var imgId) ? imgId : (int?)null,
                    Filename = i.Filename,
                    ImageMode = i.ImageMode,
                    FilePath = i.FilePath
                })
        };

        // Title image
        var titleImage = insight.Images?.FirstOrDefault(i => i.ImageMode == 1 && i.IsUploaded && !i.IsDelete);
        if (titleImage != null)
        {
            model.SMImage = $"{_azureInsightsImageContainer}/{hashIdStr}/title_image/md/{titleImage.Filename}";
        }

        // Banner image
        var bannerImage = insight.Images?.FirstOrDefault(i => i.ImageMode == 2 && i.IsUploaded && !i.IsDelete);
        if (bannerImage != null)
        {
            model.BannerImage = $"{_azureInsightsImageContainer}/{hashIdStr}/banner_image/lg/{bannerImage.Filename}";
        }

        // Document preview image
        var docPreviewImage = insight.Images?.FirstOrDefault(i => i.ImageMode == 6 && i.IsUploaded && !i.IsDelete);
        if (docPreviewImage != null)
        {
            model.InsightDocumentPreviewImage = $"{_azureInsightsImageContainer}/{hashIdStr}/market_report_image/{docPreviewImage.Filename}";
        }

        // Document
        var document = insight.Images?.FirstOrDefault(i => i.ImageMode == 4 && i.IsUploaded && !i.IsDelete);
        if (document != null)
        {
            model.Document = new InsightDocumentModel
            {
                InsightId = document.InsightId,
                Filename = document.Filename,
                FilePath = document.FilePath,
                PageCount = document.PageCount
            };
        }

        // Related insight link
        if (insight.ConfigurationId == currentConfigurationId)
        {
            model.RelatedInsightLink = null;
        }
        else
        {
            model.RelatedInsightLink = relatedInsightSiteUrl;
        }

        return model;
    }

    private static int ParseDevice(string? device)
    {
        if (string.IsNullOrEmpty(device))
            return 5; // Default
        return int.TryParse(device, out int result) ? result : 5;
    }
}
