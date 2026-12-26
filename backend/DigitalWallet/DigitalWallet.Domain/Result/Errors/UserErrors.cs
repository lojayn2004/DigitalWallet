namespace DigitalWallet.Domain.Result.Errors
{
    public static class UserErrors
    {
        public static readonly Error NotFound =
           new("User.NotFound", ErrorType.NotFound, "User Is not found");
    }
}
