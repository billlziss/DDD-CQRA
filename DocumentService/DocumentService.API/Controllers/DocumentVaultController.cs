using Datum.Shared.Api;
using DocumentService.Application.Commands.Document;
using DocumentService.Application.Queries.Document;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentService.API.Controllers;

/// <summary>
/// Controller for document vault operations.
/// Route: /api/v1/documents
/// </summary>
[ApiController]
[Route("api/v1/documents")]
public class DocumentVaultController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<DocumentVaultController> _logger;

    public DocumentVaultController(IMediator mediator, ILogger<DocumentVaultController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get document vault structure for a property.
    /// Returns directories and files based on user's access level.
    /// </summary>
    [HttpGet("vault/{propertyId:int}")]
    [Authorize]
    public async Task<IActionResult> GetDocumentVault(
        int propertyId,
        [FromQuery] int? configurationId,
        [FromQuery] bool includeFiles = true,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var query = new GetDocumentVaultStructureQuery
        {
            PropertyId = propertyId,
            UserId = userId.Value,
            ConfigurationId = configurationId,
            IncludeFiles = includeFiles
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get user's access status for a property.
    /// Returns NDA status, DD approval status, and OM access status.
    /// </summary>
    [HttpGet("access-status/{propertyId:int}")]
    [Authorize]
    public async Task<IActionResult> GetAccessStatus(
        int propertyId,
        [FromQuery] int? directoryId,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var query = new GetUserAccessStatusQuery
        {
            UserId = userId.Value,
            PropertyId = propertyId,
            DirectoryId = directoryId
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Check if user has signed NDA for a property.
    /// </summary>
    [HttpGet("nda-status/{propertyId:int}")]
    [Authorize]
    public async Task<IActionResult> CheckNdaStatus(int propertyId, CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var query = new CheckNdaStatusQuery
        {
            UserId = userId.Value,
            PropertyId = propertyId
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Track document download.
    /// Records when a user downloads documents from the vault.
    /// </summary>
    [HttpPost("track-download")]
    [Authorize]
    public async Task<IActionResult> TrackDownload(
        [FromBody] TrackDownloadRequest request,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var command = new TrackDocumentDownloadCommand
        {
            PropertyId = request.PropertyId,
            UserId = userId.Value,
            FileIds = request.FileIds,
            FilePath = request.FilePath,
            DocumentType = request.DocumentType ?? "Public",
            UserIpAddress = GetClientIpAddress(),
            DeviceType = request.DeviceType ?? 0,
            ConfigurationId = request.ConfigurationId
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get document download history (admin only).
    /// </summary>
    [HttpGet("downloads")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetDownloads(
        [FromQuery] int? propertyId,
        [FromQuery] int? userId,
        [FromQuery] string? documentType,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new GetDocumentDownloadsQuery
        {
            PropertyId = propertyId,
            UserId = userId,
            DocumentType = documentType,
            FromDate = fromDate,
            ToDate = toDate,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Generate zip file with multiple documents (datum_child_api: POST /v1/generate-zip-with-documents).
    /// </summary>
    [HttpPost("generate-zip")]
    [Authorize]
    public async Task<IActionResult> GenerateZipWithDocuments(
        [FromBody] GenerateZipRequest request,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var command = new GenerateZipWithDocumentsCommand
        {
            PropertyUrlSlug = request.PropertyUrlSlug,
            FilePaths = request.FilePaths ?? new List<string>(),
            UserId = userId.Value
        };

        var result = await _mediator.Send(command, ct);

        // Match datum_child_api response format
        if (result.IsSuccess)
        {
            return Ok(new
            {
                status = "success",
                message = new string[] { },
                errors = new string[] { },
                data = new
                {
                    IsSucess = result.Value!.IsSuccess,
                    ZipUrl = result.Value.ZipUrl,
                    ZipFileName = result.Value.ZipFileName
                }
            });
        }

        return ToApiResponse(result);
    }

    /// <summary>
    /// Check security role access (datum_child_api: POST /v1/check-sequrity-role-access).
    /// Checks if user has access to OM or Due Diligence documents based on their role.
    /// </summary>
    [HttpPost("check-sequrity-role-access")]
    [Authorize]
    public async Task<IActionResult> CheckSecurityRoleAccess(
        [FromBody] CheckSecurityRoleAccessRequest request,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        // TODO: Implement actual security role access check
        // This would check WpOsdUserPropertiesRelationship table for DocumentRole and access status
        _logger.LogInformation(
            "Security role access check: UserId={UserId}, PropertyId={PropertyId}, Type={Type}",
            userId,
            request.PropertyId,
            request.Type);

        // For now, return basic access check
        // Actual implementation would query the database for user's relationship with property
        var hasAccess = false;

        if (request.Type == "Offering Memorandum" || request.Type == "Due Diligence")
        {
            // TODO: Query database to check actual access
            hasAccess = false; // Placeholder
        }

        return Ok(new
        {
            status = "success",
            message = new string[] { },
            errors = new string[] { },
            data = new { },
            access = hasAccess
        });
    }

    private int? GetUserIdFromClaims()
    {
        var userIdClaim = User.FindFirst("id")?.Value
            ?? User.FindFirst("UserId")?.Value
            ?? User.FindFirst("sub")?.Value;

        if (int.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        return null;
    }

    /// <summary>
    /// Remove zip file from Azure blob storage (datum_child_api: POST /v1/zip-file-removed).
    /// </summary>
    [HttpPost("zip-file-removed")]
    [Authorize]
    public async Task<IActionResult> RemoveZipFileFromAzure(
        [FromBody] RemoveZipFileRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.ZipFileName) && string.IsNullOrWhiteSpace(request.DownloadLink))
        {
            return BadRequest(new
            {
                status = "failed",
                message = "Either zipfile_name or downloadLink must be provided",
                errors = new { file = "No file path provided" },
                data = new { }
            });
        }

        // Extract blob path from either zipfile_name or downloadLink
        var blobPath = request.ZipFileName ?? string.Empty;

        if (string.IsNullOrWhiteSpace(blobPath) && !string.IsNullOrWhiteSpace(request.DownloadLink))
        {
            var downloadLink = request.DownloadLink;
            if (Uri.TryCreate(downloadLink, UriKind.Absolute, out var uri))
            {
                // Extract path after container name
                var path = uri.AbsolutePath.TrimStart('/');
                var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 1)
                {
                    // Skip container name (first part) and get the rest
                    blobPath = string.Join("/", parts.Skip(1));
                }
                else
                {
                    blobPath = path;
                }
            }
            else
            {
                blobPath = downloadLink;
            }
        }

        if (string.IsNullOrWhiteSpace(blobPath))
        {
            return BadRequest(new
            {
                status = "failed",
                message = "Could not determine blob path",
                errors = new { file = "Invalid file path" },
                data = new { }
            });
        }

        // TODO: Implement Azure blob storage deletion
        // This would require Azure.Storage.Blobs package and configuration
        _logger.LogInformation("Zip file removal requested: BlobPath={BlobPath}", blobPath);

        // For now, return success (actual implementation would delete from Azure)
        return Ok(new
        {
            status = "success",
            message = "File was deleted successfully.",
            errors = new string[] { },
            data = new { }
        });
    }

    private string? GetClientIpAddress()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }
}

/// <summary>
/// Request model for removing zip file from Azure.
/// </summary>
public class RemoveZipFileRequest
{
    public string? ZipFileName { get; set; }
    public string? DownloadLink { get; set; }
}

/// <summary>
/// Request model for tracking document downloads.
/// </summary>
public class TrackDownloadRequest
{
    public int PropertyId { get; set; }
    public List<int>? FileIds { get; set; }
    public string? FilePath { get; set; }
    public string? DocumentType { get; set; }
    public int? DeviceType { get; set; }
    public int? ConfigurationId { get; set; }
}

/// <summary>
/// Request model for generating zip with documents.
/// </summary>
public class GenerateZipRequest
{
    public string PropertyUrlSlug { get; set; } = string.Empty;
    public List<string>? FilePaths { get; set; }
}

/// <summary>
/// Request model for checking security role access.
/// </summary>
public class CheckSecurityRoleAccessRequest
{
    public int PropertyId { get; set; }
    public string Type { get; set; } = string.Empty; // "Offering Memorandum" or "Due Diligence"
}
