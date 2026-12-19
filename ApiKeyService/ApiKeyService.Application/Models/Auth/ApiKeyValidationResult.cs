namespace ApiKeyService.Application.Models.Auth;

public class ApiKeyValidationResult
{
    public bool IsValid { get; set; }
    public int? UserId { get; set; }
    public List<string>? Scopes { get; set; }
    public int ApiKeyId { get; set; }
    public bool IsExpired { get; set; }
    public string? ErrorMessage { get; set; }
}
