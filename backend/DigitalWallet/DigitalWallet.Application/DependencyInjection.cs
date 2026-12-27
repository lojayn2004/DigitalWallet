using DigitalWallet.Application.Behaviours;
using Microsoft.Extensions.DependencyInjection;


namespace DigitalWallet.Application
{
    public  static  class DependencyInjection
    {
        public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(options =>
            {
                options.RegisterServicesFromAssembly(typeof(IAssemblyMarker).Assembly);

                options.AddOpenBehavior(typeof(IdempotentCommandPipelineBehavior<,>));
            });




            return services;
        }
    }
}
