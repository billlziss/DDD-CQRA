using Datum.Shared.Api;
using FluentValidation;
using MediatR;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to add/toggle a property favorite.
/// </summary>
public class AddFavoriteCommand : IRequest<Result<bool>>
{
    public int PropertyId { get; set; }
    public int UserId { get; set; }
    public int? ConfigurationId { get; set; }
}

/// <summary>
/// Validator for AddFavoriteCommand.
/// </summary>
public class AddFavoriteCommandValidator : AbstractValidator<AddFavoriteCommand>
{
    public AddFavoriteCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be a valid property ID");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("UserId must be a valid user ID");
    }
}

