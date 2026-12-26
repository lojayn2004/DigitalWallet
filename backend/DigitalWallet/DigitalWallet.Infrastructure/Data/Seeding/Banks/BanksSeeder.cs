using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.Bank;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DigitalWallet.Infrastructure.Data.Seeding.Banks
{
    internal class BanksSeeder(ApplicationDbContext _dbContext) : IDataSeeder
    {
        internal class BankDto
        {
            public string Name { get; set; } = string.Empty;
        }
        public async Task SeedAsync(CancellationToken ct)
        {
            if (_dbContext.Database.GetMigrations().Any())
                await _dbContext.Database.MigrateAsync(ct);

            Console.WriteLine("Seeding Datatata Asynccccccc ");

            if(! (await _dbContext.Set<Bank>().AnyAsync(ct)))
            {
                var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seeding", "Banks", "banks.json");
                var banksJson = await File.ReadAllTextAsync(path, ct);

                var banks = JsonSerializer.Deserialize<IReadOnlyList<BankDto>>(banksJson);

                foreach(var bank in banks)
                {
                     _dbContext.Add(Bank.Create(bank.Name));

                }
                await _dbContext.SaveChangesAsync(ct);
            }
        }
    }
}
