using Datum.Shared.Domain;

namespace ApiKeyService.Domain.Exceptions;

/// <summary>
/// Exception thrown when API key domain rules are violated
/// </summary>
public class ApiKeyDomainException : DomainException
{
    public ApiKeyDomainException(string message) : base(message)
    {
    }

    public ApiKeyDomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

