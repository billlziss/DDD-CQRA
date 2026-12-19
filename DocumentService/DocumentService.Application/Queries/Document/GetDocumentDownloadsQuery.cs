using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using MediatR;

namespace DocumentService.Application.Queries.Document;

/// <summary>
/// Query to get document download history.
/// </summary>
public class GetDocumentDownloadsQuery : IRequest<Result<PagedResult<DocumentDownloadDto>>>
{
    public int? PropertyId { get; set; }
    public int? UserId { get; set; }
    public string? DocumentType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class DocumentDownloadDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int UserId { get; set; }
    public string? FilePath { get; set; }
    public List<int> FileIds { get; set; } = new();
    public string DocumentType { get; set; } = string.Empty;
    public string DeviceType { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public DateTime DownloadedAt { get; set; }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}

public class GetDocumentDownloadsQueryHandler
    : IRequestHandler<GetDocumentDownloadsQuery, Result<PagedResult<DocumentDownloadDto>>>
{
    private readonly IDocumentDownloadRepository _downloadRepository;

    public GetDocumentDownloadsQueryHandler(IDocumentDownloadRepository downloadRepository)
    {
        _downloadRepository = downloadRepository;
    }

    public async Task<Result<PagedResult<DocumentDownloadDto>>> Handle(
        GetDocumentDownloadsQuery request,
        CancellationToken ct)
    {
        var (downloads, totalCount) = await _downloadRepository.GetPagedAsync(
            request.PropertyId,
            request.UserId,
            request.DocumentType,
            request.FromDate,
            request.ToDate,
            request.Page,
            request.PageSize,
            ct);

        var items = downloads.Select(d => new DocumentDownloadDto
        {
            Id = d.Id.Value,
            PropertyId = d.PropertyId,
            UserId = d.UserId,
            FilePath = d.FilePath,
            FileIds = d.FileIds ?? new List<int>(),
            DocumentType = d.DocumentType.ToString(),
            DeviceType = d.DeviceType.ToString(),
            IpAddress = d.UserIpAddress,
            DownloadedAt = d.CreatedAt
        }).ToList();

        return Result<PagedResult<DocumentDownloadDto>>.Success(new PagedResult<DocumentDownloadDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }
}
