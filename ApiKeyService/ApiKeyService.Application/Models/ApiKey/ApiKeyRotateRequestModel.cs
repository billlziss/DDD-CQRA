namespace ApiKeyService.Application.Models.ApiKey;

public sealed record ApiKeyRotateRequestModel(
    bool ImmediateRevoke = false
);
