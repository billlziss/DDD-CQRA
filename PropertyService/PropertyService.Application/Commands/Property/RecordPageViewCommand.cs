using Datum.Shared.Api;
using FluentValidation;
using MediatR;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to record a property page view.
/// </summary>
public class RecordPageViewCommand : IRequest<Result<bool>>
{
    public int PropertyId { get; set; }
    public int? UserId { get; set; }
    public string? UserIpAddress { get; set; }
    public int DeviceType { get; set; } // 0 = Desktop, 1 = Mobile
    public int? ConfigurationId { get; set; }
}

/// <summary>
/// Validator for RecordPageViewCommand.
/// </summary>
public class RecordPageViewCommandValidator : AbstractValidator<RecordPageViewCommand>
{
    public RecordPageViewCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be a valid property ID");
    }
}

