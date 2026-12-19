using Datum.Shared.Api;
using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Handler for adding/toggling a property favorite.
/// Implements toggle behavior: if already favorited, unfavorite; if not, favorite.
/// </summary>
public class AddFavoriteCommandHandler : IRequestHandler<AddFavoriteCommand, Result<bool>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IFavoritePropertyRepository _favoriteRepository;
    private readonly ILogger<AddFavoriteCommandHandler> _logger;

    public AddFavoriteCommandHandler(
        IPropertyRepository propertyRepository,
        IFavoritePropertyRepository favoriteRepository,
        ILogger<AddFavoriteCommandHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _favoriteRepository = favoriteRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(AddFavoriteCommand request, CancellationToken ct)
    {
        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for favorite: PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.NotFound("Property not found");
        }

        // Check if favorite already exists
        var existingFavorite = await _favoriteRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        bool isFavorited;

        if (existingFavorite != null)
        {
            // Toggle the favorite status
            existingFavorite.ToggleFavorite();
            await _favoriteRepository.UpdateAsync(existingFavorite, ct);
            isFavorited = existingFavorite.Favorite;

            _logger.LogInformation("Property favorite toggled: PropertyId={PropertyId}, UserId={UserId}, IsFavorited={IsFavorited}",
                request.PropertyId, request.UserId, isFavorited);
        }
        else
        {
            // Create new favorite
            var favorite = FavoriteProperty.Create(
                request.PropertyId,
                request.UserId,
                request.ConfigurationId);
            await _favoriteRepository.AddAsync(favorite, ct);
            isFavorited = true;

            _logger.LogInformation("Property added to favorites: PropertyId={PropertyId}, UserId={UserId}",
                request.PropertyId, request.UserId);
        }

        return Result<bool>.Success(isFavorited);
    }
}
