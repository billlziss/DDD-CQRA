using Datum.Shared.Api;
using DocumentService.Domain.Services;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Document;

/// <summary>
/// Command to generate a zip file containing multiple documents.
/// datum_child_api: POST /v1/generate-zip-with-documents
/// </summary>
public class GenerateZipWithDocumentsCommand : IRequest<Result<GenerateZipWithDocumentsResponse>>
{
    public string PropertyUrlSlug { get; set; } = string.Empty;
    public List<string> FilePaths { get; set; } = new();
    public int UserId { get; set; }
}

public class GenerateZipWithDocumentsResponse
{
    public string ZipUrl { get; set; } = string.Empty;
    public string ZipFileName { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}

public class GenerateZipWithDocumentsCommandHandler : IRequestHandler<GenerateZipWithDocumentsCommand, Result<GenerateZipWithDocumentsResponse>>
{
    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GenerateZipWithDocumentsCommandHandler> _logger;

    public GenerateZipWithDocumentsCommandHandler(
        IBlobStorageService blobStorageService,
        IConfiguration configuration,
        ILogger<GenerateZipWithDocumentsCommandHandler> logger)
    {
        _blobStorageService = blobStorageService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<GenerateZipWithDocumentsResponse>> Handle(GenerateZipWithDocumentsCommand request, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrEmpty(request.PropertyUrlSlug))
            {
                return Result<GenerateZipWithDocumentsResponse>.Failure("Property URL slug is required");
            }

            if (request.FilePaths == null || !request.FilePaths.Any())
            {
                return Result<GenerateZipWithDocumentsResponse>.Failure("At least one file path is required");
            }

            // Get container name from configuration
            var containerName = _configuration["AzureStorage:DocumentContainer"]
                ?? _configuration["AzureStorage:ContainerName"]
                ?? _configuration["BlobStorage:DocumentContainer"]
                ?? "documents";

            _logger.LogInformation("Generating zip file: PropertyUrlSlug={PropertyUrlSlug}, FileCount={FileCount}, UserId={UserId}",
                request.PropertyUrlSlug, request.FilePaths.Count, request.UserId);

            // Create zip file from blob paths
            var zipStream = await _blobStorageService.CreateZipAsync(
                containerName,
                request.FilePaths,
                ct);

            // Generate unique zip filename
            var zipFileName = $"documents_{request.PropertyUrlSlug}_{DateTime.UtcNow:yyyyMMddHHmmss}.zip";
            var zipBlobPath = $"temp-zips/{request.PropertyUrlSlug}/{zipFileName}";

            // Upload zip to blob storage
            await _blobStorageService.UploadAsync(
                containerName,
                zipBlobPath,
                zipStream,
                "application/zip",
                ct);

            // Generate SAS URL for download (valid for 24 hours)
            var sasUrl = await _blobStorageService.GetSasUrlAsync(
                containerName,
                zipBlobPath,
                TimeSpan.FromHours(24),
                ct);

            _logger.LogInformation("Zip file generated successfully: PropertyUrlSlug={PropertyUrlSlug}, ZipFileName={ZipFileName}, UserId={UserId}",
                request.PropertyUrlSlug, zipFileName, request.UserId);

            return Result<GenerateZipWithDocumentsResponse>.Success(new GenerateZipWithDocumentsResponse
            {
                ZipUrl = sasUrl,
                ZipFileName = zipFileName,
                IsSuccess = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating zip file: PropertyUrlSlug={PropertyUrlSlug}, UserId={UserId}",
                request.PropertyUrlSlug, request.UserId);
            return Result<GenerateZipWithDocumentsResponse>.Failure(
                "An error occurred while generating the zip file. Please try again later.");
        }
    }
}

