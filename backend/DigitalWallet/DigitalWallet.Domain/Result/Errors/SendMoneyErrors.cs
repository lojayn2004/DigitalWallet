

namespace DigitalWallet.Domain.Result.Errors
{
    public static  class SendMoneyErrors
    {
        public static readonly Error CurrencyMisMatch =
         new("SendMoney.CurrencyMisMtach", ErrorType.Conflict, "Currencies Doesnot Match");


        public static readonly Error InSufficientBalance =
            new("SendMoney.InSufficientBalance", ErrorType.Validation, "Cannot Send Money, Insufficient Balance");
    }
}
