using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Common
{
    public abstract record IdempotentCommand(Guid RequestId) : IRequest<Result>
    ;
}
