using DigitalWallet.Application.Common.Dtos.Auth;
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(string Email, string Password): IRequest<Result<AuthResponse>>
    {
    }
}
