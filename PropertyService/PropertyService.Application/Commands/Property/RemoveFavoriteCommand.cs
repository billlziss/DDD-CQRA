using Datum.Shared.Api;
using FluentValidation;
using MediatR;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to remove a property from user favorites.
/// </summary>
public class RemoveFavoriteCommand : IRequest<Result<bool>>
{
    public int PropertyId { get; set; }
    public int UserId { get; set; }
}

/// <summary>
/// Validator for RemoveFavoriteCommand.
/// </summary>
public class RemoveFavoriteCommandValidator : AbstractValidator<RemoveFavoriteCommand>
{
    public RemoveFavoriteCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be a valid property ID");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("UserId must be a valid user ID");
    }
}

