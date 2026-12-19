using Datum.Shared.Domain.Abstractions;
using DocumentService.Domain.Exceptions;

namespace DocumentService.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for Document Directory.
/// Maps to DatumDirectory table.
/// </summary>
public sealed record DirectoryId : StronglyTypedIntId
{
    private DirectoryId(int value) : base(value) { }

    public static DirectoryId From(int value)
    {
        if (value <= 0)
            throw new DocumentDomainException("Directory ID must be greater than zero");
        return new DirectoryId(value);
    }

    public static DirectoryId Create() => new DirectoryId(0);
}

/// <summary>
/// Strongly-typed identifier for Document File.
/// Maps to DatumDirectoryFile table.
/// </summary>
public sealed record DirectoryFileId : StronglyTypedIntId
{
    private DirectoryFileId(int value) : base(value) { }

    public static DirectoryFileId From(int value)
    {
        if (value <= 0)
            throw new DocumentDomainException("Directory File ID must be greater than zero");
        return new DirectoryFileId(value);
    }

    public static DirectoryFileId Create() => new DirectoryFileId(0);
}

/// <summary>
/// Strongly-typed identifier for Document Vault Download tracking.
/// Maps to DocumentVault table.
/// </summary>
public sealed record DocumentDownloadId : StronglyTypedIntId
{
    private DocumentDownloadId(int value) : base(value) { }

    public static DocumentDownloadId From(int value)
    {
        if (value <= 0)
            throw new DocumentDomainException("Document Download ID must be greater than zero");
        return new DocumentDownloadId(value);
    }

    public static DocumentDownloadId Create() => new DocumentDownloadId(0);
}

/// <summary>
/// Strongly-typed identifier for NDA/Agreement tracking.
/// Maps to NDATracker table.
/// </summary>
public sealed record AgreementId : StronglyTypedIntId
{
    private AgreementId(int value) : base(value) { }

    public static AgreementId From(int value)
    {
        if (value <= 0)
            throw new DocumentDomainException("Agreement ID must be greater than zero");
        return new AgreementId(value);
    }

    public static AgreementId Create() => new AgreementId(0);
}

/// <summary>
/// Strongly-typed identifier for Document OM Access.
/// Maps to DocumentVaultOMAccess table.
/// </summary>
public sealed record DocumentOMAccessId : StronglyTypedIntId
{
    private DocumentOMAccessId(int value) : base(value) { }

    public static DocumentOMAccessId From(int value)
    {
        if (value <= 0)
            throw new DocumentDomainException("Document OM Access ID must be greater than zero");
        return new DocumentOMAccessId(value);
    }

    public static DocumentOMAccessId Create() => new DocumentOMAccessId(0);
}

/// <summary>
/// Strongly-typed identifier for User-Property Relationship.
/// Maps to WPOsdUserPropertiesRelations table.
/// </summary>
public sealed record UserPropertyRelationshipId : StronglyTypedIntId
{
    private UserPropertyRelationshipId(int value) : base(value) { }

    public static UserPropertyRelationshipId From(int value)
    {
        if (value <= 0)
            throw new DocumentDomainException("User Property Relationship ID must be greater than zero");
        return new UserPropertyRelationshipId(value);
    }

    public static UserPropertyRelationshipId Create() => new UserPropertyRelationshipId(0);
}

/// <summary>
/// Strongly-typed identifier for Document OM Access History.
/// Maps to DocumentVaultOMAccessHistory table.
/// </summary>
public sealed record DocumentOMAccessHistoryId : StronglyTypedIntId
{
    private DocumentOMAccessHistoryId(int value) : base(value) { }

    public static DocumentOMAccessHistoryId From(int value)
    {
        if (value <= 0)
            throw new DocumentDomainException("Document OM Access History ID must be greater than zero");
        return new DocumentOMAccessHistoryId(value);
    }

    public static DocumentOMAccessHistoryId Create() => new DocumentOMAccessHistoryId(0);
}
