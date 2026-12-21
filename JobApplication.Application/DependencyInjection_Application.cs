using FluentValidation;
using JobApplication.Application.Behaviors;
using JobApplication.Domain.Factories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace JobApplication.Application
{
    public static class DependencyInjection_Application
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection_Application).Assembly;

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddValidatorsFromAssembly(assembly);

            services.AddAutoMapper(cfg => { }, assembly);

            services.AddTransient<IModelFactory, ModelFactory>();

            return services;
        }
    }
}
