

namespace DigitalWallet.Domain.Result.Errors
{
    public static  class MoneyTransactionErrors
    {
        public static readonly Error AmountLessThanZero =
            new("MoneyTransaction.AmountLessThanZero", ErrorType.Validation, "Amount Less Than zero");
    }
}
