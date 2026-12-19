namespace PropertyService.Application.Models;

/// <summary>
/// Response model for agent data.
/// </summary>
public class AgentResponseModel
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Title { get; set; }
    public string? ProfileImage { get; set; }
    public string? Username { get; set; }
    public string? Bio { get; set; }
    public string? LinkedIn { get; set; }

    // Address details
    public string? Street { get; set; }
    public string? Suite { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public string? WorkPhone { get; set; }
    public string? MobilePhone { get; set; }

    // Site configuration
    public string? SiteUrl { get; set; }
    public string? SiteName { get; set; }
    public string? AgentPageUrl { get; set; }

    // Group/Team info
    public string? GroupName { get; set; }
    public string? GroupId { get; set; }
    public string? TeamSubCategoryName { get; set; }

    // Licenses
    public List<UserLicenseModel> Licenses { get; set; } = new();
}

/// <summary>
/// Response model for user license data.
/// </summary>
public class UserLicenseModel
{
    public int UserId { get; set; }
    public string? State { get; set; }
    public string? Text { get; set; }
}

/// <summary>
/// Response model for team sub category/group.
/// </summary>
public class TeamGroupModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int Size { get; set; }
}

/// <summary>
/// Response model for agent list with groups.
/// </summary>
public class AgentListResponseModel
{
    public List<TeamGroupModel> Group { get; set; } = new();
    public List<AgentResponseModel> Agent { get; set; } = new();
}

/// <summary>
/// Response model for child site agents.
/// </summary>
public class AgentChildSiteResponseModel
{
    public List<AgentResponseModel> Data { get; set; } = new();
    public AgentResponseModel? SuperAdmin { get; set; }
}

