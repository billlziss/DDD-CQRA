namespace PropertyService.Domain.Exceptions;

public class PropertyDomainException : Exception
{
    public PropertyDomainException(string message) : base(message)
    {
    }

    public PropertyDomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
