using Datum.Shared.Domain;

namespace ApiKeyService.Domain.Exceptions;

/// <summary>
/// Exception thrown when scope domain rules are violated
/// </summary>
public class ScopeDomainException : DomainException
{
    public ScopeDomainException(string message) : base(message)
    {
    }

    public ScopeDomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

