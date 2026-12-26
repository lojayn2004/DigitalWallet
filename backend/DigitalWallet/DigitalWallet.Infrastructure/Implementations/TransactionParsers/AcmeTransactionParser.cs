using DigitalWallet.Application.Common.Dtos.ReceiveTransactions;
using DigitalWallet.Application.Contracts;
using System.Globalization;

namespace DigitalWallet.Infrastructure.Implementations.TransactionParsers
{
    internal class AcmeTransactionParser : ITransactionParser
    {
        // 156,50//202506159000001//20250615

        public ReceiveTransactionParserDto Parse(string transactionLine)
        {
            var parts = transactionLine.Split("//");

            foreach(var part in parts)
            {
                Console.Write($"PARTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT: ", part);
            }
            decimal amount = decimal.Parse(parts[0], CultureInfo.InvariantCulture);

            string referenceCode = parts[1];
            DateTimeOffset receivedAt = DateTime.ParseExact(parts[2], "yyyyMMdd", CultureInfo.InvariantCulture);


            var receiveTransactionDto = new ReceiveTransactionParserDto()
            {
                ReferenceCode = referenceCode,
                RecievedAt = receivedAt.ToUniversalTime(),
                Amount = amount

            };

            return receiveTransactionDto;


        }
    }
}
