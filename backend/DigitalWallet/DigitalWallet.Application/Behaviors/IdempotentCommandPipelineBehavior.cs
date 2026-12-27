using DigitalWallet.Application.Common;
using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Behaviours
{
    internal class IdempotentCommandPipelineBehavior<TRequest, TResponse>(
        IIdempotencyService _idempotencyService
        ):
        IPipelineBehavior<TRequest, TResponse>
        where TRequest: IdempotentCommand
        where TResponse: Result
    {
        public async Task<TResponse> Handle(TRequest request, 
            RequestHandlerDelegate<TResponse> next, 
            CancellationToken cancellationToken)
        {
            if (await _idempotencyService.RequestExistsAsync(request.RequestId))
            {
                return (TResponse) Result.Success();
            }

            await _idempotencyService.CreateRequestAsync(request.RequestId, typeof(TRequest).Name);

            var response = await next();
            return response;
        }
    }
}
