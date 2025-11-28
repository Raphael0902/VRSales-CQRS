using System;

using MassTransit;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Application.Sagas;
using StorIA.Core.Infrastructure.Consumers;
using StorIA.Infrastructure.Events;
using StorIA.Infrastructure.Messaging.MassTransit;
using StorIA.Infrastructure.Messaging.NoOp;
using StorIA.Infrastructure.Workers;

namespace StorIA.Api.Extensions.Modules
{
    /// <summary>
    /// Extension methods for configuring the message broker and related services.
    /// </summary>
    public static class MessageBrokerExtensions
    {
        /// <summary>
        /// Configures and registers the message broker (RabbitMQ or No-Op) and MassTransit consumers based on configuration.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This method reads the <c>MessageBroker:Enabled</c> and <c>MessageBroker:Provider</c> settings.
        /// </para>
        /// <para>
        /// If enabled and set to 'RabbitMQ', it configures MassTransit with RabbitMQ, registers consumers (Sagas, Workers),
        /// and sets up specific queues for audit logs.
        /// </para>
        /// <para>
        /// If disabled or the provider is unknown, it registers No-Op implementations to ensure the application
        /// can start without a message broker dependency.
        /// </para>
        /// </remarks>
        /// <param name="services">The service collection to add services to.</param>
        /// <param name="config">The application configuration.</param>
        /// <returns>The updated service collection.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if RabbitMQ is enabled but critical configuration (Host, Username, Password) is missing.
        /// </exception>
        public static IServiceCollection AddConfiguredMessageBroker(this IServiceCollection services, IConfiguration config)
        {
            // CHECK ENABLED STATUS:
            // If the broker is globally disabled, register null-object implementations.
            if (!config.GetValue<bool>("MessageBroker:Enabled"))
            {
                services.AddSingleton<IMessageBroker, NoOpMessageBroker>();
                services.AddSingleton<IDomainEventDispatcher, NoOpDomainEventDispatcher>();

                // IN-MEMORY FALLBACK:
                // Even with No-Op, a minimal in-memory bus might be needed for decoupling internal components
                // that rely on MassTransit interfaces but don't need external transport.
                services.AddMassTransit(x =>
                {
                    x.UsingInMemory((context, cfg) =>
                    {
                        cfg.ConfigureEndpoints(context);
                    });
                });
                return services;
            }

            string provider = config.GetValue<string>("MessageBroker:Provider") ?? "None";

            if (provider.Equals("RabbitMQ", StringComparison.OrdinalIgnoreCase))
            {
                // REAL IMPLEMENTATION:
                // Register the concrete RabbitMQ-based broker and dispatcher.
                services.AddSingleton<IMessageBroker, MassTransitMessageBroker>();
                services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

                services.AddMassTransit(x =>
                {
                    // NAMING CONVENTION: Use kebab-case for queue names (e.g., "order-created").
                    x.SetKebabCaseEndpointNameFormatter();

                    // CONSUMER REGISTRATION:
                    // Register consumers handling specific background tasks.
                    x.AddConsumer<WebhookNotificationWorker>(cfg =>
                    {
                        // RETRY POLICY: Exponential backoff for webhook delivery failures.
                        cfg.UseMessageRetry(r => r.Exponential(3, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(2)));
                    });
                    x.AddConsumer<WebhookFaultConsumer>();
                    x.AddConsumer<IngestedEventWorker>();
                    x.AddConsumer<AuditEventEnrichmentWorker>();
                    x.AddConsumer<AuditLogIngestionWorker>();

                    // SAGA REGISTRATION:
                    // Stateful workflows (e.g., Order Billing) using Entity Framework for state persistence.
                    x.AddSagaStateMachine<OrderBillingSaga, OrderBillingSagaState>()
                        .EntityFrameworkRepository(r =>
                        {
                            r.ExistingDbContext<Infrastructure.Persistence.EntityFrameworkCore.AppDbContext>();
                            r.UsePostgres();
                        });

                    // TRANSPORT CONFIGURATION:
                    x.UsingRabbitMq((context, cfg) =>
                    {
                        var host = config["RabbitMQ:Host"];
                        if (string.IsNullOrEmpty(host))
                        {
                            throw new InvalidOperationException("MessageBroker is enabled with provider 'RabbitMQ' but RabbitMQ:Host is not configured.");
                        }

                        var username = config["RabbitMQ:Username"];
                        var password = config["RabbitMQ:Password"];

                        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                        {
                            throw new InvalidOperationException("RabbitMQ:Username and RabbitMQ:Password must be configured when the RabbitMQ provider is enabled.");
                        }

                        cfg.Host(host, "/", h =>
                        {
                            h.Username(username);
                            h.Password(password);
                        });

                        // SPECIFIC ENDPOINTS:
                        // Manually configure endpoints for audit processing to ensure strict queue naming.
                        cfg.ReceiveEndpoint("storia.audit.raw", e =>
                        {
                            e.ConfigureConsumer<AuditEventEnrichmentWorker>(context);
                        });

                        cfg.ReceiveEndpoint("storia.audit.enriched", e =>
                        {
                            e.ConfigureConsumer<AuditLogIngestionWorker>(context);
                        });

                        // AUTO CONFIGURATION:
                        // Automatically configure endpoints for all other registered consumers.
                        cfg.ConfigureEndpoints(context, KebabCaseEndpointNameFormatter.Instance);
                    });
                });
            }
            else
            {
                // DEFAULT FALLBACK:
                // If the provider string is not recognized, default to No-Op.
                services.AddSingleton<IMessageBroker, NoOpMessageBroker>();
                services.AddSingleton<IDomainEventDispatcher, NoOpDomainEventDispatcher>();
            }

            return services;
        }
    }
}
