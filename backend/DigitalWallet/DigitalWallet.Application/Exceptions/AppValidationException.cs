

namespace DigitalWallet.Application.Exceptions
{
    public class AppValidationException: Exception
    {
        public readonly Dictionary<string, string[]> Errors;
        public AppValidationException(Dictionary<string, string[]> errors)
        {

            Errors = errors;
        }
    }
}
