using DigitalWallet.Application.Behaviors;
using DigitalWallet.Application.Behaviours;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;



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
                options.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddValidatorsFromAssembly(typeof(IAssemblyMarker).Assembly);




            return services;
        }
    }
}
