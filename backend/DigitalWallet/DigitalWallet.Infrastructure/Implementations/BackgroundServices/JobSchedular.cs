using DigitalWallet.Application.Contracts;
using DigitalWallet.Infrastructure.Jobs;

namespace DigitalWallet.Infrastructure.Implementations.BackgroundServices
{
    internal class JobSchedular(IBackgroundJobService _backgroundJob) : IJobSchedular
    {
        public void EnqueueRecieveTransactionProcessing(Guid AccountId, string data, string bankName)
        {
            _backgroundJob.Enqueue<RecieveTransactionJob>(j => j.HandleAsync(AccountId, data, bankName,null, CancellationToken.None));
        }
    }
}
