namespace ApiKeyService.Application.Services;

public interface IUserContextService
{
    int GetUserId();
    string GetUserName();
    bool IsAuthenticated();
}

