using DigitalWallet.Application.Contracts;
using DigitalWallet.Application.Features.BankTransactions.Specifications;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.BankTransactions.Queries.GetMyTransactions
{
    internal class GetMyTransactionsQueryHandler(IQuery<ReceiveTransaction, MyTransactionDto> _query):
        IRequestHandler<GetMyTransactionsQuery, Result<IReadOnlyList<MyTransactionDto>>>
    {
        public async Task<Result<IReadOnlyList<MyTransactionDto>>> Handle(GetMyTransactionsQuery request, CancellationToken cancellationToken)
        {
            var myTransactions = await _query.GetAllAsync(new GetMyTransactionsSpecification(request.userId));

            return Result<IReadOnlyList<MyTransactionDto>>.Success(myTransactions);
        }
    }
}
