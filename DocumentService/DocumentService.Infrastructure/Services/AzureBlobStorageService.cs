using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using DocumentService.Domain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.IO.Compression;
using DomainBlobInfo = DocumentService.Domain.Services.BlobInfo;

namespace DocumentService.Infrastructure.Services;

/// <summary>
/// Azure Blob Storage implementation of IBlobStorageService.
/// </summary>
public class AzureBlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly ILogger<AzureBlobStorageService> _logger;

    public AzureBlobStorageService(
        IConfiguration configuration,
        ILogger<AzureBlobStorageService> logger)
    {
        var connectionString = configuration["AzureStorage:ConnectionString"]
            ?? configuration.GetConnectionString("AzureStorage");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Azure Storage connection string is not configured");
        }

        _blobServiceClient = new BlobServiceClient(connectionString);
        _logger = logger;
    }

    public async Task<string> UploadAsync(
        string containerName,
        string blobPath,
        Stream content,
        string contentType,
        CancellationToken ct = default)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(cancellationToken: ct);

            var blobClient = containerClient.GetBlobClient(blobPath);
            await blobClient.UploadAsync(content, new BlobHttpHeaders { ContentType = contentType }, cancellationToken: ct);

            _logger.LogInformation("Uploaded blob: {Container}/{Path}", containerName, blobPath);
            return blobClient.Uri.ToString();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload blob: {Container}/{Path}", containerName, blobPath);
            throw;
        }
    }

    public async Task<Stream?> DownloadAsync(
        string containerName,
        string blobPath,
        CancellationToken ct = default)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobPath);

            if (!await blobClient.ExistsAsync(ct))
            {
                _logger.LogWarning("Blob not found: {Container}/{Path}", containerName, blobPath);
                return null;
            }

            var response = await blobClient.DownloadAsync(ct);
            return response.Value.Content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to download blob: {Container}/{Path}", containerName, blobPath);
            throw;
        }
    }

    public async Task<string> GetSasUrlAsync(
        string containerName,
        string blobPath,
        TimeSpan expiresIn,
        CancellationToken ct = default)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobPath);

            if (!await blobClient.ExistsAsync(ct))
            {
                _logger.LogWarning("Blob not found for SAS generation: {Container}/{Path}", containerName, blobPath);
                return string.Empty;
            }

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = containerName,
                BlobName = blobPath,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.Add(expiresIn)
            };
            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            var sasUri = blobClient.GenerateSasUri(sasBuilder);
            return sasUri.ToString();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate SAS URL: {Container}/{Path}", containerName, blobPath);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(
        string containerName,
        string blobPath,
        CancellationToken ct = default)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobPath);

            var response = await blobClient.DeleteIfExistsAsync(cancellationToken: ct);
            _logger.LogInformation("Deleted blob: {Container}/{Path}, Existed: {Existed}",
                containerName, blobPath, response.Value);
            return response.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete blob: {Container}/{Path}", containerName, blobPath);
            throw;
        }
    }

    public async Task<bool> ExistsAsync(
        string containerName,
        string blobPath,
        CancellationToken ct = default)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobPath);
            return await blobClient.ExistsAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check blob existence: {Container}/{Path}", containerName, blobPath);
            throw;
        }
    }

    public async Task<IEnumerable<DomainBlobInfo>> ListBlobsAsync(
        string containerName,
        string? prefix = null,
        CancellationToken ct = default)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobs = new List<DomainBlobInfo>();

            await foreach (var blobItem in containerClient.GetBlobsAsync(prefix: prefix, cancellationToken: ct))
            {
                blobs.Add(new DomainBlobInfo
                {
                    Name = blobItem.Name,
                    ContentType = blobItem.Properties.ContentType,
                    Size = blobItem.Properties.ContentLength,
                    LastModified = blobItem.Properties.LastModified,
                    IsDirectory = false
                });
            }

            return blobs;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to list blobs: {Container}/{Prefix}", containerName, prefix);
            throw;
        }
    }

    public async Task<Stream> CreateZipAsync(
        string containerName,
        IEnumerable<string> blobPaths,
        CancellationToken ct = default)
    {
        var memoryStream = new MemoryStream();
        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var blobPath in blobPaths)
            {
                var content = await DownloadAsync(containerName, blobPath, ct);
                if (content == null) continue;

                var fileName = Path.GetFileName(blobPath);
                var entry = archive.CreateEntry(fileName, CompressionLevel.Optimal);
                using var entryStream = entry.Open();
                await content.CopyToAsync(entryStream, ct);
            }
        }

        memoryStream.Position = 0;
        return memoryStream;
    }
}
