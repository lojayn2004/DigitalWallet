
namespace DigitalWallet.Domain.Result
{
    public record Error(string Code, ErrorType Type, string Message);
   
}
