

using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.Bank;
using System.Text.Json;

namespace DigitalWallet.Application.Features.BankTransactions.Specifications
{
    public class MyTransactionDto
    {
        public Guid Id { get;  set; }
        public Guid AccountId { get;  set; }

        public BankAccount Account { get;  set; }

        public DateTimeOffset RecievedAt { get;  set; }

        public string ReferenceCode { get;  set; } = default!;

        public decimal Amount { get;  set; }

        public JsonDocument? ExtraInfo { get;  set; }
    }
    internal class GetMyTransactionsSpecification : BaseSpecification<ReceiveTransaction, MyTransactionDto>
    {
        public GetMyTransactionsSpecification(Guid userId): base(r => r.Account.UserId == userId)
        {
            AddInclude(r => r.Account);
            Projection = transaction => new MyTransactionDto
            {
                Id = transaction.Id,
                AccountId = transaction.AccountId,
                RecievedAt = transaction.RecievedAt,
                ReferenceCode = transaction.ReferenceCode,
                Amount = transaction.Amount,
                ExtraInfo = transaction.ExtraInfo


            };
        }
    }
}
