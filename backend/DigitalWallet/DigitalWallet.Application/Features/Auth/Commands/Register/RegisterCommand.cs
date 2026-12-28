

using DigitalWallet.Application.Common.Dtos.Auth;
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.Auth.Commands.Register
{
    public  record RegisterCommand(string Email, string Name, string PhoneNumber, string Password): IRequest<Result<AuthResponse>>
    {
    }
}
