using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public sealed record ResendEmailOtpCommand(
    int UserId,
    string Email,
    string? UserIp,
    string? UserAgent) : IRequest<PasswordResponse>;



