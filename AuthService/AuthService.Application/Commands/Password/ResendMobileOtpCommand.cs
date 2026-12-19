using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public sealed record ResendMobileOtpCommand(
    int UserId,
    string MobilePhone,
    string? UserIp,
    string? UserAgent) : IRequest<PasswordResponse>;



