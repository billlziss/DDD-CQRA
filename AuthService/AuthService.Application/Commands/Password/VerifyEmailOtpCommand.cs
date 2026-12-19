using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public sealed record VerifyEmailOtpCommand(
    int UserId,
    string Email,
    string Otp,
    string? UserIp,
    string? UserAgent) : IRequest<PasswordResponse>;



