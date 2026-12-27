
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.BankAccounts.Commands.AddBankAccount
{
    public  record AddBankAccountCommand(Guid UserId, Guid BankId, decimal initialBalance, 
        string currency ): IRequest<Result<AddBankAccountCommandResult>>
    {
    }
}
