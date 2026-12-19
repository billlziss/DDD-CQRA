using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Models;
using PropertyService.Domain.ValueObjects;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Property aggregate root.
/// </summary>
public class PropertyRepository : IPropertyRepository
{
    private readonly PropertyServiceDbContext _context;

    public PropertyRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<Property?> GetByIdAsync(PropertyId id, CancellationToken ct = default)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Property?> GetByHashIdAsync(string hashId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(hashId))
            return null;

        return await _context.Properties
            .FirstOrDefaultAsync(x => x.HashId == hashId, ct);
    }

    public async Task<Property?> GetByGuidAsync(string guid, CancellationToken ct = default)
    {
        // Note: Property table doesn't have a GUID column directly
        // This might need to be implemented via a relationship or lookup table
        // For now, returning null - will need to check actual schema
        return await Task.FromResult<Property?>(null);
    }

    public async Task<Property?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(urlSlug))
            return null;

        return await _context.Properties
            .FirstOrDefaultAsync(x => x.URLSlug == urlSlug, ct);
    }

    public async Task<IEnumerable<Property>> SearchAsync(
        int? configurationId = null,
        int? propertyStatusId = null,
        int? entityStatusId = null,
        bool? isFeatured = null,
        CancellationToken ct = default)
    {
        var query = _context.Properties.AsQueryable();

        if (configurationId.HasValue)
            query = query.Where(x => x.ConfigurationId == configurationId.Value);

        if (propertyStatusId.HasValue)
            query = query.Where(x => x.PropertyStatusId == propertyStatusId.Value);

        if (entityStatusId.HasValue)
            query = query.Where(x => x.EntityStatusId == entityStatusId.Value);

        if (isFeatured.HasValue)
            query = query.Where(x => x.FeaturedHome == (isFeatured.Value ? 1 : 0));

        return await query.ToListAsync(ct);
    }

    public async Task AddAsync(Property property, CancellationToken ct = default)
    {
        _context.Properties.Add(property);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Property property, CancellationToken ct = default)
    {
        _context.Properties.Update(property);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Property property, CancellationToken ct = default)
    {
        // Soft delete by setting EntityStatusId to deleted status (typically 3)
        property.UpdateStatus(3); // Assuming 3 is deleted status
        _context.Properties.Update(property);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsByHashIdAsync(string hashId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(hashId))
            return false;

        return await _context.Properties
            .AnyAsync(x => x.HashId == hashId, ct);
    }

    public async Task<bool> ExistsByUrlSlugAsync(string urlSlug, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(urlSlug))
            return false;

        return await _context.Properties
            .AnyAsync(x => x.URLSlug == urlSlug, ct);
    }
    
    public async Task<IEnumerable<Property>> GetFeaturedListingsAsync(
        int? configurationId = null,
        int? userId = null,
        CancellationToken ct = default)
    {
        var query = _context.Properties
            .Where(x => x.FeaturedHome == 1 && x.EntityStatusId == 1); // Active and featured
        
        if (configurationId.HasValue)
            query = query.Where(x => x.ConfigurationId == configurationId.Value);
        
        // TODO: Add user-specific filtering if needed (e.g., privacy levels)
        
        return await query
            .OrderByDescending(x => x.FeaturedCloseDealOrder)
            .ThenBy(x => x.DisplayOrder)
            .ToListAsync(ct);
    }
    
    public async Task<int> GetTotalByFilterAsync(
        int? configurationId = null,
        int? propertyStatusId = null,
        int? entityStatusId = null,
        bool? isFeatured = null,
        CancellationToken ct = default)
    {
        var query = _context.Properties.AsQueryable();

        if (configurationId.HasValue)
            query = query.Where(x => x.ConfigurationId == configurationId.Value);

        if (propertyStatusId.HasValue)
            query = query.Where(x => x.PropertyStatusId == propertyStatusId.Value);

        if (entityStatusId.HasValue)
            query = query.Where(x => x.EntityStatusId == entityStatusId.Value);

        if (isFeatured.HasValue)
            query = query.Where(x => x.FeaturedHome == (isFeatured.Value ? 1 : 0));

        return await query.CountAsync(ct);
    }

    public async Task<(IEnumerable<PropertySearchResult> Results, int TotalCount)> AdvancedSearchAsync(
        PropertySearchFilter filter,
        CancellationToken ct = default)
    {
        // Start with properties query
        var propertiesQuery = _context.Properties.AsQueryable();

        // Basic filters
        if (filter.ConfigurationId.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.ConfigurationId == filter.ConfigurationId.Value);

        if (filter.PropertyStatusId.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.PropertyStatusId == filter.PropertyStatusId.Value);

        if (filter.EntityStatusId.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.EntityStatusId == filter.EntityStatusId.Value);
        else
            propertiesQuery = propertiesQuery.Where(x => x.EntityStatusId == 1); // Default to active

        if (filter.IsFeatured.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.FeaturedHome == (filter.IsFeatured.Value ? 1 : 0));

        // Keyword search on property name/title
        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.ToLower();
            propertiesQuery = propertiesQuery.Where(x =>
                (x.Name != null && x.Name.ToLower().Contains(keyword)) ||
                (x.Title != null && x.Title.ToLower().Contains(keyword)));
        }

        // Join with addresses for location filtering
        var query = from p in propertiesQuery
                    join a in _context.PropertyAddresses on p.Id equals a.PropertyId into addresses
                    from address in addresses.DefaultIfEmpty()
                    join f in _context.PropertyFinancialDetails on p.Id equals f.PropertyId into financials
                    from financial in financials.DefaultIfEmpty()
                    where address == null || !address.IsDeleted
                    select new { Property = p, Address = address, Financial = financial };

        // Location filters
        if (filter.States != null && filter.States.Any())
        {
            query = query.Where(x => x.Address != null && filter.States.Contains(x.Address.State!));
        }

        if (filter.Cities != null && filter.Cities.Any())
        {
            query = query.Where(x => x.Address != null && filter.Cities.Contains(x.Address.City!));
        }

        if (!string.IsNullOrWhiteSpace(filter.ZipCode))
        {
            query = query.Where(x => x.Address != null && x.Address.ZipCode == filter.ZipCode);
        }

        // Coordinate range filters
        if (filter.MinLatitude.HasValue && filter.MaxLatitude.HasValue)
        {
            query = query.Where(x => x.Address != null &&
                x.Address.Latitude >= filter.MinLatitude.Value &&
                x.Address.Latitude <= filter.MaxLatitude.Value);
        }

        if (filter.MinLongitude.HasValue && filter.MaxLongitude.HasValue)
        {
            query = query.Where(x => x.Address != null &&
                x.Address.Longitude >= filter.MinLongitude.Value &&
                x.Address.Longitude <= filter.MaxLongitude.Value);
        }

        // Price filters
        if (filter.MinPrice.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.AskingPrice >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.AskingPrice <= filter.MaxPrice.Value);
        }

        if (filter.MinPricePSF.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.PricePSF >= filter.MinPricePSF.Value);
        }

        if (filter.MaxPricePSF.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.PricePSF <= filter.MaxPricePSF.Value);
        }

        // Cap rate filters
        if (filter.MinCapRate.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Year1CapRate >= filter.MinCapRate.Value);
        }

        if (filter.MaxCapRate.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Year1CapRate <= filter.MaxCapRate.Value);
        }

        // NOI filters
        if (filter.MinNOI.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Year1NOI >= filter.MinNOI.Value);
        }

        if (filter.MaxNOI.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Year1NOI <= filter.MaxNOI.Value);
        }

        // WALT filters
        if (filter.MinWalt.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Walt >= filter.MinWalt.Value);
        }

        if (filter.MaxWalt.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Walt <= filter.MaxWalt.Value);
        }

        // Occupancy filters
        if (filter.MinOccupancy.HasValue)
        {
            query = query.Where(x => x.Property.Occupancy >= filter.MinOccupancy.Value);
        }

        if (filter.MaxOccupancy.HasValue)
        {
            query = query.Where(x => x.Property.Occupancy <= filter.MaxOccupancy.Value);
        }

        // Get distinct properties (in case of multiple addresses)
        var distinctQuery = query
            .GroupBy(x => x.Property.Id)
            .Select(g => g.First());

        // Get total count before pagination
        var totalCount = await distinctQuery.CountAsync(ct);

        // Apply sorting
        IOrderedQueryable<dynamic> orderedQuery;
        var sortOrder = filter.SortOrder?.ToLower() == "desc";

        orderedQuery = filter.SortColumn?.ToLower() switch
        {
            "name" => sortOrder
                ? distinctQuery.OrderByDescending(x => x.Property.Name)
                : distinctQuery.OrderBy(x => x.Property.Name),
            "price" => sortOrder
                ? distinctQuery.OrderByDescending(x => x.Financial != null ? x.Financial.AskingPrice : 0)
                : distinctQuery.OrderBy(x => x.Financial != null ? x.Financial.AskingPrice : 0),
            "date" => sortOrder
                ? distinctQuery.OrderByDescending(x => x.Property.CreatedAt)
                : distinctQuery.OrderBy(x => x.Property.CreatedAt),
            "displayorder" => sortOrder
                ? distinctQuery.OrderByDescending(x => x.Property.DisplayOrder)
                : distinctQuery.OrderBy(x => x.Property.DisplayOrder),
            _ => distinctQuery.OrderByDescending(x => x.Property.CreatedAt) // Default sort
        };

        // Apply pagination
        var pagedResults = await orderedQuery
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        // Check favorites if user ID provided
        HashSet<int> favoritePropertyIds = new();
        if (filter.UserId.HasValue)
        {
            var propertyIds = pagedResults.Select(x => ((Property)x.Property).Id.Value).ToList();
            favoritePropertyIds = (await _context.FavoriteProperties
                .Where(f => f.AdminId == filter.UserId.Value && f.Favorite && propertyIds.Contains(f.PropertyId))
                .Select(f => f.PropertyId)
                .ToListAsync(ct))
                .ToHashSet();
        }

        // Map to results
        var results = pagedResults.Select(x => new PropertySearchResult
        {
            Property = (Property)x.Property,
            Address = x.Address as PropertyAddress,
            FinancialDetails = x.Financial as PropertyFinancialDetails,
            IsFavorite = filter.UserId.HasValue && favoritePropertyIds.Contains(((Property)x.Property).Id.Value)
        });

        return (results, totalCount);
    }

    public async Task<IEnumerable<Property>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();
        if (!idList.Any())
            return Enumerable.Empty<Property>();

        return await _context.Properties
            .Where(x => idList.Contains(x.Id.Value))
            .ToListAsync(ct);
    }
}

