using DigitalWallet.Application.Features.BankTransactions.Specifications;
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.BankTransactions.Queries.GetMyTransactions
{
    public record GetMyTransactionsQuery(Guid userId): IRequest<Result<IReadOnlyList<MyTransactionDto>>>
    {
    }
}
