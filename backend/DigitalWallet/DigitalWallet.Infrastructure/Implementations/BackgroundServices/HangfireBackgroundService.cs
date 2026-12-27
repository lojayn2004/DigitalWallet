using DigitalWallet.Application.Contracts;
using Hangfire;
using System.Linq.Expressions;

namespace DigitalWallet.Infrastructure.Implementations.BackgroundServices
{
    internal class HangfireBackgroundService(IBackgroundJobClient _client) : IBackgroundJobService
    {
        public void Enqueue<T>(Expression<Func<T, Task>> job)
        {
            _client.Enqueue(job);
        }
    }
}
