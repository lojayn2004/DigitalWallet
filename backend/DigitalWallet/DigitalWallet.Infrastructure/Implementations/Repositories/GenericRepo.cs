using DigitalWallet.Application.Contracts;
using DigitalWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace DigitalWallet.Infrastructure.Implementations.Repositories
{
    internal class GenericRepo<TEntity>(ApplicationDbContext _appDbContext): IGenericRepository<TEntity> where TEntity: class
    {
        public void Add(TEntity entity)
        {
            _appDbContext.Set<TEntity>().Add(entity);

        }

        public void Delete(TEntity entity)
        {
            _appDbContext.Set<TEntity>().Remove(entity);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct)
        {
            return await _appDbContext.Set<TEntity>().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _appDbContext.Set<TEntity>().FindAsync(id, ct);
        }

        
        public void Update(TEntity entity)
        {
            _appDbContext.Set<TEntity>().Update(entity);
        }
    }
}

