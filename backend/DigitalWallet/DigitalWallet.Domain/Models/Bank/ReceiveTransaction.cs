using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using System.Text.Json;

namespace DigitalWallet.Domain.Models.Bank
{
    public class ReceiveTransaction
    {
        public Guid  Id { get; private set; }
        public Guid AccountId { get; private set; }

        public BankAccount Account { get; private set; }

        public DateTimeOffset RecievedAt { get; private set; }

        public string ReferenceCode { get; private set; } = default!;

        public decimal Amount { get; private set; }

        public JsonDocument? ExtraInfo { get; private set; }


        public static ReceiveTransaction Create(Guid accountId, string referenceCode, DateTimeOffset receivedAt, 
            decimal amount, JsonDocument? extraInfo = null)
        {
            

            var transaction = new ReceiveTransaction()
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                RecievedAt = receivedAt,
                ReferenceCode = referenceCode,
                Amount = amount,
                ExtraInfo = extraInfo
            };

            return transaction;
        }
    }
}
