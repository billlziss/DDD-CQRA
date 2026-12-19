using Datum.Shared.Api;
using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Agreement;

/// <summary>
/// Command to approve OM access request.
/// </summary>
public class ApproveOMAccessCommand : IRequest<Result<bool>>
{
    public int AccessId { get; set; }
    public int ApprovedBy { get; set; }
}

public class ApproveOMAccessCommandValidator : AbstractValidator<ApproveOMAccessCommand>
{
    public ApproveOMAccessCommandValidator()
    {
        RuleFor(x => x.AccessId).GreaterThan(0);
        RuleFor(x => x.ApprovedBy).GreaterThan(0);
    }
}

public class ApproveOMAccessCommandHandler : IRequestHandler<ApproveOMAccessCommand, Result<bool>>
{
    private readonly IDocumentOMAccessRepository _omAccessRepository;
    private readonly ILogger<ApproveOMAccessCommandHandler> _logger;

    public ApproveOMAccessCommandHandler(
        IDocumentOMAccessRepository omAccessRepository,
        ILogger<ApproveOMAccessCommandHandler> logger)
    {
        _omAccessRepository = omAccessRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(ApproveOMAccessCommand request, CancellationToken ct)
    {
        var accessId = DocumentOMAccessId.From(request.AccessId);
        var access = await _omAccessRepository.GetByIdAsync(accessId, ct);

        if (access == null)
        {
            return Result<bool>.NotFound("Access request not found");
        }

        var previousStatus = access.Access;
        access.Approve(request.ApprovedBy);
        await _omAccessRepository.UpdateAsync(access, ct);

        // Add history
        var history = DocumentOMAccessHistory.Create(
            accessId,
            previousStatus,
            AccessRequestStatus.Approved,
            request.ApprovedBy,
            "OM access approved");
        await _omAccessRepository.AddHistoryAsync(history, ct);

        _logger.LogInformation(
            "OM access approved: AccessId={AccessId}, ApprovedBy={ApprovedBy}",
            request.AccessId, request.ApprovedBy);

        return Result<bool>.Success(true);
    }
}
