

namespace DigitalWallet.Domain.Result.Errors
{
    public class ValidationErrors
    {
        public static readonly Error Falied =
         new("Validation.Falied", ErrorType.Validation, "Validation Failed");
    }
}
