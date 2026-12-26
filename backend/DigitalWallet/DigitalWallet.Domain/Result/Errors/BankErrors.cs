

namespace DigitalWallet.Domain.Result.Errors
{
    public static  class BankErrors
    {
        public static readonly Error NotFound =
           new("Bank.NotFound", ErrorType.NotFound, "Bank Is not found");
    }
}
