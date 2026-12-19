using Datum.Shared.Domain;

namespace ConfigurationService.Domain.Exceptions;

/// <summary>
/// Exception thrown when configuration domain rules are violated
/// </summary>
public class ConfigurationDomainException : DomainException
{
    public ConfigurationDomainException(string message) : base(message)
    {
    }

    public ConfigurationDomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
