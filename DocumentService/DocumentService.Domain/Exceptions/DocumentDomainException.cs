namespace DocumentService.Domain.Exceptions;

/// <summary>
/// Exception thrown when a domain rule is violated in the Document domain.
/// </summary>
public class DocumentDomainException : Exception
{
    public DocumentDomainException(string message) : base(message) { }
    public DocumentDomainException(string message, Exception innerException) : base(message, innerException) { }
}
