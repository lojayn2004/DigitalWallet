

namespace DigitalWallet.Application.Contracts
{
    public interface IGenericRepository<TEntity> where TEntity: class
    {
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct);

        Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct);

        void Add(TEntity entity);

        void Update(TEntity entity);

        void Delete(TEntity entity);
    }
}
