using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public sealed record ForgotPasswordCommand(string Email) : IRequest<PasswordResponse>;



