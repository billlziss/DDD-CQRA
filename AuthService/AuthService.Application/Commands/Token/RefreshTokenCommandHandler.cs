using AuthService.Application.Models;
using AuthService.Application.Services;
using MediatR;

namespace AuthService.Application.Commands.Handlers;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResult<TokenCreatedResult>>
{
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public async Task<AuthResult<TokenCreatedResult>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        return await _tokenService.RefreshTokensAsync(request.RefreshToken, request.AccessToken, request.Fingerprint);
    }
}

