using Datum.Shared.Api;
using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Document;

/// <summary>
/// Command to track document downloads.
/// </summary>
public class TrackDocumentDownloadCommand : IRequest<Result<bool>>
{
    public int PropertyId { get; set; }
    public int UserId { get; set; }
    public List<int>? FileIds { get; set; }
    public string? FilePath { get; set; }
    public string DocumentType { get; set; } = "Public"; // OM, DD, Public, High
    public string? UserIpAddress { get; set; }
    public int DeviceType { get; set; } // 0 = Desktop, 1 = Mobile
    public int? ConfigurationId { get; set; }
}

public class TrackDocumentDownloadCommandValidator : AbstractValidator<TrackDocumentDownloadCommand>
{
    public TrackDocumentDownloadCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(50);
    }
}

public class TrackDocumentDownloadCommandHandler : IRequestHandler<TrackDocumentDownloadCommand, Result<bool>>
{
    private readonly IDocumentDownloadRepository _downloadRepository;
    private readonly ILogger<TrackDocumentDownloadCommandHandler> _logger;

    public TrackDocumentDownloadCommandHandler(
        IDocumentDownloadRepository downloadRepository,
        ILogger<TrackDocumentDownloadCommandHandler> logger)
    {
        _downloadRepository = downloadRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(TrackDocumentDownloadCommand request, CancellationToken ct)
    {
        var deviceType = (DeviceType)request.DeviceType;

        if (request.FileIds != null && request.FileIds.Any())
        {
            // Track multiple file downloads
            var downloads = request.FileIds.Select(fileId => DocumentDownload.Create(
                request.PropertyId,
                request.UserId,
                request.DocumentType,
                DirectoryFileId.From(fileId),
                request.FilePath,
                request.ConfigurationId,
                userIpAddress: request.UserIpAddress,
                deviceType: deviceType
            )).ToList();

            await _downloadRepository.AddRangeAsync(downloads, ct);

            _logger.LogInformation(
                "Tracked {Count} document downloads: PropertyId={PropertyId}, UserId={UserId}",
                downloads.Count, request.PropertyId, request.UserId);
        }
        else
        {
            // Track single download by path
            var download = DocumentDownload.Create(
                request.PropertyId,
                request.UserId,
                request.DocumentType,
                filePath: request.FilePath,
                configurationId: request.ConfigurationId,
                userIpAddress: request.UserIpAddress,
                deviceType: deviceType
            );

            await _downloadRepository.AddAsync(download, ct);

            _logger.LogInformation(
                "Tracked document download: PropertyId={PropertyId}, UserId={UserId}, Path={Path}",
                request.PropertyId, request.UserId, request.FilePath);
        }

        return Result<bool>.Success(true);
    }
}
