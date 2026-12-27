using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using MediatR;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.SendMoneyCommand
{
    internal class SendMoneyCommandHandler(IUnitOfWork _unitOfWork) : IRequestHandler<SendMoneyCommand, Result>
    {
        public async Task<Result> Handle(SendMoneyCommand request, CancellationToken cancellationToken)
        {
            var accountsRepo = _unitOfWork.GetRepository<BankAccount>();

     
            var sender = await accountsRepo.GetByIdAsync(request.sendDto.SenderAccountId, cancellationToken);
            if (sender == null)
                return Result.Failure(AccountErrors.NotFound);

            var receiver = await accountsRepo.GetByIdAsync(request.sendDto.Receiver.AccountId, cancellationToken);
            if (receiver == null)
                return Result.Failure(AccountErrors.NotFound);

            if (receiver.Currency != sender.Currency || sender.Currency != request.sendDto.Currency)
                return Result.Failure(SendMoneyErrors.CurrencyMisMatch);

            if (receiver.Balance < request.sendDto.Price)
                return Result.Failure(SendMoneyErrors.InSufficientBalance);

            // 1- format the message 

            // 2- send to certain bank


            return Result.Success();




        }
    }
}
