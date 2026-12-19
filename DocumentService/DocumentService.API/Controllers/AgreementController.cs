using Datum.Shared.Api;
using DocumentService.Application.Commands.Agreement;
using DocumentService.Application.Queries.Agreement;
using DocumentService.Application.Queries.Blob;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentService.API.Controllers;

/// <summary>
/// Controller for agreement/NDA operations and access request management.
/// Route: /api/v1/agreements
/// </summary>
[ApiController]
[Route("api/v1/agreements")]
public class AgreementController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AgreementController> _logger;

    public AgreementController(IMediator mediator, ILogger<AgreementController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    #region NDA/Agreement Operations

    /// <summary>
    /// Sign confidential agreement/NDA for a property.
    /// datum_child_api: POST /v1/sign-agreement
    /// </summary>
    [HttpPost("sign")]
    [Authorize]
    public async Task<IActionResult> SignAgreement(
        [FromBody] SignAgreementRequest request,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        var userEmail = GetUserEmailFromClaims();

        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var command = new SignAgreementCommand
        {
            PropertyId = request.PropertyId,
            UserId = userId.Value,
            UserName = request.UserName ?? string.Empty,
            UserEmail = request.UserEmail ?? userEmail ?? string.Empty,
            CompanyName = request.CompanyName,
            UserAddress = request.UserAddress,
            Signature = request.Signature,
            IpAddress = GetClientIpAddress(),
            ConfigurationId = request.ConfigurationId,
            PropertyName = request.PropertyName
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get agreement details for a user and property.
    /// </summary>
    [HttpGet("{propertyId:int}")]
    [Authorize]
    public async Task<IActionResult> GetAgreement(
        int propertyId,
        [FromQuery] bool includePdfUrl = true,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var query = new GetAgreementQuery
        {
            UserId = userId.Value,
            PropertyId = propertyId,
            IncludePdfUrl = includePdfUrl
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    #endregion

    #region OM Access Operations

    /// <summary>
    /// Request OM (Offering Memorandum) access for a directory.
    /// datum_child_api: POST /v1/request-om-access
    /// </summary>
    [HttpPost("om-access/request")]
    [Authorize]
    public async Task<IActionResult> RequestOMAccess(
        [FromBody] RequestOMAccessRequest request,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        var userEmail = GetUserEmailFromClaims();

        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var command = new RequestOMAccessCommand
        {
            PropertyId = request.PropertyId,
            DirectoryId = request.DirectoryId,
            UserId = userId.Value,
            UserEmail = request.UserEmail ?? userEmail,
            IndustryRoleId = request.IndustryRoleId,
            ConfigurationId = request.ConfigurationId
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Approve OM access request (admin only).
    /// </summary>
    [HttpPost("om-access/{accessId:int}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApproveOMAccess(
        int accessId,
        CancellationToken ct = default)
    {
        var approvedBy = GetUserIdFromClaims();
        if (approvedBy == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var command = new ApproveOMAccessCommand
        {
            AccessId = accessId,
            ApprovedBy = approvedBy.Value
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    #endregion

    #region Due Diligence Access Operations

    /// <summary>
    /// Request Due Diligence access for a property.
    /// Requires NDA to be signed first.
    /// datum_child_api: POST /v1/request-dd-access
    /// </summary>
    [HttpPost("dd-access/request")]
    [Authorize]
    public async Task<IActionResult> RequestDDAccess(
        [FromBody] RequestDDAccessRequest request,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var command = new RequestDDAccessCommand
        {
            PropertyId = request.PropertyId,
            UserId = userId.Value,
            ConfigurationId = request.ConfigurationId
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Approve Due Diligence access request (admin only).
    /// </summary>
    [HttpPost("dd-access/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApproveDDAccess(
        [FromBody] ApproveDDAccessRequest request,
        CancellationToken ct = default)
    {
        var approvedBy = GetUserIdFromClaims();
        if (approvedBy == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var command = new ApproveDDAccessCommand
        {
            UserId = request.UserId,
            PropertyId = request.PropertyId,
            ApprovedBy = approvedBy.Value
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    #endregion

    #region Access Requests Management (Admin)

    /// <summary>
    /// Get all access requests for a property (admin only).
    /// Returns both OM and DD access requests.
    /// </summary>
    [HttpGet("access-requests/{propertyId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAccessRequests(
        int propertyId,
        [FromQuery] string? accessType,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new GetAccessRequestsQuery
        {
            PropertyId = propertyId,
            AccessType = accessType,
            Status = status,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    #endregion

    #region Blob Validation

    /// <summary>
    /// Validate agreement PDFs exist in blob storage.
    /// Corresponds to BlobStorageController.index from datum_child_api.
    /// Admin only endpoint for maintenance/validation.
    /// </summary>
    [HttpGet("validate-blobs")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ValidateAgreementBlobs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100,
        CancellationToken ct = default)
    {
        var query = new ValidateAgreementBlobsQuery
        {
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    #endregion

    /// <summary>
    /// Download existing signed confidential agreement (datum_child_api: POST /v1/download-existing-ca).
    /// </summary>
    [HttpPost("download-existing-ca")]
    [Authorize]
    public async Task<IActionResult> DownloadExistingCA(
        [FromBody] DownloadExistingCARequest request,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        var command = new DownloadExistingCACommand
        {
            UserId = userId.Value,
            DocId = request.DocId,
            UserIpAddress = GetClientIpAddress()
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
                data = new { },
                URL = result.Value!.Url,
                FileName = result.Value.FileName,
                type = result.Value.Type
            });
        }

        return ToApiResponse(result);
    }

    /// <summary>
    /// Track CA property access (datum_child_api: POST /v1/ca-property-tracking).
    /// Tracks when a user accesses a property's confidential agreement.
    /// </summary>
    [HttpPost("ca-property-tracking")]
    [Authorize]
    public async Task<IActionResult> CaPropertyTracking(
        [FromBody] CaPropertyTrackingRequest request,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();
        if (userId == null)
        {
            return Unauthorized(new { error = "User ID not found in token" });
        }

        // TODO: Implement CA property tracking
        // This would insert/update tracking records in NdaTracker or similar table
        _logger.LogInformation(
            "CA property tracking: UserId={UserId}, PropertyId={PropertyId}",
            userId,
            request.PropertyId);

        return Ok(new
        {
            status = "success",
            message = new string[] { },
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Create CA sign blob storage (datum_child_api: GET /v1/create-ca-sign-blobstorage).
    /// Maintenance endpoint to create missing CA signed documents in blob storage.
    /// Admin only.
    /// </summary>
    [HttpGet("create-ca-sign-blobstorage")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCaSignBlobStorage(
        [FromQuery] List<string>? docIds = null,
        CancellationToken ct = default)
    {
        // TODO: Implement CA sign blob storage creation
        // This would generate PDFs for missing CA signed documents and upload to blob storage
        _logger.LogInformation(
            "Create CA sign blob storage requested: DocIds={Count}",
            docIds?.Count ?? 0);

        var createdFiles = new List<string>();

        // Placeholder - actual implementation would:
        // 1. Get list of DocIds (from parameter or query NdaTracker table)
        // 2. For each DocId, generate the signed CA PDF
        // 3. Upload to Azure blob storage
        // 4. Return list of created file URLs

        return Ok(new
        {
            status = "success",
            message = new string[] { },
            errors = new string[] { },
            data = createdFiles
        });
    }

    #region Health Check

    /// <summary>
    /// Health check endpoint.
    /// </summary>
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }

    #endregion

    #region Helper Methods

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

    private string? GetUserEmailFromClaims()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
            ?? User.FindFirst("email")?.Value;
    }

    private string? GetClientIpAddress()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }

    #endregion
}

#region Request Models

/// <summary>
/// Request model for signing agreement/NDA.
/// </summary>
public class SignAgreementRequest
{
    public int PropertyId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public string? CompanyName { get; set; }
    public string? UserAddress { get; set; }
    public string? Signature { get; set; }
    public int? ConfigurationId { get; set; }
    public string? PropertyName { get; set; }
}

/// <summary>
/// Request model for requesting OM access.
/// </summary>
public class RequestOMAccessRequest
{
    public int PropertyId { get; set; }
    public int DirectoryId { get; set; }
    public string? UserEmail { get; set; }
    public int? IndustryRoleId { get; set; }
    public int? ConfigurationId { get; set; }
}

/// <summary>
/// Request model for requesting DD access.
/// </summary>
public class RequestDDAccessRequest
{
    public int PropertyId { get; set; }
    public int? ConfigurationId { get; set; }
}

/// <summary>
/// Request model for approving DD access.
/// </summary>
public class ApproveDDAccessRequest
{
    public int UserId { get; set; }
    public int PropertyId { get; set; }
}

/// <summary>
/// Request model for downloading existing CA.
/// </summary>
public class DownloadExistingCARequest
{
    public string DocId { get; set; } = string.Empty;
}

/// <summary>
/// Request model for CA property tracking.
/// </summary>
public class CaPropertyTrackingRequest
{
    public int PropertyId { get; set; }
}

#endregion
