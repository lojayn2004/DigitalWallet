using System.Text.Json;

namespace DigitalWallet.Application.Common.Dtos.ReceiveTransactions
{
    public class ReceiveTransactionParserDto
    {

        public DateTimeOffset RecievedAt { get;  set; }

        public string ReferenceCode { get;  set; } = default!;

        public decimal Amount { get;  set; }

        public JsonDocument? ExtraInfo { get; set; } = default!;
    }
}
