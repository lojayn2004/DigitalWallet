using DigitalWallet.Application.Contracts;
using DigitalWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.Infrastructure.Implementations.Idempotency
{
    internal class IdempotencyService(ApplicationDbContext _dbContext): IIdempotencyService
    {
        public async Task CreateRequestAsync(Guid requestId, string name)
        {
            var idempotentRequest = new IdempotentRequest()
            {
                Id = requestId,
                Name = name,
                CreatedOnUtc = DateTime.UtcNow
            };
            _dbContext.Add(idempotentRequest);
            await _dbContext.SaveChangesAsync();
        }
        

        public async Task<bool> RequestExistsAsync(Guid requestId)
        {
            return await _dbContext.Set<IdempotentRequest>().AnyAsync(r => r.Id == requestId);

        }
    }
}
