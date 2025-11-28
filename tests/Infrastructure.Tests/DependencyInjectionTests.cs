using Xunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using StorIA.Infrastructure;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Infrastructure.Security;
using StorIA.Core.Application.Interfaces.Services;
using StorIA.Infrastructure.Services;
using MediatR;
using Moq;
using StorIA.Core.Domain.Interfaces;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Authorization;
using Microsoft.Extensions.Hosting;
using StorIA.Infrastructure.Background;
using StorIA.Infrastructure.Workers;
using StorIA.Core.Application.Features.Tenants.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.EventSourcing;
using StorIA.Core.Application.Common.Services;
using Microsoft.EntityFrameworkCore;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using System.Linq;

namespace Infrastructure.Tests
{
    public class DependencyInjectionTests
    {
        private IConfigurationRoot BuildConfiguration(Dictionary<string, string?>? initialData = null)
        {
            var defaultSettings = new Dictionary<string, string?>
            {
                { "JwtSettings:Secret", "a-very-secret-and-long-key-for-testing" },
                { "JwtSettings:Issuer", "test-issuer" },
                { "JwtSettings:Audience", "test-audience" },
                { "KmsSettings:Provider", "INMEMORY" },
                { "CacheSettings:Enabled", "false" },
                { "MessageBroker:Enabled", "false" }
            };

            var configBuilder = new ConfigurationBuilder();
            configBuilder.AddInMemoryCollection(defaultSettings);
            if(initialData != null)
            {
                configBuilder.AddInMemoryCollection(initialData);
            }
            return configBuilder.Build();
        }

        private ServiceCollection GetServiceCollection(IConfiguration configuration)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AssignTenantHomeRegionCommand).Assembly));
            services.AddHttpContextAccessor();

            var mockMessageBroker = new Mock<IMessageBroker>();
            services.AddSingleton(mockMessageBroker.Object);

            var dbContextOptions = new DbContextOptions<AppDbContext>();
            var mockUserResolver = new Mock<IUserResolverService>();
            var mockCryptoService = new Mock<ICryptoService>();
            var mockPrincipalResolver = new Mock<IStoriaPrincipalResolver>();

            var encryptableEntityInterceptor = new EncryptableEntityInterceptor(mockCryptoService.Object, mockPrincipalResolver.Object);

            var mockDbContext = new Mock<AppDbContext>(dbContextOptions, mockUserResolver.Object, encryptableEntityInterceptor);

            services.AddSingleton(mockDbContext.Object);
            return services;
        }

        [Fact]
        public void AddInfrastructure_Should_Register_Core_Services()
        {
            // Arrange
            var configuration = BuildConfiguration(new Dictionary<string, string?> { { "MessageBroker:Enabled", "true" } });
            var services = GetServiceCollection(configuration);

            // Act
            services.AddInfrastructure(configuration);
            var serviceProvider = services.BuildServiceProvider();

            // Assert
            Assert.NotNull(serviceProvider.GetService<IStoriaPrincipalResolver>());
            Assert.NotNull(serviceProvider.GetService<IPasswordHasher>());
            Assert.NotNull(serviceProvider.GetService<ICryptoService>());
            Assert.NotNull(serviceProvider.GetService<IUserResolverService>());

            Assert.Contains(services, s => s.ServiceType == typeof(IEventStore) && s.ImplementationType == typeof(EventStore));
            Assert.Contains(services, s => s.ServiceType == typeof(IAggregateRepository<>) && s.ImplementationType == typeof(AggregateRepository<>));

            Assert.NotNull(serviceProvider.GetService<StorIA.Core.Application.Interfaces.IUnitOfWork>());
            Assert.NotNull(serviceProvider.GetService<StorIA.Core.Domain.Interfaces.IUnitOfWork>());
        }

        [Theory]
        [InlineData("INMEMORY", typeof(InMemoryKeyManagementService))]
        [InlineData("CLOUD", typeof(CloudKeyManagementService))]
        [InlineData("NONE", typeof(NoOpKeyManagementService))]
        [InlineData("inmemory", typeof(InMemoryKeyManagementService))]
        public void AddInfrastructure_Should_Register_Correct_Kms_Provider(string provider, System.Type expectedType)
        {
            // Arrange
            var configuration = BuildConfiguration(new Dictionary<string, string?> { { "KmsSettings:Provider", provider } });
            var services = GetServiceCollection(configuration);

            // Act
            services.AddInfrastructure(configuration);
            var serviceProvider = services.BuildServiceProvider();

            // Assert
            var kmsService = serviceProvider.GetService<IKeyManagementService>();
            Assert.NotNull(kmsService);
            Assert.IsType(expectedType, kmsService);
        }

        [Fact]
        public void AddInfrastructure_Should_Register_OpaPolicyDecisionPoint()
        {
            // Arrange
            var configuration = BuildConfiguration(new Dictionary<string, string?> { { "OPA:Url", "http://localhost:8181" } });
            var services = GetServiceCollection(configuration);

            // Act
            services.AddInfrastructure(configuration);
            var serviceProvider = services.BuildServiceProvider();

            // Assert
            var pdp = serviceProvider.GetService<IPolicyDecisionPoint>();
            Assert.NotNull(pdp);
            Assert.IsType<OpaPolicyDecisionPoint>(pdp);
        }

        [Fact]
        public void AddInfrastructure_Should_Register_Hosted_Services()
        {
            // Arrange
            var configuration = BuildConfiguration(new Dictionary<string, string?> { { "MessageBroker:Enabled", "true" } });
            var services = GetServiceCollection(configuration);

            // Act
            services.AddInfrastructure(configuration);

            // Assert
            Assert.Contains(services, s => s.ImplementationType == typeof(UpdateCheckWorker) && s.ServiceType == typeof(IHostedService));
            Assert.Contains(services, s => s.ImplementationType == typeof(ApproveOrderWorker) && s.ServiceType == typeof(IHostedService));
            Assert.Contains(services, s => s.ImplementationType == typeof(ManualReviewWorker) && s.ServiceType == typeof(IHostedService));
            Assert.Contains(services, s => s.ImplementationType == typeof(EventArchivalService) && s.ServiceType == typeof(IHostedService));
            Assert.Contains(services, s => s.ImplementationType == typeof(WorkflowDefinitionDispatcher) && s.ServiceType == typeof(IHostedService));
        }

        [Fact]
        public void AddInfrastructure_When_Zeebe_And_Inference_Configured_Registers_FraudAnalysisWorker()
        {
            // Arrange
            var configuration = BuildConfiguration(new Dictionary<string, string?>
            {
                { "Zeebe:RestApiUrl", "http://localhost:8080" },
                { "InferenceApi:Url", "http://localhost:5000" }
            });
            var services = GetServiceCollection(configuration);

            // Act
            services.AddInfrastructure(configuration);

            // Assert
            Assert.Contains(services, s => s.ImplementationType == typeof(FraudAnalysisWorker) && s.ServiceType == typeof(IHostedService));
        }

        [Fact]
        public void AddInfrastructure_When_Zeebe_Missing_Does_Not_Register_FraudAnalysisWorker()
        {
            // Arrange
             var configuration = BuildConfiguration(new Dictionary<string, string?>
            {
                { "InferenceApi:Url", "http://localhost:5000" }
            });
            var services = GetServiceCollection(configuration);

            // Act
            services.AddInfrastructure(configuration);

            // Assert
            Assert.DoesNotContain(services, s => s.ImplementationType == typeof(FraudAnalysisWorker) && s.ServiceType == typeof(IHostedService));
        }
    }
}
