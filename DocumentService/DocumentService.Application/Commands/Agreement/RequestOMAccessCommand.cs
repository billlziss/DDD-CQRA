using Datum.Shared.Api;
using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Agreement;

/// <summary>
/// Command to request OM (Offering Memorandum) access.
/// </summary>
public class RequestOMAccessCommand : IRequest<Result<bool>>
{
    public int PropertyId { get; set; }
    public int DirectoryId { get; set; }
    public int UserId { get; set; }
    public string? UserEmail { get; set; }
    public int? IndustryRoleId { get; set; }
    public int? ConfigurationId { get; set; }
}

public class RequestOMAccessCommandValidator : AbstractValidator<RequestOMAccessCommand>
{
    public RequestOMAccessCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0);
        RuleFor(x => x.DirectoryId).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0);
    }
}

public class RequestOMAccessCommandHandler : IRequestHandler<RequestOMAccessCommand, Result<bool>>
{
    private readonly IDocumentOMAccessRepository _omAccessRepository;
    private readonly ILogger<RequestOMAccessCommandHandler> _logger;

    public RequestOMAccessCommandHandler(
        IDocumentOMAccessRepository omAccessRepository,
        ILogger<RequestOMAccessCommandHandler> logger)
    {
        _omAccessRepository = omAccessRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(RequestOMAccessCommand request, CancellationToken ct)
    {
        var directoryId = DirectoryId.From(request.DirectoryId);

        // Check existing access
        var existing = await _omAccessRepository.GetByUserAndDirectoryAsync(
            request.UserId, directoryId, ct);

        if (existing != null)
        {
            if (existing.Access == AccessRequestStatus.Approved)
            {
                return Result<bool>.Success(true); // Already approved
            }

            if (existing.Access == AccessRequestStatus.Requested)
            {
                return Result<bool>.Success(true); // Already pending
            }

            // Re-request if rejected
            existing.SetAccess(AccessRequestStatus.Requested, request.UserId);
            await _omAccessRepository.UpdateAsync(existing, ct);

            // Add history
            var history = DocumentOMAccessHistory.Create(
                existing.Id,
                AccessRequestStatus.Rejected,
                AccessRequestStatus.Requested,
                request.UserId,
                "Re-requested OM access");
            await _omAccessRepository.AddHistoryAsync(history, ct);

            _logger.LogInformation(
                "OM access re-requested: UserId={UserId}, DirectoryId={DirectoryId}",
                request.UserId, request.DirectoryId);

            return Result<bool>.Success(true);
        }

        // Create new access request
        var omAccess = DocumentOMAccess.Create(
            directoryId,
            request.UserId,
            request.UserEmail,
            request.IndustryRoleId,
            request.ConfigurationId,
            request.UserId);

        await _omAccessRepository.AddAsync(omAccess, ct);

        _logger.LogInformation(
            "OM access requested: UserId={UserId}, DirectoryId={DirectoryId}",
            request.UserId, request.DirectoryId);

        // TODO: Send notification email to property agents

        return Result<bool>.Success(true);
    }
}
