using System.Reflection;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

using StorIA.Core.Application.Common.Behaviors;
using StorIA.Core.Application.Common.Behaviours;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Mappings;
using StorIA.Core.Application.Services;

namespace StorIA.Core.Application
{
    /// <summary>
    /// Extension method for setting up dependency injection for the Application layer.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Adds the application layer services to the specified <see cref="IServiceCollection"/>.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
        /// <remarks>
        /// This method configures the following services:
        /// - **AutoMapper**: For object-to-object mapping between entities and DTOs.
        /// - **MediatR**: For implementing the CQRS pattern, including registering all handlers from the assembly.
        /// - **MediatR Pipeline Behaviors**: For cross-cutting concerns like authorization, tracing, caching, and observability.
        /// - **Application Services**: Scoped services that encapsulate business logic, such as IAuthService, IUserService, etc.
        /// </remarks>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register AutoMapper and find all mapping profiles in the current assembly.
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // Configure MediatR and register all handlers, validators, and pipeline behaviors
            // from the Application layer assembly.
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

                // Register MediatR pipeline behaviors for cross-cutting concerns.
                // These behaviors will wrap around the command and query handlers.
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(TracingBehavior<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(CachingPipelineBehavior<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ObservabilityPipelineBehavior<,>));
            });

            // Register application-specific services with a scoped lifetime.
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDomainHookService, DomainHookService>();
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<IMovementService, MovementService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IDashboardService, DashboardService>();

            return services;
        }
    }
}
