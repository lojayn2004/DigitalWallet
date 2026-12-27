using DigitalWallet.Application.Common.Dtos.ReceiveTransactions;
using DigitalWallet.Application.Contracts;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DigitalWallet.Infrastructure.Implementations.TransactionParsers
{
    internal class PayTechTransactionParser : ITransactionParser
    {
        //20250615156,50#202506159000001#note/debt payment march/internal_reference/A462JE81
        public ReceiveTransactionParserDto Parse(string transactionLine)
        {
            var parts = transactionLine.Split("#");

            Console.WriteLine($"dksssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss");
            foreach(var part in parts)
            {
                Console.WriteLine(part);
            }
            Console.WriteLine($"dksssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss");

            var referenceCode = parts[1];

            var receivedAtStr = parts[0].Substring(0, 8);
            var receivedAt = DateTime.ParseExact(receivedAtStr, "yyyyMMdd", CultureInfo.InvariantCulture);
            var amountStr = parts[0].Substring(8);
            var amount = decimal.Parse(amountStr, CultureInfo.InvariantCulture);


            var extraInfo = GetJsonDoc(parts[2].Split("/"));
           

            var receiveTransactionDto = new ReceiveTransactionParserDto()
            {
                ReferenceCode = referenceCode,
                RecievedAt = receivedAt.ToUniversalTime(),
                Amount = amount,
                ExtraInfo = extraInfo

            };

            return receiveTransactionDto;

        }


        private JsonDocument GetJsonDoc(string[] extraInfo)
        {
            var jsonObject = new JsonObject();
            for (int i = 0; i < extraInfo.Length - 1; i += 2)
            {
                jsonObject[extraInfo[i]] = extraInfo[i + 1];
            }

            return JsonSerializer.SerializeToDocument(jsonObject);
        }
    }
}
