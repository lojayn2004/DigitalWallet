using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.Bank;
using Hangfire;
using Hangfire.Server;
using Microsoft.Extensions.DependencyInjection;


namespace DigitalWallet.Infrastructure.Jobs
{
    internal class RecieveTransactionJob(IUnitOfWork _unitOfWork,
        IServiceProvider _serviceProvider)
    {

        [AutomaticRetry(Attempts = 1, OnAttemptsExceeded = AttemptsExceededAction.Fail)]

        public async Task HandleAsync(Guid AccountId, string data, string bankName, PerformContext? context, CancellationToken ct)
        {
            int retryCount = context?.GetJobParameter<int>("RetryCount") ?? 0;
            int attempt = retryCount + 1;
            bool isLastAttempt = retryCount >= 3;
            try
            {
                var accountsRepo = _unitOfWork.GetRepository<BankAccount>();
                var account = await accountsRepo.GetByIdAsync(AccountId, ct);
                ITransactionParser _transactionParser = _serviceProvider.GetKeyedService<ITransactionParser>(bankName)!;
                var rawTransactions = data.Split("\n");
                var transactionsRepo = _unitOfWork.GetRepository<ReceiveTransaction>();
                foreach (var rawTrans in rawTransactions)
                {
                    
                    var transactionDto = _transactionParser.Parse(rawTrans);

                    transactionsRepo.Add(ReceiveTransaction.Create(AccountId, transactionDto.ReferenceCode,
                        transactionDto.RecievedAt, transactionDto.Amount, transactionDto.ExtraInfo));

                    account.AddToBalance(transactionDto.Amount);
                }

               


                await _unitOfWork.SavaChangesAsync(ct);
            }
            catch (Exception ex)
            {

                if (isLastAttempt)
                {
                   await HandleFaliure(AccountId, data, ct);

                }

                throw;



            }
        }


        private async Task HandleFaliure(Guid accountId, string data, CancellationToken ct)
        {
            var failedJobsRepo = _unitOfWork.GetRepository<FailedReceiveTransactionJob>();
            
       

            var failedTransaction = new FailedReceiveTransactionJob()
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                Data = data,


            };


            failedJobsRepo.Add(failedTransaction);
            await _unitOfWork.SavaChangesAsync(ct);

        }
    }
}
