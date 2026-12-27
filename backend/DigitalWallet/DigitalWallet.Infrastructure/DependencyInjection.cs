using DigitalWallet.Application.Contracts;
using DigitalWallet.Infrastructure.Data;
using DigitalWallet.Infrastructure.Data.Seeding.Banks;
using DigitalWallet.Infrastructure.Implementations.BackgroundServices;
using DigitalWallet.Infrastructure.Implementations.Idempotency;
using DigitalWallet.Infrastructure.Implementations.Repositories;
using DigitalWallet.Infrastructure.Implementations.TransactionParsers;
using DigitalWallet.Infrastructure.Jobs;
using Hangfire;
using Hangfire.PostgreSql;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DigitalWallet.Infrastructure
{
    public static  class DependencyInjection
    {
        public static IServiceCollection RegisterInfraStructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddKeyedScoped<ITransactionParser, AcmeTransactionParser>("acme");
            services.AddKeyedScoped<ITransactionParser, PayTechTransactionParser>("pay-tech");


            services.AddScoped<IDataSeeder, BanksSeeder>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();


            services.AddHangfire((sp, config) => {
                config
                    .UsePostgreSqlStorage(options =>
                         options.UseNpgsqlConnection(configuration.GetConnectionString("DefaultConnection")));
              
                    
            });

            services.AddHangfireServer();

            services.AddScoped<IBackgroundJobService, HangfireBackgroundService>();
            services.AddScoped<IJobSchedular, JobSchedular>();

            services.AddScoped<IIdempotencyService, IdempotencyService>();




            return services;
        }


        public static async Task SeedDataAsync(this IServiceProvider serviceProvider, CancellationToken ct)
        {
            using var scope = serviceProvider.CreateScope();
            var seeders = scope.ServiceProvider.GetServices<IDataSeeder>();
            foreach(var seeder in seeders)
            {
                await seeder.SeedAsync(ct);
            }

        }
    }
}
