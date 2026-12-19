namespace ContentService.Application.Models;

/// <summary>
/// Response model for insight listing items.
/// </summary>
public class InsightListingItemModel
{
    public int Id { get; set; }
    public string? PostTitle { get; set; }
    public string? PostAuthor { get; set; }
    public DateTime? PostDate { get; set; }
    public string? PostExcerpt { get; set; }
    public string? PostStatus { get; set; }
    public DateTime? PostModified { get; set; }
    public string? PostContentFiltered { get; set; }
    public string? Authors { get; set; }
    public bool? FeaturedInsight { get; set; }
    public string? Category { get; set; }
    public string? PostTags { get; set; }
    public DateTime? PublishedDate { get; set; }
    public string? KeyPhrase { get; set; }
    public string? MetaDescription { get; set; }
    public int? DisplayOrder { get; set; }
    public string? InsightVideoLink { get; set; }
    public int? ConfigurationId { get; set; }
    public string? UrlSlug { get; set; }
    public int? HashId { get; set; }
    public string? ImId { get; set; }
    public string? SMImage { get; set; }
    public string? RelatedInsightLink { get; set; }
    public IEnumerable<InsightTagModel>? Tags { get; set; }
}

/// <summary>
/// Detailed response model for a single insight page.
/// </summary>
public class InsightDetailModel : InsightListingItemModel
{
    public string? BannerImage { get; set; }
    public string? InsightDocumentPreviewImage { get; set; }
    public IEnumerable<InsightElementModel>? Elements { get; set; }
    public IEnumerable<InsightImageModel>? Images { get; set; }
    public InsightDocumentModel? Document { get; set; }
}

/// <summary>
/// Model for insight tags.
/// </summary>
public class InsightTagModel
{
    public int InsightId { get; set; }
    public string? TagName { get; set; }
}

/// <summary>
/// Model for insight elements.
/// </summary>
public class InsightElementModel
{
    public int InsightId { get; set; }
    public int InsightElementTypeId { get; set; }
    public string? InsightElementType { get; set; }
    public int? ElementOrder { get; set; }
    public string? Content { get; set; }
}

/// <summary>
/// Model for insight images.
/// </summary>
public class InsightImageModel
{
    public int InsightId { get; set; }
    public int? ImageId { get; set; }
    public string? Filename { get; set; }
    public int ImageMode { get; set; }
    public string? FilePath { get; set; }
}

/// <summary>
/// Model for insight documents.
/// </summary>
public class InsightDocumentModel
{
    public int InsightId { get; set; }
    public string? Filename { get; set; }
    public string? FilePath { get; set; }
    public int? PageCount { get; set; }
}

/// <summary>
/// Paginated response for insight listings.
/// </summary>
public class InsightListingResponseModel
{
    public IEnumerable<InsightListingItemModel> Data { get; set; } = new List<InsightListingItemModel>();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
