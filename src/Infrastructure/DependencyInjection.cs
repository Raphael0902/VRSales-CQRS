using MassTransit;

using MediatR;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using Scrutor;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Actions;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Application.Interfaces.Monitoring;
using StorIA.Core.Application.Sagas;
using StorIA.Core.Application.Settings;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Sales;
using StorIA.Core.Domain.Interfaces;
using StorIA.Core.Infrastructure.Consumers;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Core.Infrastructure.Scripting.Core;
using StorIA.Core.Infrastructure.Scripting.IronPython;
using StorIA.Core.Infrastructure.Scripting.Jint;
using StorIA.Core.Infrastructure.Services;
using StorIA.Infrastructure.Actions;
using StorIA.Infrastructure.Analytics;
using StorIA.Infrastructure.Authorization;
using StorIA.Infrastructure.Background;
using StorIA.Infrastructure.Consumers; // Added for OrderCreatedWorkflowStarter
using StorIA.Infrastructure.Events;
using StorIA.Infrastructure.EventSourcing;
using StorIA.Infrastructure.Extensions;
using StorIA.Infrastructure.Handlers;
using StorIA.Infrastructure.MessageBrokers;
using StorIA.Infrastructure.Monitoring;
using StorIA.Infrastructure.Persistence.Decorators;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StackExchange.Redis;
using StorIA.Infrastructure.Persistence.Repositories;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using StorIA.Infrastructure.Projections;
using StorIA.Infrastructure.Scripting;
using StorIA.Infrastructure.Security;
using StorIA.Infrastructure.Settings;
using StorIA.Infrastructure.Zeebe;
using StorIA.Infrastructure.Services;
using StorIA.Infrastructure.Workers;
using StorIA.Core.Application.Interfaces.Services;

