using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using MediatR;

namespace DigitalWallet.Application.Features.BankAccounts.Commands.AddBankAccount
{
    internal class AddBankAccountCommandHandler(IUnitOfWork _unitOfWork, 
        IIdentityService _identityService): IRequestHandler<AddBankAccountCommand, Result<AddBankAccountCommandResult>>
    {
        public async Task<Result<AddBankAccountCommandResult>> Handle(AddBankAccountCommand request, 
            CancellationToken cancellationToken)
        {
            var bankRepo = _unitOfWork.GetRepository<Bank>();
            
            var bank = await bankRepo.GetByIdAsync(request.BankId, cancellationToken);

            if (bank == null)
                return Result<AddBankAccountCommandResult>.Failure(BankErrors.NotFound);

            var user = await _identityService.FindByIdAsync(request.UserId);
            if(user == null) 
                return Result<AddBankAccountCommandResult>.Failure(UserErrors.NotFound);

            var bankAccountResult = BankAccount.Create(request.BankId, request.UserId, request.initialBalance, request.currency);
            if (!bankAccountResult.IsSuccess)
                return Result<AddBankAccountCommandResult>.Failure(bankAccountResult.Error);

            var bankAccountsRepo = _unitOfWork.GetRepository<BankAccount>();
            var bankAccount = bankAccountResult.Value;
            bankAccountsRepo.Add(bankAccount);

            await _unitOfWork.SavaChangesAsync(cancellationToken);

            return Result<AddBankAccountCommandResult>.Success(new AddBankAccountCommandResult(bankAccount.Id));


        }
    }
}
