using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Agreement;

/// <summary>
/// Command to request Due Diligence access.
/// </summary>
public class RequestDDAccessCommand : IRequest<Result<bool>>
{
    public int PropertyId { get; set; }
    public int UserId { get; set; }
    public int? ConfigurationId { get; set; }
}

public class RequestDDAccessCommandValidator : AbstractValidator<RequestDDAccessCommand>
{
    public RequestDDAccessCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0);
    }
}

public class RequestDDAccessCommandHandler : IRequestHandler<RequestDDAccessCommand, Result<bool>>
{
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;
    private readonly ILogger<RequestDDAccessCommandHandler> _logger;

    public RequestDDAccessCommandHandler(
        IUserPropertyRelationshipRepository relationshipRepository,
        ILogger<RequestDDAccessCommandHandler> logger)
    {
        _relationshipRepository = relationshipRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(RequestDDAccessCommand request, CancellationToken ct)
    {
        var relationship = await _relationshipRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        if (relationship == null)
        {
            return Result<bool>.Failure("User must sign NDA before requesting DD access", ResultErrorType.Validation);
        }

        if (!relationship.NdaSigned)
        {
            return Result<bool>.Failure("User must sign NDA before requesting DD access", ResultErrorType.Validation);
        }

        if (relationship.DdApproved)
        {
            return Result<bool>.Success(true); // Already approved
        }

        if (relationship.DueDiligenceRequestStatus == DDRequestStatus.Requested)
        {
            return Result<bool>.Success(true); // Already pending
        }

        // Submit DD request
        relationship.RequestDueDiligence(request.UserId);
        await _relationshipRepository.UpdateAsync(relationship, ct);

        _logger.LogInformation(
            "DD access requested: UserId={UserId}, PropertyId={PropertyId}",
            request.UserId, request.PropertyId);

        // TODO: Send notification email to property agents

        return Result<bool>.Success(true);
    }
}
