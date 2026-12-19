using ContentService.Application.Models;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Queries.Insights;

public class GetPreviewInsightQueryHandler : IRequestHandler<GetPreviewInsightQuery, Result<InsightDetailModel>>
{
    private readonly IInsightRepository _insightRepository;
    private readonly IHashIdService _hashIdService;
    private readonly ILogger<GetPreviewInsightQueryHandler> _logger;
    private readonly string _azureInsightsImageContainer;

    public GetPreviewInsightQueryHandler(
        IInsightRepository insightRepository,
        IHashIdService hashIdService,
        ILogger<GetPreviewInsightQueryHandler> logger)
    {
        _insightRepository = insightRepository;
        _hashIdService = hashIdService;
        _logger = logger;
        _azureInsightsImageContainer = Environment.GetEnvironmentVariable("AZURE_STOGARGE_CONTAINER_INSIGHTS_IMAGES")
            ?? Environment.GetEnvironmentVariable("AZURE_STORAGE_CONTAINER_INSIGHTS_IMAGES") ?? "";
    }

    public async Task<Result<InsightDetailModel>> Handle(GetPreviewInsightQuery request, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(request.HashId) || !int.TryParse(request.HashId, out int hashId))
        {
            return Result<InsightDetailModel>.Failure("Invalid HashId");
        }

        var insight = await _insightRepository.GetPreviewAsync(hashId, ct);

        if (insight == null)
        {
            _logger.LogWarning("Preview insight not found: HashId={HashId}, ConfigurationId={ConfigurationId}",
                request.HashId, request.ConfigurationId);
            return Result<InsightDetailModel>.Failure("No insights found");
        }

        // Decode hashId to get actual ID, then encode for image URLs
        var decodedId = _hashIdService.Decode(request.HashId) ?? insight.Id;
        var hashIdStr = _hashIdService.Encode(decodedId, minHashLength: 8); // Preview uses minHashLength 8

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

        _logger.LogInformation("GetPreviewInsightQuery completed: HashId={HashId}, InsightId={InsightId}, ConfigurationId={ConfigurationId}",
            request.HashId, insight.Id, request.ConfigurationId);

        return Result<InsightDetailModel>.Success(model);
    }
}
