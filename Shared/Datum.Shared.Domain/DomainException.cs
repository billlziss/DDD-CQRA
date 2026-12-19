namespace Datum.Shared.Domain;

/// <summary>
/// Base exception for all domain-related errors.
/// Derived classes can be created for specific domain exceptions.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
