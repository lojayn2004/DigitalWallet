using DigitalWallet.Application.Common;
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.RecieveMoneyCommand
{
    public record ReceiveMoneyCommand
        (Guid RequestId,
        Guid AccountId, string data, string bankName) : IdempotentCommand(RequestId);

}
