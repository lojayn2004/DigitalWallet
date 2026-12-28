using DigitalWallet.Application.Contracts;
using DigitalWallet.Infrastructure.Data;
using DigitalWallet.Infrastructure.Data.Seeding.Banks;
using DigitalWallet.Infrastructure.Data.Seeding.Roles;
using DigitalWallet.Infrastructure.Helpers;
using DigitalWallet.Infrastructure.Implementations.Auth;
using DigitalWallet.Infrastructure.Implementations.BackgroundServices;
using DigitalWallet.Infrastructure.Implementations.BankSender;
using DigitalWallet.Infrastructure.Implementations.Idempotency;
using DigitalWallet.Infrastructure.Implementations.Repositories;
using DigitalWallet.Infrastructure.Implementations.TransactionParsers;
using DigitalWallet.Infrastructure.Options;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

            services
              .AddIdentityCore<ApplicationUser>(options =>
              {
                  options.Password.RequireDigit = true;
                  options.Password.RequireLowercase = true;
                  options.Password.RequireUppercase = true;
                  options.Password.RequireNonAlphanumeric = true;
                  options.Password.RequiredLength = 8;
                  options.User.RequireUniqueEmail = true;
              })
              .AddRoles<IdentityRole<Guid>>()

              .AddEntityFrameworkStores<ApplicationDbContext>();

            services.AddOptions<JwtOptions>()
                  .BindConfiguration("JwtOptions")
                  .ValidateDataAnnotations()
                  .ValidateOnStart();


            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    var jwtOptions = configuration
                        .GetSection("JwtOptions")
                        .Get<JwtOptions>() ?? throw new InvalidOperationException("JWT options not configured");

                    options.TokenValidationParameters = TokenValidationHelper.GetTokenValidationParameters(jwtOptions);

                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/problem+json";

                           
                            var problemDetails = new
                            {
                                Title = "Invalid Credentials",
                                Code = "AuthErrors.InValidCredentials",
                                Status = StatusCodes.Status401Unauthorized,
                                Type = $"https://httpstatuses.io/401"

                            };
                            await context.Response.WriteAsJsonAsync(problemDetails);
                        },
                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            context.Response.ContentType = "application/problem+json";

                       
                            var problemDetails = new
                            {
                                Status = StatusCodes.Status403Forbidden,
                                Title = "UnAuthorized",
                                Code = "AuthErrors.UnAuthorized",
                                Type = $"https://httpstatuses.io/403"
                            };

                            await context.Response.WriteAsJsonAsync(problemDetails);
                        }

                    };
                });


            services.AddKeyedScoped<ITransactionParser, AcmeTransactionParser>("acme");
            services.AddKeyedScoped<ITransactionParser, PayTechTransactionParser>("pay-tech");

            services.AddScoped<IBankSender, BankSender>();
      

            services.AddScoped<IDataSeeder, RolesSeeder>();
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
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<IJwtUtils, JwtUtils>();

            services.AddScoped(typeof(IQuery<,>), typeof(Query<,>));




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
