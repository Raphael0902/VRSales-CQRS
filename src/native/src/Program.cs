using System;
using System.Linq;
using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using StorIA.Core.Domain.Interfaces;

namespace Storia.Native
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            var serviceProvider = services.BuildServiceProvider();

            // Example: Resolve and use a MediatR handler
            // var mediator = serviceProvider.GetRequiredService<IMediator>();
            // var result = mediator.Send(new YourRequest());
            // Console.WriteLine(result);
        }

        public static void ConfigureServices(IServiceCollection services)
        {
            var applicationAssembly = Assembly.Load("StorIA-Lite.Application");
            var infrastructureAssembly = Assembly.Load("StorIA-Lite.Infrastructure");

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));

            var repositoryTypes = infrastructureAssembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRepository<>)));

            foreach (var type in repositoryTypes)
            {
                var interfaceType = type.GetInterfaces().First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRepository<>));
                services.AddScoped(interfaceType, type);
            }
        }
    }
}
