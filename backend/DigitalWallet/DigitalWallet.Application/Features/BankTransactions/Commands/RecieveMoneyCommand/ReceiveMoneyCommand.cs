using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.RecieveMoneyCommand
{
    public record ReceiveMoneyCommand
        (Guid AccountId, string data): IRequest<Result>
    {
    }
}
