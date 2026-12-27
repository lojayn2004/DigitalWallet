using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Models.User;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using MediatR;

namespace DigitalWallet.Application.Features.BankAccounts.Commands.AddBankAccount
{
    internal class AddBankAccountCommandHandler(IUnitOfWork _unitOfWork): IRequestHandler<AddBankAccountCommand, Result<AddBankAccountCommandResult>>
    {
        public async Task<Result<AddBankAccountCommandResult>> Handle(AddBankAccountCommand request, 
            CancellationToken cancellationToken)
        {
            var bankRepo = _unitOfWork.GetRepository<Bank>();
            var usersRepo = _unitOfWork.GetRepository<ApplicationUser>();

            var bank = await bankRepo.GetByIdAsync(request.BankId, cancellationToken);

            if (bank == null)
                return Result<AddBankAccountCommandResult>.Failure(BankErrors.NotFound);

            var user = await usersRepo.GetByIdAsync(request.UserId, cancellationToken);
            if(user == null) 
                return Result<AddBankAccountCommandResult>.Failure(UserErrors.NotFound);

            var bankAccount = BankAccount.Create(request.BankId, request.UserId, request.initialBalance, request.currency);

            var bankAccountsRepo = _unitOfWork.GetRepository<BankAccount>();
            bankAccountsRepo.Add(bankAccount);

            await _unitOfWork.SavaChangesAsync(cancellationToken);

            return Result<AddBankAccountCommandResult>.Success(new AddBankAccountCommandResult(bankAccount.Id));


        }
    }
}
