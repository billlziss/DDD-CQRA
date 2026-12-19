using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Agreement;

/// <summary>
/// Command to approve Due Diligence access request.
/// </summary>
public class ApproveDDAccessCommand : IRequest<Result<bool>>
{
    public int UserId { get; set; }
    public int PropertyId { get; set; }
    public int ApprovedBy { get; set; }
}

public class ApproveDDAccessCommandValidator : AbstractValidator<ApproveDDAccessCommand>
{
    public ApproveDDAccessCommandValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.PropertyId).GreaterThan(0);
        RuleFor(x => x.ApprovedBy).GreaterThan(0);
    }
}

public class ApproveDDAccessCommandHandler : IRequestHandler<ApproveDDAccessCommand, Result<bool>>
{
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;
    private readonly ILogger<ApproveDDAccessCommandHandler> _logger;

    public ApproveDDAccessCommandHandler(
        IUserPropertyRelationshipRepository relationshipRepository,
        ILogger<ApproveDDAccessCommandHandler> logger)
    {
        _relationshipRepository = relationshipRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(ApproveDDAccessCommand request, CancellationToken ct)
    {
        var relationship = await _relationshipRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        if (relationship == null)
        {
            return Result<bool>.NotFound("User-property relationship not found");
        }

        relationship.ApproveDueDiligence(request.ApprovedBy);
        await _relationshipRepository.UpdateAsync(relationship, ct);

        _logger.LogInformation(
            "DD access approved: UserId={UserId}, PropertyId={PropertyId}, ApprovedBy={ApprovedBy}",
            request.UserId, request.PropertyId, request.ApprovedBy);

        return Result<bool>.Success(true);
    }
}
