using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Result;
using DigitalWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.Infrastructure.Implementations.Repositories
{
    internal class UnitOfWork(ApplicationDbContext _dbContext): IUnitOfWork
    {
        private Dictionary<string, object> _repos = new();
        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            string repoName = typeof(TEntity).Name;
            if (!_repos.ContainsKey(repoName))
                _repos[repoName] = new GenericRepo<TEntity>(_dbContext);
            return (IGenericRepository<TEntity>)_repos[repoName];
        }

        public async Task<Result<int>> SavaChangesAsync(CancellationToken ct)
        {
            try
            {
                int result = await _dbContext.SaveChangesAsync(ct);
                return Result<int>.Success(1);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                //return Result<int>.Failure(CommonErrors.ConcurrencyConflict);
                return Result<int>.Success(-1);
            }
        }
    }
}
