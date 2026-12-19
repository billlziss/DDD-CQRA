using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Agreement;

/// <summary>
/// Command to download an existing signed confidential agreement.
/// datum_child_api: POST /v1/download-existing-ca
/// </summary>
public class DownloadExistingCACommand : IRequest<Result<DownloadExistingCAResponse>>
{
    public int UserId { get; set; }
    public string DocId { get; set; } = string.Empty;
    public string? UserIpAddress { get; set; }
}

public class DownloadExistingCAResponse
{
    public string Url { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Type { get; set; } = "agreement";
}

public class DownloadExistingCACommandHandler : IRequestHandler<DownloadExistingCACommand, Result<DownloadExistingCAResponse>>
{
    private readonly IAgreementRepository _agreementRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DownloadExistingCACommandHandler> _logger;

    public DownloadExistingCACommandHandler(
        IAgreementRepository agreementRepository,
        IBlobStorageService blobStorageService,
        IConfiguration configuration,
        ILogger<DownloadExistingCACommandHandler> logger)
    {
        _agreementRepository = agreementRepository;
        _blobStorageService = blobStorageService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<DownloadExistingCAResponse>> Handle(DownloadExistingCACommand request, CancellationToken ct)
    {
        try
        {
            // Find agreement by DocId and UserId
            var agreement = await _agreementRepository.GetByDocIdAndUserIdAsync(request.DocId, request.UserId, ct);

            if (agreement == null)
            {
                _logger.LogWarning("Agreement not found for download: DocId={DocId}, UserId={UserId}",
                    request.DocId, request.UserId);
                return Result<DownloadExistingCAResponse>.NotFound("Agreement not found");
            }

            if (string.IsNullOrEmpty(agreement.DocId) || string.IsNullOrEmpty(agreement.PdfFileName))
            {
                _logger.LogWarning("Agreement PDF not available: DocId={DocId}, UserId={UserId}",
                    request.DocId, request.UserId);
                return Result<DownloadExistingCAResponse>.Failure("Agreement PDF not available");
            }

            // Generate SAS URL for the signed PDF
            // Try multiple configuration keys for container name
            var containerName = _configuration["AzureStorage:AgreementContainer"]
                ?? _configuration["AzureStorage:ContainerName"]
                ?? _configuration["BlobStorage:AgreementContainer"]
                ?? "agreements";

            // Try different blob path formats
            var blobPath = $"PropertyCASignedDocuments/{agreement.DocId}/{agreement.PdfFileName}";

            // If the standard path doesn't exist, try alternative paths
            var exists = await _blobStorageService.ExistsAsync(containerName, blobPath, ct);
            if (!exists)
            {
                // Try alternative path format
                blobPath = $"{agreement.DocId}/{agreement.PdfFileName}";
                exists = await _blobStorageService.ExistsAsync(containerName, blobPath, ct);
            }

            if (!exists)
            {
                _logger.LogWarning("Agreement PDF blob not found: Container={Container}, Path={Path}",
                    containerName, blobPath);
                return Result<DownloadExistingCAResponse>.NotFound("Agreement PDF file not found in storage");
            }

            // Generate SAS URL valid for 1 hour
            var sasUrl = await _blobStorageService.GetSasUrlAsync(
                containerName,
                blobPath,
                TimeSpan.FromHours(1),
                ct);

            _logger.LogInformation("Generated download URL for existing CA: DocId={DocId}, UserId={UserId}, FileName={FileName}",
                request.DocId, request.UserId, agreement.PdfFileName);

            return Result<DownloadExistingCAResponse>.Success(new DownloadExistingCAResponse
            {
                Url = sasUrl,
                FileName = agreement.PdfFileName,
                Type = "agreement"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading existing CA: DocId={DocId}, UserId={UserId}",
                request.DocId, request.UserId);
            return Result<DownloadExistingCAResponse>.Failure("An error occurred while retrieving the agreement. Please try again later.");
        }
    }
}

