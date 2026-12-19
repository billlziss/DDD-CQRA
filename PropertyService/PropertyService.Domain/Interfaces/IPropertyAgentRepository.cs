using PropertyService.Domain.Entities;
using PropertyService.Domain.ValueObjects;

namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Repository interface for PropertyAgent entities.
/// </summary>
public interface IPropertyAgentRepository
{
    /// <summary>
    /// Gets all agents for a property.
    /// </summary>
    Task<IEnumerable<PropertyAgent>> GetByPropertyIdAsync(PropertyId propertyId, CancellationToken ct = default);

    /// <summary>
    /// Gets all agents for a property that have notifications enabled.
    /// </summary>
    Task<IEnumerable<PropertyAgent>> GetNotificationEnabledAgentsAsync(PropertyId propertyId, CancellationToken ct = default);

    /// <summary>
    /// Gets the agent IDs for a property with notifications enabled.
    /// </summary>
    Task<IEnumerable<int>> GetNotificationEnabledAgentIdsAsync(PropertyId propertyId, CancellationToken ct = default);

    /// <summary>
    /// Gets an agent by ID.
    /// </summary>
    Task<PropertyAgent?> GetByIdAsync(PropertyAgentId id, CancellationToken ct = default);

    /// <summary>
    /// Adds a new property agent.
    /// </summary>
    Task AddAsync(PropertyAgent agent, CancellationToken ct = default);

    /// <summary>
    /// Updates an existing property agent.
    /// </summary>
    Task UpdateAsync(PropertyAgent agent, CancellationToken ct = default);

    /// <summary>
    /// Deletes a property agent (soft delete).
    /// </summary>
    Task DeleteAsync(PropertyAgent agent, CancellationToken ct = default);
}
