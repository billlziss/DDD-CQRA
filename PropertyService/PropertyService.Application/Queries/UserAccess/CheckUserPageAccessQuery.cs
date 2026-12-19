using PropertyService.Application.Models.UserAccess;
using Datum.Shared.Api;
using MediatR;

namespace PropertyService.Application.Queries.UserAccess;

/// <summary>
/// Query to check user's access to listing pages.
/// </summary>
public class CheckUserPageAccessQuery : IRequest<Result<UserPageAccessResponse>>
{
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public int? IndustryRoleId { get; set; }
    public int ConfigurationId { get; set; }
    public bool IsRequest { get; set; }
}
