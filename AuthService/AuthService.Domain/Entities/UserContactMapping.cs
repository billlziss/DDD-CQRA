namespace AuthService.Domain.Entities;

/// <summary>
/// UserContactMapping entity for filtering users by status and accessing user properties.
/// Maps to existing UserContactMapping table in the database.
/// </summary>
public class UserContactMapping
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? UserTypeId { get; set; }
    public int Status { get; set; }
    public int? SubscriptionTypeId { get; set; }
    public int? IndustryRoleId { get; set; }
    public int? ConfigurationId { get; set; }
    public int? BrokerTypeId { get; set; }
    public int? InvestorTypeId { get; set; }

    public virtual User User { get; set; } = null!;
}

