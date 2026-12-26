

using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.Auth.Commands.Register
{
    public  record RegisterCommand(string Name): IRequest<Result<RegisterCommandResult>>
    {
    }
}
