using AuthService.Domain.Events;
using AuthService.Domain.Exceptions;
using AuthService.Domain.ValueObjects;
using Datum.Shared.Domain;
using Datum.Shared.Domain.Auditing;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Domain.Entities;

/// <summary>
/// Represents a User aggregate root.
/// User is the primary authentication entity that owns auth tokens.
///
/// Note: User inherits from IdentityUser&lt;int&gt; which prevents using AggregateRoot&lt;TId&gt; base class.
/// Domain events and IAggregateRoot are implemented directly.
///
/// Business Rules:
/// - User must have valid email
/// - User status determines login eligibility (Active=1, Locked=2, Deleted=3)
/// - Password can be MD5 (legacy) or BCrypt (new)
///
/// </summary>
public class User : IdentityUser<int>, IAggregateRoot, IAuditable
{
    private const int PasswordHashTypeMd5 = 1;
    private const int PasswordHashTypeBcrypt = 2;

    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? Guid { get; private set; }
    public int? ConfigurationId { get; private set; }
    public bool? IsSuperAuthorizedAccount { get; private set; }
    public int? UserTypeId { get; private set; }
    public UserStatus UserStatus { get; private set; } = UserStatus.Active;
    public bool IsRegistrationCompleted { get; private set; }
    public bool IsSocial { get; private set; }
    public int? SocialMediaId { get; private set; }
    public bool IsParentSiteUser { get; private set; }
    public DateTime? LastSiteLoginTime { get; private set; }
    public int PasswordHashType { get; private set; } = PasswordHashTypeMd5;
    public bool IsNotNewUser { get; private set; }

    // Agent/profile fields (additional columns in Users table)
    public string? Title { get; private set; }
    public string? ProfileImage { get; private set; }
    public string? Bio { get; private set; }
    public string? LinkedIn { get; private set; }
    public bool? IsWebsiteVisibility { get; private set; }
    public int? DisplayOrder { get; private set; }
    public int? AdminTypeId { get; private set; }
    public int? EntityStatusId { get; private set; }

    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Navigation property for UserContactMapping (used for filtering deleted users)
    public virtual ICollection<UserContactMapping> UserContactMapping { get; set; } = new List<UserContactMapping>();

    // Legacy property for backward compatibility
    public DateTime CreatedDate
    {
        get => CreatedAt;
        private set => CreatedAt = value;
    }

    // IAggregateRoot implementation with domain events
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    protected User()
    {
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a new User with the specified parameters.
    /// </summary>
    public static User Create(
        string email,
        string? firstName = null,
        string? lastName = null,
        int? configurationId = null,
        bool isParentSiteUser = true)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new AuthDomainException("Email is required");

        var now = DateTime.UtcNow;
        var user = new User
        {
            Email = email,
            UserName = email,
            NormalizedEmail = email.ToUpperInvariant(),
            NormalizedUserName = email.ToUpperInvariant(),
            FirstName = firstName,
            LastName = lastName,
            ConfigurationId = configurationId,
            IsParentSiteUser = isParentSiteUser,
            CreatedAt = now,
            Guid = System.Guid.NewGuid().ToString("N"),
            UserStatus = UserStatus.Active,
            IsRegistrationCompleted = false,
            IsSocial = false,
            PasswordHashType = PasswordHashTypeBcrypt
        };

        return user;
    }

    protected void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    #region Status Methods

    public bool IsActive => UserStatus.IsActive;
    public bool IsLocked => UserStatus.IsLocked;
    public bool IsDeleted => UserStatus.IsDeleted;
    public bool CanLogin => UserStatus.CanLogin;

    public void EnsureCanLogin()
    {
        if (IsLocked)
            throw new AuthDomainException("User account is locked");
        if (IsDeleted)
            throw new AuthDomainException("User account has been deleted");
    }

    public void Lock()
    {
        if (IsLocked)
            return;
        if (IsDeleted)
            throw new AuthDomainException("Cannot lock a deleted user");

        var oldStatus = UserStatus;
        UserStatus = UserStatus.Locked;
        SetUpdatedAt();
        AddDomainEvent(new UserStatusChangedEvent
        {
            UserId = Id,
            OldStatus = oldStatus.Value.ToString(),
            NewStatus = UserStatus.Value.ToString()
        });
    }

    public void Unlock()
    {
        if (IsActive)
            return;
        if (IsDeleted)
            throw new AuthDomainException("Cannot unlock a deleted user");

        var oldStatus = UserStatus;
        UserStatus = UserStatus.Active;
        SetUpdatedAt();
        AddDomainEvent(new UserStatusChangedEvent
        {
            UserId = Id,
            OldStatus = oldStatus.Value.ToString(),
            NewStatus = UserStatus.Value.ToString()
        });
    }

    public void Delete()
    {
        if (IsDeleted)
            return;

        var oldStatus = UserStatus;
        UserStatus = UserStatus.Deleted;
        SetUpdatedAt();
        AddDomainEvent(new UserStatusChangedEvent
        {
            UserId = Id,
            OldStatus = oldStatus.Value.ToString(),
            NewStatus = UserStatus.Value.ToString()
        });
    }

    #endregion

    #region Login Methods

    /// <summary>
    /// Records a successful login by updating the last site login time.
    /// Token creation is handled separately by the AuthToken aggregate.
    /// </summary>
    public void RecordLogin()
    {
        LastSiteLoginTime = DateTime.UtcNow;
        SetUpdatedAt();
    }

    /// <summary>
    /// Marks the user as not a new user.
    /// Called when user completes registration or has subscription/role.
    /// </summary>
    public void MarkAsNotNewUser()
    {
        if (IsNotNewUser)
            return;

        IsNotNewUser = true;
        SetUpdatedAt();
    }

    #endregion

    #region Password Methods

    public bool HasMd5Password => PasswordHashType == PasswordHashTypeMd5;
    public bool HasBcryptPassword => PasswordHashType == PasswordHashTypeBcrypt;

    public void MigratePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        PasswordHashType = PasswordHashTypeBcrypt;
        SetUpdatedAt();
        AddDomainEvent(new UserPasswordChangedEvent
        {
            UserId = Id,
            WasMigration = true
        });
    }

    public void UpdatePassword(string passwordHash, int hashType)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new AuthDomainException("Password hash is required");

        PasswordHash = passwordHash;
        PasswordHashType = hashType;
        SetUpdatedAt();
    }

    #endregion

    #region Profile Methods

    public void UpdateProfile(string? firstName, string? lastName)
    {
        FirstName = firstName?.Trim();
        LastName = lastName?.Trim();
        SetUpdatedAt();
    }

    public void CompleteRegistration()
    {
        if (IsRegistrationCompleted)
            return;

        IsRegistrationCompleted = true;
        SetUpdatedAt();
    }

    #endregion
}

