namespace DigitalWallet.Domain.Result.Errors
{
    public class AuthErrors
    {
        public static readonly Error InValidCredentials =
           new("Auth.InValidCredentials", ErrorType.NotFound, "Invalid credentials");

        public static readonly Error EmailAlreadyExists =
            new("Auth.EmailAlreadyExists", ErrorType.Conflict, "This email is already registered");



    }
}
