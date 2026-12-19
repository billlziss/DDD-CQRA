namespace ContentService.Domain.Entities;

/// <summary>
/// Represents an image associated with an insight.
/// ImageMode values: 1=TitleImage, 2=BannerImage, 4=Document, 5=ContentImage, 6=DocumentPreviewImage
/// </summary>
public class InsightImage
{
    public int Id { get; private set; }
    public int InsightId { get; private set; }
    public string? ImageId { get; private set; }
    public int? UserId { get; private set; }
    public bool? IsProcess { get; private set; }
    public bool IsDelete { get; private set; }
    public DateTime? CreatedDate { get; private set; }
    public string? UniqueId { get; private set; }
    public string? Filename { get; private set; }
    public bool? IsSaveFTP { get; private set; }
    public short ImageMode { get; private set; }
    public string? Thumbnail { get; private set; }
    public int? ImageOrder { get; private set; }
    public bool IsUploaded { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }
    public string? FilePath { get; private set; }
    public int? PageCount { get; private set; }

    // Navigation property
    public virtual Insight? Insight { get; private set; }

    protected InsightImage() { }

    public static InsightImage Create(
        int insightId,
        string filename,
        short imageMode,
        string? filePath = null)
    {
        return new InsightImage
        {
            InsightId = insightId,
            Filename = filename,
            ImageMode = imageMode,
            FilePath = filePath,
            IsDelete = false,
            IsUploaded = true,
            CreatedDate = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
    }
}
