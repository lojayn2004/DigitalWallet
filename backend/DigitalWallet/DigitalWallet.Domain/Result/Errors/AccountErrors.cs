

namespace DigitalWallet.Domain.Result.Errors
{
    public static  class AccountErrors
    {
        public static readonly Error NotFound =
           new("Account.NotFound", ErrorType.NotFound, "Account Is not found");

        public static readonly Error AccountBalanceGreaterThanZero =
           new("Account.AccountBalanceGreaterThanZero", ErrorType.Validation, "Account Balance Must be greater than zero");
    }
}
