namespace ApiKeyService.Domain.Interfaces;

/// <summary>
/// Abstraction for saving changes to the database.
/// Allows Application layer to save changes without directly referencing Infrastructure DbContext.
/// </summary>
public interface ISaveChanges
{
    /// <summary>
    /// Saves all changes made in this context to the database.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

