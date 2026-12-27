
namespace DigitalWallet.Infrastructure.Jobs
{
    internal class FailedReceiveTransactionJob
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }

        public string Data { get; set; }
    }
}
