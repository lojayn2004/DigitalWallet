

namespace DigitalWallet.Domain.Result
{
    public enum ErrorType
    {
        NotFound = 404, 
        Validation = 400,
        Unauthorized = 401,
        Conflict = 409
    }
}
