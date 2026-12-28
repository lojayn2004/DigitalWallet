namespace DigitalWallet.Application.Contracts
{
    public interface IJwtUtils
    {
         Task<string> GenerateJwtTokenAsync(Guid UserId);
          
    }
}
