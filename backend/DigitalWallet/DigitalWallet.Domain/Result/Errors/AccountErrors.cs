

namespace DigitalWallet.Domain.Result.Errors
{
    public static  class AccountErrors
    {
        public static readonly Error NotFound =
           new("Account.NotFound", ErrorType.NotFound, "Account Is not found");
    }
}
