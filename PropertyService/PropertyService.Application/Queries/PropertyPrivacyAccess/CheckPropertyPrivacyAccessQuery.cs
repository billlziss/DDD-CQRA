using PropertyService.Application.Models.PropertyPrivacyAccess;
using Datum.Shared.Api;
using MediatR;

namespace PropertyService.Application.Queries.PropertyPrivacyAccess;

/// <summary>
/// Query to check user's access to property based on privacy level.
/// Implements logic from PdpPrivacyLevelController.checkUserPageAccessData.
/// </summary>
public class CheckPropertyPrivacyAccessQuery : IRequest<Result<PropertyPrivacyAccessResponse>>
{
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public int? IndustryRoleId { get; set; }
    public int PropertyId { get; set; }
    public int ConfigurationId { get; set; }
    public bool IsRequest { get; set; }
    public string? UserIp { get; set; }
}
