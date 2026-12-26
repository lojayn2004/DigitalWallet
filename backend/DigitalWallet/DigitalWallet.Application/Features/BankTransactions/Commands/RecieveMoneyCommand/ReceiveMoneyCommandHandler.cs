using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using MediatR;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.RecieveMoneyCommand
{
    public class ReceiveMoneyCommandHandler(IUnitOfWork _unitOfWork,
        ITransactionParser _transactionParser):
        IRequestHandler<ReceiveMoneyCommand, Result>
    {
        public async Task<Result> Handle(ReceiveMoneyCommand request, CancellationToken cancellationToken)
        {
            var accountsRepo = _unitOfWork.GetRepository<BankAccount>();

            var account = await  accountsRepo.GetByIdAsync(request.AccountId, cancellationToken);
            if (account == null)
                return Result.Failure(AccountErrors.NotFound);

            var rawTransactions = request.data.Split("\n");
            var transactionsRepo = _unitOfWork.GetRepository<ReceiveTransaction>();
            foreach(var rawTrans in rawTransactions)
            {
               var transactionDto =  _transactionParser.Parse(rawTrans);

                transactionsRepo.Add(ReceiveTransaction.Create(request.AccountId, transactionDto.ReferenceCode,
                    transactionDto.RecievedAt, transactionDto.Amount, transactionDto.ExtraInfo));
            }

            await _unitOfWork.SavaChangesAsync(cancellationToken);
            return Result.Success();



        }
    }
}
