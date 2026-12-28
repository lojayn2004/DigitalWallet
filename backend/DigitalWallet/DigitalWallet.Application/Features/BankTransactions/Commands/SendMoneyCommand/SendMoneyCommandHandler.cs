using DigitalWallet.Application.Contracts;
using DigitalWallet.Application.Utils;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using MediatR;
using System.Xml.Linq;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.SendMoneyCommand
{
    internal class SendMoneyCommandHandler(IUnitOfWork _unitOfWork, IBankSender _bankSender) : IRequestHandler<SendMoneyCommand, Result>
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
                return Result.Failure(MoneyTransactionErrors.CurrencyMisMatch);

            if (sender.Balance > request.sendDto.Price)
                return Result.Failure(MoneyTransactionErrors.InSufficientBalance);

            XElement sendMoneyBody = SendMoneyHelpers.GetXmlBodyForSendMoneyToBank(request);

            var result = await _bankSender.SendMoney(sendMoneyBody);
            if (!result)
                return Result.Failure(MoneyTransactionErrors.CouldNotSendMoney);

            var balanceAfterSending = await _bankSender.GetBalance(sender.Id);
            sender.UpdateBalance(balanceAfterSending);

            await _unitOfWork.SavaChangesAsync(cancellationToken);

            return Result.Success();

        }
    }
}
