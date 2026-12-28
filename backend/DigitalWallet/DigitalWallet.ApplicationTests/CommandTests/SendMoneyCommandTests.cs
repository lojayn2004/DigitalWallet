

namespace DigitalWallet.ApplicationTests.CommandTests
{
    public class SendMoneyCommandTests
    {
    }
}



//ublic async Task<Result> Handle(SendMoneyCommand request, CancellationToken cancellationToken)
//        {
//            var accountsRepo = _unitOfWork.GetRepository<BankAccount>();


//var sender = await accountsRepo.GetByIdAsync(request.sendDto.SenderAccountId, cancellationToken);
//if (sender == null)
//    return Result.Failure(AccountErrors.NotFound);

//var receiver = await accountsRepo.GetByIdAsync(request.sendDto.Receiver.AccountId, cancellationToken);
//if (receiver == null)
//    return Result.Failure(AccountErrors.NotFound);

//if (receiver.Currency != sender.Currency || sender.Currency != request.sendDto.Currency)
//    return Result.Failure(SendMoneyErrors.CurrencyMisMatch);

//if (receiver.Balance < request.sendDto.Price)
//    return Result.Failure(SendMoneyErrors.InSufficientBalance);

//XElement sendMoneyBody = SendMoneyHelpers.GetXmlBodyForSendMoneyToBank(request);

//var result = await _bankSender.SendMoney(sendMoneyBody);
//if (!result)
//    return Result.Failure(SendMoneyErrors.CouldNotSendMoney);

//var balanceAfterSending = await _bankSender.GetBalance(sender.Id);
//sender.UpdateBalance(balanceAfterSending);

//await _unitOfWork.SavaChangesAsync(cancellationToken);

//return Result.Success();

//        }