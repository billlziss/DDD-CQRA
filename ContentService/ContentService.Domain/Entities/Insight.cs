using Datum.Shared.Domain.Abstractions;

namespace ContentService.Domain.Entities;

/// <summary>
/// Represents an insight/blog post (maps to WPPosts table).
/// </summary>
public class Insight : AggregateRoot<int>
{
    public int? PostAuthor { get; private set; }
    public DateTime? PostDate { get; private set; }
    public string? PostTitle { get; private set; }
    public string? PostExcerpt { get; private set; }
    public string? PostStatus { get; private set; }
    public int? CommentStatus { get; private set; }
    public DateTime? PostModified { get; private set; }
    public string? PostContentFiltered { get; private set; }
    public string? Guid { get; private set; }
    public int? CommentCount { get; private set; }
    public string? Authors { get; private set; }
    public short? FeaturedInsight { get; private set; }
    public string? Category { get; private set; }
    public string? PostTags { get; private set; }
    public string? DocumentPermission { get; private set; }
    public DateTime? PublishedDate { get; private set; }
    public string? KeyPhrase { get; private set; }
    public string? MetaDescription { get; private set; }
    public int? DisplayOrder { get; private set; }
    public string? InsightVideoLink { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedDate { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }
    public DateTime? PostDateGMT { get; private set; }
    public DateTime? PostModifiedGMT { get; private set; }
    public short? PostVisibility { get; private set; }
    public int? ConfigurationId { get; private set; }
    public int? InsightElements { get; private set; }
    public bool? HasImageRights { get; private set; }
    public string? PrivateListingUrl { get; private set; }
    public string? BlobStorageUrl { get; private set; }
    public string? UrlSlug { get; private set; }
    public string? HashId { get; private set; }
    public int? SaveStatusId { get; private set; }

    // Navigation properties
    public virtual ICollection<InsightImage> Images { get; private set; } = new List<InsightImage>();
    public virtual ICollection<InsightElement> Elements { get; private set; } = new List<InsightElement>();
    public virtual ICollection<InsightTag> Tags { get; private set; } = new List<InsightTag>();
    public virtual ICollection<InsightsMapping> Mappings { get; private set; } = new List<InsightsMapping>();

    protected Insight() { }

    public static Insight Create(
        string postTitle,
        int? postAuthor,
        string? category,
        int? configurationId)
    {
        var insight = new Insight
        {
            PostTitle = postTitle,
            PostAuthor = postAuthor,
            Category = category,
            ConfigurationId = configurationId,
            PostDate = DateTime.UtcNow,
            PostStatus = "Draft",
            IsDeleted = false,
            LastModifiedAt = DateTime.UtcNow
        };

        return insight;
    }

    public void MarkAsDeleted()
    {
        IsDeleted = true;
        DeletedDate = DateTime.UtcNow;
        LastModifiedAt = DateTime.UtcNow;
    }

    public void Publish()
    {
        PostStatus = "Active";
        PublishedDate = DateTime.UtcNow;
        SaveStatusId = 2;
        LastModifiedAt = DateTime.UtcNow;
    }
}
