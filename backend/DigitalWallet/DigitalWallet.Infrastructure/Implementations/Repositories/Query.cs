using DigitalWallet.Application.Contracts;
using DigitalWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.Infrastructure.Implementations.Repositories
{
    internal class Query<Tin, Tout>(ApplicationDbContext _dbContext): IQuery<Tin, Tout> 
        where Tin: class
        where Tout: class
    {
        public async Task<IReadOnlyList<Tout>> GetAllAsync(BaseSpecification<Tin, Tout> spec)
        {
            var query = _dbContext.Set<Tin>().AsNoTracking();

            return await QueryEvaluator.CreateQuery<Tin, Tout>(query, spec).ToListAsync();

        }

        //public Task<Tout?> GetById(BaseSpecification<Tin, Tout> spec)
        //{
        //    throw new NotImplementedException();
        //}
    }

   
}