using ApplicationIUnitOfWork = StorIA.Core.Application.Interfaces.IUnitOfWork;
using DomainIUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Infrastructure
{
    /// <summary>
    /// Composition Root helper for the Infrastructure layer.
    /// Registers all infrastructure-level services, repositories, and background workers into the DI container.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Adds Infrastructure services to the service collection.
        /// </summary>
        /// <param name="services">The DI container builder.</param>
        /// <param name="configuration">Application configuration root.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // --- Settings Validation ---
            services.AddOptions<JwtSettings>()
                .Bind(configuration.GetSection(JwtSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            // Bind business logic settings
            services.Configure<AccountSettings>(configuration.GetSection("AccountSettings"));
            services.Configure<TaxSettings>(configuration.GetSection("TaxSettings"));

            services.AddMemoryCache();
            services.AddHttpClient("GitHub", client =>
            {
                client.BaseAddress = new Uri("https://api.github.com");
                client.DefaultRequestHeaders.Add("User-Agent", "StorIA-LITE-API");
            });

            services.AddHttpClient("OPA", client =>
            {
                var opaUrl = configuration["OPA:Url"];
                if (!string.IsNullOrEmpty(opaUrl))
                {
                    client.BaseAddress = new Uri(opaUrl);
                }
            });

            services.AddSingleton<UpdateCheckService>();
            services.AddHostedService<UpdateCheckWorker>();
            services.AddHostedService<ApproveOrderWorker>();
            services.AddHostedService<ManualReviewWorker>();

            if (!string.IsNullOrEmpty(configuration["Zeebe:RestApiUrl"]) && !string.IsNullOrEmpty(configuration["InferenceApi:Url"]))
            {
                services.AddHostedService<FraudAnalysisWorker>();
            }

            services.AddScoped<IPluginPackageManager, PluginPackageManagerService>();

            services.AddHttpClient("Zeebe", client =>
            {
                var zeebeUrl = configuration["Zeebe:RestApiUrl"];
                if (!string.IsNullOrEmpty(zeebeUrl))
                {
                    client.BaseAddress = new Uri(zeebeUrl);
                }
            });

            services.AddScoped<UnitOfWork>();
            services.AddScoped<ApplicationIUnitOfWork>(sp => sp.GetRequiredService<UnitOfWork>());
            services.AddScoped<DomainIUnitOfWork>(sp => sp.GetRequiredService<UnitOfWork>());
            services.AddScoped<IPolicyRepository, PolicyRepository>();
            services.AddScoped<IOpaPolicyPublisher, OpaPolicyPublisher>();
            services.AddScoped<IScriptingEngine, JintScriptingEngine>();
            services.AddScoped<IScriptingEngine, IronPythonScriptingEngine>();
            services.AddScoped<IScriptingFactory, ScriptingFactory>();
            services.AddScoped<ITenantMetadataService, TenantMetadataService>();

            var kmsSettings = configuration.GetSection("KmsSettings").Get<KmsSettings>();
            if (kmsSettings == null)
            {
                throw new InvalidOperationException("KmsSettings is not configured in appsettings.toml.");
            }
            services.AddSingleton(Options.Create(kmsSettings));
            switch (kmsSettings.Provider?.ToUpperInvariant())
            {
                case "CLOUD":
                    services.AddSingleton<IKeyManagementService, CloudKeyManagementService>();
                    break;
                case "NONE":
                    services.AddSingleton<IKeyManagementService, NoOpKeyManagementService>();
                    break;
                case "INMEMORY":
                default:
                    services.AddSingleton<IKeyManagementService, InMemoryKeyManagementService>();
                    break;
            }

            services.AddScoped<IPolicyDecisionPoint, OpaPolicyDecisionPoint>();
            services.AddScoped<IStoriaPrincipalResolver, StoriaPrincipalResolver>();
            services.AddScoped<ITaxService, TaxService>();
            services.AddScoped<ISupplierInvoiceAnalysisService, MockInvoiceAnalysisService>();
            services.AddSingleton<IAccountConfigurationService, AccountConfigurationService>();
            services.AddSingleton<ITaxConfigurationRepository, ConfigurationTaxRepository>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ICryptoService, CryptoService>();
            services.AddScoped<ScopedPrincipalContext>();
            services.AddScoped<IPrincipalContext>(sp =>
            {
                var httpContextAccessor = sp.GetService<IHttpContextAccessor>();
                return httpContextAccessor?.HttpContext != null
                    ? new HttpPrincipalContext(httpContextAccessor)
                    : sp.GetRequiredService<ScopedPrincipalContext>();
            });

            services.AddScoped<IWebhookSender, WebhookSender>();
            services.AddScoped<ISafeHttpClient, SafeHttpClient>();
            services.AddScoped<IWebhookSubscriptionRepository, WebhookSubscriptionRepository>();
            services.AddConfigurableArchiver(configuration);
            services.AddScoped<ISigningService, JwtSigningService>();
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IUserResolverService, UserResolverService>();
            services.AddScoped<IJitProvisioningService, JitProvisioningService>();
            services.AddScoped<ProjectionManager>();
            services.AddScoped<INotificationHandler<IDomainEvent>, DomainEventAuditConsumer>();
            services.AddSingleton<IAnalyticsEventBus, KafkaAnalyticsEventBus>();
            services.AddScoped<INotificationHandler<IDomainEvent>, AnalyticsProjector>();
            // Ensure the correct OrderCreatedWorkflowStarter is used (from Consumers namespace)
            services.AddScoped<INotificationHandler<OrderCreatedEvent>, OrderCreatedWorkflowStarter>();
            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<ITaskCreator, TaskCreator>();
            services.AddSingleton<IAppMetrics, AppMetrics>();
            services.AddScoped<IWorkflowActionHandler, SendEmailActionHandler>();
            services.AddScoped<IEventStore, EventStore>();
            services.AddScoped(typeof(IAggregateRepository<>), typeof(AggregateRepository<>));

            // Fix for missing services
            services.AddScoped<IZeebeClient, ZeebeRestClient>();
            services.AddScoped<IWebhookDeliveryLogRepository, WebhookDeliveryLogRepository>();
            services.AddScoped<IScriptRepository, ScriptRepository>();
            services.AddScoped<IEventBus, DistributedEventBus>();
            services.AddScoped<IScriptExecutionService, JintScriptExecutionService>();

            if (configuration.GetValue<bool>("CacheSettings:Enabled"))
            {
                services.AddSingleton<IConnectionMultiplexer>(sp =>
                {
                    var redisConnectionString = configuration.GetConnectionString("Redis");
                    if (string.IsNullOrEmpty(redisConnectionString))
                    {
                        throw new InvalidOperationException("Redis cache is enabled, but the connection string 'Redis' is missing in the configuration.");
                    }
                    return ConnectionMultiplexer.Connect(redisConnectionString);
                });
            }


            services.Scan(scan => scan
                .FromAssemblies(typeof(AppDbContext).Assembly)
                .AddClasses(classes => classes.AssignableTo(typeof(IRepository<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            if (configuration.GetValue<bool>("CacheProvider:Enabled"))
            {
                services.Decorate(typeof(IRepository<>), typeof(CachingRepositoryDecorator<>));
                services.AddHostedService<AdaptiveSnapshotService>();
            }

            services.AddScoped<IItemReadModelRepository, ItemReadModelRepository>();
            services.AddScoped<IMovementReadModelRepository, MovementReadModelRepository>();
            services.AddScoped<IAccountReadModelRepository, AccountReadModelRepository>();
            services.AddScoped<IGeneralLedgerReadModelRepository, GeneralLedgerReadModelRepository>();
            services.AddScoped<ICustomerReadModelRepository, CustomerReadModelRepository>();
            services.AddScoped<IQuoteReadModelRepository, QuoteReadModelRepository>();
            services.AddScoped<ISalesOrderReadModelRepository, SalesOrderReadModelRepository>();
            services.AddScoped<IInvoiceReadModelRepository, InvoiceReadModelRepository>();

            // Scan for all projections except the Redis-specific one
            services.Scan(selector => selector
                .FromAssemblies(typeof(IProjection<>).Assembly)
                .AddClasses(classes => classes.AssignableTo(typeof(IProjection<>))
                    .Where(c => c.Name != nameof(SalesOrderBilledRedisProjection))) // Exclude Redis projection
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            // Conditionally register the Redis projection only if Redis cache is enabled and the provider is Redis
            var cacheProviderEnabled = configuration.GetValue<bool>("CacheProvider:Enabled");
            var cacheProvider = configuration.GetValue<string>("CacheProvider:Provider");
            if (cacheProviderEnabled && "REDIS".Equals(cacheProvider, StringComparison.OrdinalIgnoreCase))
            {
                services.AddScoped<IProjection<SalesOrderBilledEvent>, SalesOrderBilledRedisProjection>();
            }

            services.Decorate(typeof(IProjection<>), typeof(IdempotentProjectionDecorator<>));

            services.AddScoped(sp =>
            {
                var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("ClickHouse") ?? "Host=localhost;Protocol=http;Port=8123;Database=storia";
                return new ClickHouse.Client.ADO.ClickHouseConnection(connectionString);
            });

            services.AddHostedService<EventArchivalService>();

            if (configuration.GetValue<bool>("MessageBroker:Enabled"))
            {
                services.AddHostedService<WorkflowDefinitionDispatcher>();
                services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
            }

            return services;
        }
    }
}
