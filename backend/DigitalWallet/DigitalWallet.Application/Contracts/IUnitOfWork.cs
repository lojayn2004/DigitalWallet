using DigitalWallet.Domain.Result;

namespace DigitalWallet.Application.Contracts
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : class;

        Task<Result<int>> SavaChangesAsync(CancellationToken ct);
    }
}
