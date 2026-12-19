using System.Security.Claims;
using AuthService.Application.Constants;
using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ChangePasswordCommandHandler> _logger;

    public ChangePasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordService passwordService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ChangePasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentPassword)
            || string.IsNullOrWhiteSpace(request.NewPassword)
            || string.IsNullOrWhiteSpace(request.ReenterPassword))
        {
            return PasswordResponse.Fail("Validation error", 422);
        }

        if (!string.Equals(request.NewPassword, request.ReenterPassword, StringComparison.Ordinal))
        {
            return PasswordResponse.Fail("Validation error", 422, new { reenter_password = "reenter_password must match new_password" });
        }

        if (string.Equals(request.NewPassword, request.CurrentPassword, StringComparison.Ordinal))
        {
            return PasswordResponse.Fail("Validation error", 422, new { new_password = "new_password must be different than current_password" });
        }

        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(AuthConstants.IdClaimName)
            ?? _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userIdValue))
        {
            return PasswordResponse.Fail("Unauthorized", 401);
        }

        var user = await _userRepository.GetByIdAsync(UserId.From(userIdValue), ct);
        if (user == null)
        {
            return PasswordResponse.Fail("We can't find a user with that user id.", 404);
        }

        var passwordResult = await _passwordService.VerifyPasswordAsync(user, request.CurrentPassword, ct);
        if (!passwordResult.IsValid)
        {
            return PasswordResponse.Fail("Validation error", 422, new { current_password = "current_password is incorrect" });
        }

        // Use ASP.NET Core Identity password hasher for new passwords (legacy MD5 hashes are still verified and migrated on login)
        var newHash = _passwordService.HashPassword(user, request.NewPassword);
        user.UpdatePassword(newHash, 2);
        await _userRepository.UpdateAsync(user, ct);

        return new PasswordResponse
        {
            Status = "success",
            Message = "Password has been update successfully!!",
            Errors = Array.Empty<string>(),
            Data = user
        };
    }
}



