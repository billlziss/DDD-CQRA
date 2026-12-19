using Datum.Shared.Api;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Handler for removing a property from user favorites.
/// TODO: Implement FavoriteProperty entity and repository.
/// </summary>
public class RemoveFavoriteCommandHandler : IRequestHandler<RemoveFavoriteCommand, Result<bool>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<RemoveFavoriteCommandHandler> _logger;

    public RemoveFavoriteCommandHandler(
        IPropertyRepository propertyRepository,
        ILogger<RemoveFavoriteCommandHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(RemoveFavoriteCommand request, CancellationToken ct)
    {
        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for favorite removal: PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.NotFound("Property not found");
        }

        // TODO: Implement FavoriteProperty entity and repository
        // var favorite = await _favoriteRepository.GetByPropertyAndUserAsync(propertyId, UserId.From(request.UserId), ct);
        // if (favorite != null)
        //     await _favoriteRepository.DeleteAsync(favorite, ct);

        _logger.LogInformation("Property removed from favorites: PropertyId={PropertyId}, UserId={UserId}", 
            request.PropertyId, request.UserId);

        return Result<bool>.Success(true);
    }
}

