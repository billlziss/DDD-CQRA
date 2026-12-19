using PropertyService.Application.Commands.Property;
using PropertyService.Application.Models;
using PropertyService.Application.Queries.Property;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers;

/// <summary>
/// Public controller for property operations (datum_child_api patterns).
/// This controller handles public-facing operations from the child site.
/// Route: /api/v1/properties
/// </summary>
[ApiController]
[Route("api/v1/properties")]
public class PropertyController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PropertyController> _logger;

    public PropertyController(IMediator mediator, ILogger<PropertyController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Search/list properties (datum_child_api: POST /v1/property).
    /// Supports basic and advanced filtering.
    /// Public endpoint (APIToken middleware equivalent).
    /// </summary>
    [HttpPost("search")] // Matches POST /api/v1/properties/search
    [AllowAnonymous]
    public async Task<IActionResult> SearchProperties([FromBody] AdvancedSearchRequestModel? request, CancellationToken ct)
    {
        var query = new SearchPropertiesQuery
        {
            ConfigurationId = request?.ConfigurationId,
            PropertyStatusId = request?.PropertyStatusId,
            EntityStatusId = request?.EntityStatusId,
            IsFeatured = request?.IsFeatured,
            Locations = request?.Locations,
            AdvancedLocations = request?.AdvancedLocations,
            Keyword = request?.Keyword,
            PropertySearch = request?.PropertySearch,
            States = request?.States,
            Cities = request?.Cities,
            ZipCode = request?.ZipCode,
            PropertyType = request?.PropertyType,
            PropertyFilter = request?.PropertyFilter,
            MinPrice = request?.MinPrice,
            MaxPrice = request?.MaxPrice,
            MinPricePSF = request?.MinPricePSF,
            MaxPricePSF = request?.MaxPricePSF,
            MinSqFeet = request?.MinSqFeet,
            MaxSqFeet = request?.MaxSqFeet,
            MinLotSize = request?.MinLotSize,
            MaxLotSize = request?.MaxLotSize,
            MinYearBuilt = request?.MinYearBuilt,
            MaxYearBuilt = request?.MaxYearBuilt,
            DayOnMarketFrom = request?.DayOnMarketFrom,
            DayOnMarketTo = request?.DayOnMarketTo,
            MinCapRate = request?.MinCapRate,
            MaxCapRate = request?.MaxCapRate,
            MinNOI = request?.MinNOI,
            MaxNOI = request?.MaxNOI,
            AcquisitionCriteriaTypes = request?.AcquisitionCriteriaTypes,
            AcquisitionCriteriaSubTypes = request?.AcquisitionCriteriaSubTypes,
            PageNumber = request?.PageNumber ?? 1,
            PageSize = request?.PageSize ?? 20,
            SortColumn = request?.SortColumn,
            SortOrder = request?.SortOrder
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }
    
    /// <summary>
    /// Get total count of properties matching filter criteria.
    /// </summary>
    [HttpPost("search/total")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTotalByFilter([FromBody] AdvancedSearchRequestModel? request, CancellationToken ct)
    {
        var query = new GetTotalByFilterQuery
        {
            ConfigurationId = request?.ConfigurationId,
            PropertyStatusId = request?.PropertyStatusId,
            EntityStatusId = request?.EntityStatusId,
            IsFeatured = request?.IsFeatured,
            Locations = request?.Locations,
            AdvancedLocations = request?.AdvancedLocations,
            Keyword = request?.Keyword,
            PropertySearch = request?.PropertySearch,
            States = request?.States,
            Cities = request?.Cities,
            ZipCode = request?.ZipCode,
            PropertyType = request?.PropertyType,
            PropertyFilter = request?.PropertyFilter,
            MinPrice = request?.MinPrice,
            MaxPrice = request?.MaxPrice,
            MinPricePSF = request?.MinPricePSF,
            MaxPricePSF = request?.MaxPricePSF,
            MinSqFeet = request?.MinSqFeet,
            MaxSqFeet = request?.MaxSqFeet,
            MinLotSize = request?.MinLotSize,
            MaxLotSize = request?.MaxLotSize,
            MinYearBuilt = request?.MinYearBuilt,
            MaxYearBuilt = request?.MaxYearBuilt,
            DayOnMarketFrom = request?.DayOnMarketFrom,
            DayOnMarketTo = request?.DayOnMarketTo,
            MinCapRate = request?.MinCapRate,
            MaxCapRate = request?.MaxCapRate,
            MinNOI = request?.MinNOI,
            MaxNOI = request?.MaxNOI,
            AcquisitionCriteriaTypes = request?.AcquisitionCriteriaTypes,
            AcquisitionCriteriaSubTypes = request?.AcquisitionCriteriaSubTypes
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get a property by ID (datum_child_api: GET /v1/property/{id}/{name}/{prType?}).
    /// Note: name and prType parameters are optional for compatibility.
    /// </summary>
    [HttpGet("{id:int}")]
    [HttpGet("{id:int}/{name?}/{prType?}")] // Matches GET /v1/property/{id}/{name}/{prType?}
    [AllowAnonymous]
    public async Task<IActionResult> GetProperty(int id, [FromRoute] string? name = null, [FromRoute] string? prType = null, CancellationToken ct = default)
    {
        var query = new GetPropertyQuery { PropertyId = id };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get a property by hash ID (datum_api: GET /Property/Get).
    /// </summary>
    [HttpGet("hash/{hashId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPropertyByHash(string hashId, CancellationToken ct)
    {
        var query = new GetPropertyQuery { HashId = hashId };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get a property by URL slug.
    /// </summary>
    [HttpGet("slug/{urlSlug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPropertyBySlug(string urlSlug, CancellationToken ct)
    {
        var query = new GetPropertyQuery { UrlSlug = urlSlug };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get a property preview (datum_child_api: GET /v1/get-property-preview/{id}/{name}).
    /// Note: name parameter is optional for compatibility.
    /// </summary>
    [HttpGet("get-property-preview/{id:int}")]
    [HttpGet("get-property-preview/{id:int}/{name?}")] // Matches GET /v1/get-property-preview/{id}/{name}
    [HttpGet("{id:int}/preview")] // Alternative route
    [AllowAnonymous]
    public async Task<IActionResult> GetPropertyPreview(int id, [FromRoute] string? name = null, CancellationToken ct = default)
    {
        var query = new GetPropertyPreviewQuery { PropertyId = id };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Create a new property (admin only).
    /// Note: For datum_api patterns, use PropertyAdminController.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyRequestModel request, CancellationToken ct)
    {
        var command = new CreatePropertyCommand
        {
            Name = request.Name,
            Title = request.Title,
            MetaDescription = request.MetaDescription,
            CreatedBy = request.CreatedBy,
            ConfigurationId = request.ConfigurationId
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Update an existing property (admin only).
    /// Note: For datum_api patterns, use PropertyAdminController.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateProperty(int id, [FromBody] UpdatePropertyRequestModel request, CancellationToken ct)
    {
        var command = new UpdatePropertyCommand
        {
            PropertyId = id,
            Title = request.Title,
            MetaDescription = request.MetaDescription,
            PropertyContent = request.PropertyContent,
            CDDescription = request.CDDescription,
            UpdatedBy = request.UpdatedBy
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Delete (soft delete) a property (admin only).
    /// Note: For datum_api patterns, use PropertyAdminController.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProperty(int id, CancellationToken ct)
    {
        var command = new DeletePropertyCommand { PropertyId = id };
        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }
    
    /// <summary>
    /// Get featured property listings (datum_api: GET /Property/GetFeaturedListings).
    /// </summary>
    [HttpGet("featured")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeaturedListings([FromQuery] int? userId, [FromQuery] int? configurationId, CancellationToken ct)
    {
        var query = new GetFeaturedListingsQuery
        {
            UserId = userId,
            ConfigurationId = configurationId
        };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }
    
    /// <summary>
    /// Get property by GUID (datum_child_api: POST /v1/get-property-by-guid).
    /// </summary>
    [HttpPost("get-property-by-guid")] // Matches POST /v1/get-property-by-guid
    [HttpPost("by-guid")] // Alternative route
    [AllowAnonymous]
    public async Task<IActionResult> GetPropertyByGuid([FromBody] GetPropertyByGuidRequestModel request, CancellationToken ct)
    {
        var query = new GetPropertyByGuidQuery { Guid = request.Guid };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get my property list (datum_child_api: POST /v1/my-property-list).
    /// Requires authentication.
    /// </summary>
    [HttpPost("my-property-list")]
    [HttpPost("my-listings")] // Alternative route
    [Authorize]
    public async Task<IActionResult> GetMyPropertyList([FromBody] GetMyPropertyListRequestModel? request, CancellationToken ct)
    {
        // Get user ID from claims
        var userIdClaim = User.FindFirst("sub")?.Value ?? User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return BadRequest("User ID not found in token");
        }

        var userId = int.Parse(userIdClaim);
        var query = new SearchPropertiesQuery
        {
            ConfigurationId = request?.ConfigurationId,
            PageNumber = request?.PageNumber ?? 1,
            PageSize = request?.PageSize ?? 20
        };

        // TODO: Filter by user's properties (agent listings, etc.)
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get property highlights (datum_child_api: POST /v1/Highlights).
    /// Returns the highlights configuration for a property.
    /// </summary>
    [HttpPost("highlights")]
    [HttpPost("Highlights")] // Legacy route for compatibility
    [AllowAnonymous]
    public async Task<IActionResult> GetPropertyHighlights([FromBody] GetPropertyHighlightsRequestModel request, CancellationToken ct)
    {
        var query = new GetPropertyHighlightsQuery
        {
            PropertyId = request.Id,
            PropertyType = request.PropertyType
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get new properties with images (datum_child_api: GET /property-new).
    /// Returns all properties with their associated images.
    /// </summary>
    [HttpGet("property-new")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPropertyNew(CancellationToken ct)
    {
        var query = new SearchPropertiesQuery
        {
            PageNumber = 1,
            PageSize = int.MaxValue // Get all properties
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Add press release history (datum_child_api: POST /v1/add-pressrelease).
    /// Records when a user accesses a property's press release.
    /// </summary>
    [HttpPost("add-pressrelease")]
    [Authorize]
    public async Task<IActionResult> AddPressReleaseHistory(
        [FromBody] AddPressReleaseHistoryRequest request,
        CancellationToken ct)
    {
        var userId = GetUserIdFromClaims();
        var command = new AddPressReleaseHistoryCommand
        {
            PropertyId = request.PropertyId,
            UserId = userId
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
                data = result.Value,
                FileURL = result.Value?.FileURL
            });
        }

        return ToApiResponse(result);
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
}

/// <summary>
/// Request model for adding press release history.
/// </summary>
public class AddPressReleaseHistoryRequest
{
    public int PropertyId { get; set; }
}

/// <summary>
/// Request model for getting user's property list.
/// </summary>
public class GetMyPropertyListRequestModel
{
    public int? ConfigurationId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>
/// Request model for getting property highlights.
/// </summary>
public class GetPropertyHighlightsRequestModel
{
    public int Id { get; set; }
    public int? PropertyType { get; set; } // 1 for Lease, 2 for Sale (optional)
}
