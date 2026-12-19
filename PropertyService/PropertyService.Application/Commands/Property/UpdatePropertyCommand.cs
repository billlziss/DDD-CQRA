using Datum.Shared.Api;
using FluentValidation;
using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to update an existing property.
/// </summary>
public class UpdatePropertyCommand : IRequest<Result<PropertyResponseModel>>
{
    public int PropertyId { get; set; }
    public string? Title { get; set; }
    public string? MetaDescription { get; set; }
    public string? PropertyContent { get; set; }
    public string? CDDescription { get; set; }
    public int? UpdatedBy { get; set; }
}

/// <summary>
/// Validator for UpdatePropertyCommand.
/// </summary>
public class UpdatePropertyCommandValidator : AbstractValidator<UpdatePropertyCommand>
{
    public UpdatePropertyCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be a valid property ID");
    }
}

/// <summary>
/// Handler for updating a property.
/// </summary>
public class UpdatePropertyCommandHandler : IRequestHandler<UpdatePropertyCommand, Result<PropertyResponseModel>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<UpdatePropertyCommandHandler> _logger;

    public UpdatePropertyCommandHandler(
        IPropertyRepository propertyRepository,
        ILogger<UpdatePropertyCommandHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<PropertyResponseModel>> Handle(UpdatePropertyCommand request, CancellationToken ct)
    {
        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for update: PropertyId={PropertyId}", request.PropertyId);
            return Result<PropertyResponseModel>.NotFound("Property not found");
        }

        property.UpdateBasicInfo(
            title: request.Title,
            metaDescription: request.MetaDescription,
            propertyContent: request.PropertyContent,
            cdDescription: request.CDDescription,
            updatedBy: request.UpdatedBy);

        await _propertyRepository.UpdateAsync(property, ct);

        _logger.LogInformation("Property updated: Id={PropertyId}", property.Id.Value);

        var response = new PropertyResponseModel
        {
            Id = property.Id.Value,
            Name = property.Name,
            Title = property.Title,
            MetaDescription = property.MetaDescription,
            PropertyContent = property.PropertyContent,
            CDDescription = property.CDDescription,
            ConfigurationId = property.ConfigurationId,
            CreatedAt = property.CreatedAt,
            UpdatedAt = property.UpdatedAt
        };

        return Result<PropertyResponseModel>.Success(response);
    }
}
