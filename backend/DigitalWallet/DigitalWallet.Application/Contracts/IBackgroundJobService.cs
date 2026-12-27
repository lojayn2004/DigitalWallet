using System.Linq.Expressions;

namespace DigitalWallet.Application.Contracts
{
    public interface IBackgroundJobService
    {
        void Enqueue<T>(Expression<Func<T, Task>> job); 
    }
}
