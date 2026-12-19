using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public sealed record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword,
    string ReenterPassword) : IRequest<PasswordResponse>;



