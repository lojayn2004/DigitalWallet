

namespace DigitalWallet.Application.Contracts
{
    public interface IJobSchedular
    {
        void EnqueueRecieveTransactionProcessing(Guid AccountId, string data, string bankName);
    }
}
