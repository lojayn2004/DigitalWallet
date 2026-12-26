using DigitalWallet.Application.Common.Dtos.ReceiveTransactions;

namespace DigitalWallet.Application.Contracts
{
    public interface ITransactionParser
    {
        public ReceiveTransactionParserDto Parse(string transactionLine);
    }
}
