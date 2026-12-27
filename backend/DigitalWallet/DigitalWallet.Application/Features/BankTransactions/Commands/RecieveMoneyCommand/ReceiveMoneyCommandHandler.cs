using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using MediatR;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.RecieveMoneyCommand
{
    public class ReceiveMoneyCommandHandler(IUnitOfWork _unitOfWork,
        IJobSchedular _jobSchedular):
        IRequestHandler<ReceiveMoneyCommand, Result>
    {
        public async Task<Result> Handle(ReceiveMoneyCommand request, CancellationToken cancellationToken)
        {
            var accountsRepo = _unitOfWork.GetRepository<BankAccount>();

            var account = await  accountsRepo.GetByIdAsync(request.AccountId, cancellationToken);
            if (account == null)
                return Result.Failure(AccountErrors.NotFound);

            _jobSchedular.EnqueueRecieveTransactionProcessing(request.AccountId, request.data, request.bankName);
            return Result.Success();



        }
    }
}
