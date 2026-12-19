namespace DocumentService.Domain.ValueObjects;

/// <summary>
/// Document access levels.
/// </summary>
public enum DocumentAccessLevel
{
    None = 0,
    Public = 1,
    OM = 2, // Alias for OfferingMemorandum
    OfferingMemorandum = 2,
    DueDiligence = 3,
    HighSecurity = 4
}

/// <summary>
/// Access request status for OM access.
/// </summary>
public enum AccessRequestStatus
{
    None = 1,
    Requested = 2,
    Approved = 3,
    Rejected = 4
}

/// <summary>
/// Due diligence request status.
/// </summary>
public enum DDRequestStatus
{
    None = 0,
    Pending = 1,
    Requested = 2,
    Approved = 3
}

/// <summary>
/// Document role assigned to a user for a property.
/// </summary>
public enum DocumentRole
{
    Public,
    OfferingMemorandum,
    DueDiligence,
    High
}

/// <summary>
/// Device type for tracking.
/// </summary>
public enum DeviceType
{
    Desktop = 0,
    Mobile = 1
}
