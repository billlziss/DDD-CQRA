using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.API.Queries;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace CompanyEnrichment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public sealed class CompaniesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CompaniesController(IMediator mediator) => _mediator = mediator;

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(CompanyModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            Result<CompanyModel> result = await _mediator.Send(new GetCompanyByIdQuery(id), ct);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
        }

        [HttpGet("by-domain/{domain}")]
        [ProducesResponseType(typeof(CompanyModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByDomain(string domain, CancellationToken ct)
        {
            Result<CompanyModel> result = await _mediator.Send(new GetCompanyByDomainQuery(domain), ct);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<CompanySummaryModel>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Search(
            [FromQuery] string? search, [FromQuery] string? industry,
            [FromQuery] EnrichmentStatus? status, [FromQuery] int? minScore,
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            // Uses Domain.Interfaces.PagedResult and Domain.Interfaces.CompanySummaryDto
            var query = new SearchCompaniesQuery(search, industry, status, minScore, page, pageSize);
            return Ok(await _mediator.Send(query, ct));
        }

        [HttpPost]
        [ProducesResponseType(typeof(CompanyModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateCompanyRequestModel request, CancellationToken ct)
        {
            var command = new CreateCompanyCommand(request.Name, request.Domain, request.EnrichImmediately);
            var result = await _mediator.Send(command, ct);

            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ResultErrorType.Conflict => Conflict(new { error = result.Error }),
                    _ => BadRequest(new { error = result.Error })
                };
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPost("{id:guid}/enrich")]
        [ProducesResponseType(typeof(EnrichmentResultModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Enrich(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new EnrichCompanyCommand(id), ct);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
        }

        [HttpPost("{id:guid}/refresh")]
        [ProducesResponseType(typeof(EnrichmentResultModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Refresh(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new RefreshEnrichmentCommand(id), ct);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
        }

        [HttpPost("bulk-enrich")]
        [ProducesResponseType(typeof(BulkEnrichResultModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> BulkEnrich([FromBody] BulkEnrichRequest request, CancellationToken ct)
        {
            var result = await _mediator.Send(new BulkEnrichCommand(request.CompanyIds), ct);
            return Ok(result.Value);
        }
    }
}
