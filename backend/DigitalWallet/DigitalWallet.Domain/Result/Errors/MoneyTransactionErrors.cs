

namespace DigitalWallet.Domain.Result.Errors
{
    public static  class MoneyTransactionErrors
    {
        public static readonly Error AmountLessThanZero =
            new("MoneyTransaction.AmountLessThanZero", ErrorType.Validation, "Amount Less Than zero");

        public static readonly Error CurrencyMisMatch =
       new("SendMoney.CurrencyMisMtach", ErrorType.Conflict, "Currencies Doesnot Match");


        public static readonly Error InSufficientBalance =
            new("SendMoney.InSufficientBalance", ErrorType.Validation, "Cannot Send Money, Insufficient Balance");


        public static readonly Error CouldNotSendMoney =
        new("SendMoney.CouldNotSendMoney", ErrorType.Conflict, "CouldNot Send Money, Check Sending Details, Try Again Later");

    }
}
