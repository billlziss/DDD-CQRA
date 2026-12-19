using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using MediatR;

namespace DocumentService.Application.Queries.Agreement;

/// <summary>
/// Query to get access requests (OM and DD) for a property.
/// </summary>
public class GetAccessRequestsQuery : IRequest<Result<AccessRequestsResponse>>
{
    public int PropertyId { get; set; }
    public string? AccessType { get; set; } // "OM", "DD", or null for both
    public string? Status { get; set; } // "Requested", "Approved", "Rejected", or null for all
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class AccessRequestsResponse
{
    public List<AccessRequestDto> Requests { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int PendingCount { get; set; }
}

public class AccessRequestDto
{
    public int Id { get; set; }
    public string AccessType { get; set; } = string.Empty; // "OM" or "DD"
    public int UserId { get; set; }
    public string? UserEmail { get; set; }
    public int PropertyId { get; set; }
    public int? DirectoryId { get; set; }
    public string? DirectoryName { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedBy { get; set; }
}

public class GetAccessRequestsQueryHandler
    : IRequestHandler<GetAccessRequestsQuery, Result<AccessRequestsResponse>>
{
    private readonly IDocumentOMAccessRepository _omAccessRepository;
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;
    private readonly IDirectoryRepository _directoryRepository;

    public GetAccessRequestsQueryHandler(
        IDocumentOMAccessRepository omAccessRepository,
        IUserPropertyRelationshipRepository relationshipRepository,
        IDirectoryRepository directoryRepository)
    {
        _omAccessRepository = omAccessRepository;
        _relationshipRepository = relationshipRepository;
        _directoryRepository = directoryRepository;
    }

    public async Task<Result<AccessRequestsResponse>> Handle(
        GetAccessRequestsQuery request,
        CancellationToken ct)
    {
        var allRequests = new List<AccessRequestDto>();
        var pendingCount = 0;

        // Get OM access requests
        if (request.AccessType == null || request.AccessType.Equals("OM", StringComparison.OrdinalIgnoreCase))
        {
            var directories = await _directoryRepository.GetByPropertyIdAsync(request.PropertyId, ct);
            var directoryIds = directories.Select(d => d.Id).ToList();
            var directoryDict = directories.ToDictionary(d => d.Id.Value, d => d.Name);

            // Performance: Get all OM access requests in a single batch query (prevents N+1)
            var omRequestsByDirectory = await _omAccessRepository.GetByDirectoryIdsAsync(directoryIds, ct);

            foreach (var directoryId in directoryIds)
            {
                if (!omRequestsByDirectory.TryGetValue(directoryId, out var omRequests))
                {
                    continue;
                }

                foreach (var omRequest in omRequests)
                {
                    if (request.Status != null &&
                        !omRequest.Access.ToString().Equals(request.Status, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    allRequests.Add(new AccessRequestDto
                    {
                        Id = omRequest.Id.Value,
                        AccessType = "OM",
                        UserId = omRequest.UserId,
                        UserEmail = omRequest.UserEmail,
                        PropertyId = request.PropertyId,
                        DirectoryId = omRequest.DirectoryId.Value,
                        DirectoryName = directoryDict.TryGetValue(omRequest.DirectoryId.Value, out var name) ? name : null,
                        Status = omRequest.Access.ToString(),
                        RequestedAt = omRequest.CreatedAt,
                        ApprovedAt = omRequest.Access == AccessRequestStatus.Approved ? omRequest.ModifiedAt : null,
                        ApprovedBy = omRequest.ModifiedBy
                    });

                    if (omRequest.Access == AccessRequestStatus.Requested)
                    {
                        pendingCount++;
                    }
                }
            }
        }

        // Get DD access requests
        if (request.AccessType == null || request.AccessType.Equals("DD", StringComparison.OrdinalIgnoreCase))
        {
            var ddRequests = await _relationshipRepository.GetByPropertyIdAsync(request.PropertyId, ct);

            foreach (var ddRequest in ddRequests.Where(r => r.DueDiligenceRequestStatus != DDRequestStatus.None))
            {
                if (request.Status != null)
                {
                    var matchStatus = request.Status.Equals("Requested", StringComparison.OrdinalIgnoreCase)
                        ? ddRequest.DueDiligenceRequestStatus == DDRequestStatus.Requested
                        : request.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase)
                            ? ddRequest.DdApproved
                            : false;

                    if (!matchStatus)
                    {
                        continue;
                    }
                }

                allRequests.Add(new AccessRequestDto
                {
                    Id = ddRequest.Id.Value,
                    AccessType = "DD",
                    UserId = ddRequest.UserId,
                    PropertyId = ddRequest.PropertyId,
                    Status = ddRequest.DdApproved ? "Approved" : ddRequest.DueDiligenceRequestStatus.ToString(),
                    RequestedAt = ddRequest.DdRequestedDate ?? ddRequest.CreatedAt,
                    ApprovedAt = ddRequest.DdApprovedDate,
                    ApprovedBy = ddRequest.DdApprovedBy
                });

                if (ddRequest.DueDiligenceRequestStatus == DDRequestStatus.Requested && !ddRequest.DdApproved)
                {
                    pendingCount++;
                }
            }
        }

        // Sort by requested date descending
        allRequests = allRequests.OrderByDescending(r => r.RequestedAt).ToList();

        // Apply pagination
        var totalCount = allRequests.Count;
        var pagedRequests = allRequests
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return Result<AccessRequestsResponse>.Success(new AccessRequestsResponse
        {
            Requests = pagedRequests,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize,
            PendingCount = pendingCount
        });
    }
}
