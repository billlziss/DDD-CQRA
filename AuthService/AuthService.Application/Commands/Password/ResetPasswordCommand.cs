using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public sealed record ResetPasswordCommand(
    int UserId,
    string Password,
    string ReenterPassword,
    string? UserIp,
    string? UserAgent) : IRequest<PasswordResponse>;



