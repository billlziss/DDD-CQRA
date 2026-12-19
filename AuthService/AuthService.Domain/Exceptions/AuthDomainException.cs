using Datum.Shared.Domain;

namespace AuthService.Domain.Exceptions;

/// <summary>
/// Exception thrown when authentication domain rules are violated
/// </summary>
public class AuthDomainException : DomainException
{
    public AuthDomainException(string message) : base(message)
    {
    }

    public AuthDomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

