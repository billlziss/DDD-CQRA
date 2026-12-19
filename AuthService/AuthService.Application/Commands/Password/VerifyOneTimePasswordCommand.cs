using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public sealed record VerifyOneTimePasswordCommand(int UserId, string OneTimePassword) : IRequest<PasswordResponse>;



