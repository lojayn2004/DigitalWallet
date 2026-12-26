
namespace DigitalWallet.Application.Contracts
{
    public interface IDataSeeder
    {
        Task SeedAsync(CancellationToken ct);

    }
}
