using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public sealed record VerifyMobileOtpCommand(
    int UserId,
    string Otp,
    string? UserIp,
    string? UserAgent,
    string? Fingerprint) : IRequest<PasswordResponse>;



