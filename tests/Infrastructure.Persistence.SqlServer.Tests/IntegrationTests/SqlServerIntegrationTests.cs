using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using StorIA.Infrastructure.Persistence.SqlServer;
using Xunit;

namespace Infrastructure.Persistence.SqlServer.Tests.IntegrationTests
{
    public class SqlServerIntegrationTests : IAsyncLifetime
    {
        private readonly IContainer _sqlServerContainer;
        private string _connectionString;
        private Guid _tenantId;
        private Mock<IUserResolverService> _mockUserResolver;
        private Mock<ICryptoService> _mockCryptoService;
        private Mock<IStoriaPrincipalResolver> _mockPrincipalResolver;

        public SqlServerIntegrationTests()
        {
            _sqlServerContainer = new ContainerBuilder()
                .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
                .WithEnvironment("ACCEPT_EULA", "Y")
                .WithEnvironment("MSSQL_SA_PASSWORD", "yourStrong(!)Password")
                .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(1433))
                .Build();
        }

        public async Task InitializeAsync()
        {
            await _sqlServerContainer.StartAsync();
            _connectionString = $"Server=localhost,{_sqlServerContainer.GetMappedPublicPort(1433)};Database=StorIADbTest;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=True;";

            _mockUserResolver = new Mock<IUserResolverService>();
            _mockCryptoService = new Mock<ICryptoService>();
            _mockPrincipalResolver = new Mock<IStoriaPrincipalResolver>();

            // The tenant is created and its ID is then used for other tests.
            await using var dbContext = CreateDbContext();
            await dbContext.Database.MigrateAsync();
            var tenant = Tenant.Create("Test Tenant", "default");
            dbContext.Tenants.Add(tenant);
            await dbContext.SaveChangesAsync();
            _tenantId = tenant.Id;
            _mockUserResolver.Setup(s => s.GetTenantId()).Returns(_tenantId);
        }

        public Task DisposeAsync() => _sqlServerContainer.StopAsync();

        private SqlServerDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<SqlServerDbContext>()
                .UseSqlServer(_connectionString)
                .Options;
            var interceptor = new EncryptableEntityInterceptor(_mockCryptoService.Object, _mockPrincipalResolver.Object);
            return new SqlServerDbContext(options, _mockUserResolver.Object, interceptor);
        }

        [Fact(Skip = "Requires a running Docker environment.")]
        public async Task Can_Persist_And_Rehydrate_Full_Aggregate_Lifecycle()
        {
            await using var dbContext = CreateDbContext();
            var itemId = Guid.NewGuid();
            var newItem = new Item(itemId, _tenantId, "Test Item", "SKU-123", 10);

            dbContext.Items.Add(newItem);
            var eventsToStore = newItem.GetUncommittedEvents().Select(e => new StoredEvent(e.AggregateId, e.GetType().Name, Guid.Empty, newItem.Version, 1, JsonSerializer.Serialize(e, e.GetType()))).ToList();
            dbContext.StoredEvents.AddRange(eventsToStore);

            (await dbContext.SaveChangesAsync()).Should().Be(2); // Item + StoredEvent
            dbContext.ChangeTracker.Clear();

            var itemToUpdate = await dbContext.Items.FindAsync(itemId);
            itemToUpdate.IncreaseStock(5, Guid.NewGuid(), "Adding stock");

            var updateEvents = itemToUpdate.GetUncommittedEvents().Select(e => new StoredEvent(e.AggregateId, e.GetType().Name, Guid.Empty, itemToUpdate.Version, 1, JsonSerializer.Serialize(e, e.GetType()))).ToList();
            dbContext.StoredEvents.AddRange(updateEvents);
            (await dbContext.SaveChangesAsync()).Should().Be(2);
            dbContext.ChangeTracker.Clear();

            var eventHistoryData = await dbContext.StoredEvents.Where(e => e.AggregateId == itemId).OrderBy(e => e.Version).ToListAsync();
            var rehydratedItem = new Item();
            var domainAssembly = typeof(IDomainEvent).Assembly;
            var deserializedEvents = eventHistoryData.Select(e => {
                var eventType = domainAssembly.GetType($"StorIA.Core.Domain.Events.{e.EventType}");
                return (IDomainEvent)JsonSerializer.Deserialize(e.Data, eventType);
            });
            rehydratedItem.LoadFromHistory(deserializedEvents.OfType<IDomainEvent>());

            rehydratedItem.Quantity.Should().Be(15);
            rehydratedItem.Version.Should().Be(2);
        }

        [Fact(Skip = "Requires a running Docker environment.")]
        public async Task Can_Create_And_Restore_From_Snapshot()
        {
            await using var dbContext = CreateDbContext();
            var itemId = Guid.NewGuid();
            var item = new Item(itemId, _tenantId, "Snapshot Item", "SKU-SNAP", 20);
            item.IncreaseStock(10, Guid.Empty, "snap");
            item.UpdateName("New Snap Name");

            dbContext.Items.Add(item);
            await dbContext.SaveChangesAsync();
            item.MarkEventsAsCommitted();

            var snapshot = item.CreateSnapshot();
            var snapshotData = new SnapshotData(snapshot.AggregateId, snapshot.Version, item.GetType(), snapshot.State);
            dbContext.Snapshots.Add(snapshotData);
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();

            var retrievedSnapshot = await dbContext.Snapshots.FirstOrDefaultAsync(s => s.AggregateId == itemId);
            var itemToRestore = new Item();
            itemToRestore.RestoreFromSnapshot(new Snapshot(retrievedSnapshot.AggregateId, retrievedSnapshot.Version, retrievedSnapshot.Data));

            itemToRestore.Version.Should().Be(3);
            itemToRestore.Name.Should().Be("New Snap Name");
            itemToRestore.Quantity.Should().Be(30);
        }

        [Fact(Skip = "Requires a running Docker environment.")]
        public async Task EncryptableEntityInterceptor_Should_Encrypt_And_Decrypt_Data()
        {
            var secretValue = "This is a secret";
            var encryptedValue = "encrypted_value";

            _mockCryptoService.Setup(c => c.EncryptAsync(It.IsAny<StoriaPrincipal>(), secretValue, It.IsAny<string>()))
                             .ReturnsAsync(new EncryptedData { CipherText = encryptedValue });
            _mockCryptoService.Setup(c => c.DecryptAsync(It.IsAny<StoriaPrincipal>(), It.IsAny<EncryptedData>()))
                             .ReturnsAsync(secretValue);

            await using var dbContext = CreateDbContext();
            var provider = IdentityProvider.CreateOidcProvider(_tenantId, "TestOIDC", "Display", "auth", "client", secretValue, "scopes");

            dbContext.IdentityProviders.Add(provider);
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();

            var rawData = await dbContext.Database.SqlQueryRaw<string>($"SELECT ClientSecret FROM storia.identity_providers WHERE Id = '{provider.Id}'").SingleAsync();
            rawData.Should().Contain(encryptedValue);

            var retrievedProvider = await dbContext.IdentityProviders.FindAsync(provider.Id);
            retrievedProvider.ClientSecret.Should().Be(secretValue);
        }
    }
}
