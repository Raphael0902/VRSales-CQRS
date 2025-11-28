using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using MongoDB.Driver;
using StorIA.Infrastructure.Persistence.MongoDB;
using System.Collections.Generic;

using EphemeralMongo;

namespace StorIA.Infrastructure.Persistence.MongoDB.Tests
{
    public class MongoContextTests : IDisposable
    {
        private readonly IMongoRunner _runner;
        private readonly IConfiguration _configuration;

        public MongoContextTests()
        {
            _runner = MongoRunner.Run();
            var connectionStringWithDb = $"{_runner.ConnectionString}/TestDatabase";
            var appSettings = new Dictionary<string, string?>
            {
                { "ConnectionStrings:DefaultConnection", connectionStringWithDb }
            };
            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(appSettings)
                .Build();
        }

        [Fact]
        public void Constructor_Should_Initialize_Client_And_Database()
        {
            // Act
            var context = new MongoContext(_configuration);
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            var mongoUrl = new MongoUrl(connectionString);

            // Assert
            context.Client.Should().NotBeNull();
            context.Client.Settings.Server.Host.Should().Be(mongoUrl.Server.Host);
            context.Client.Settings.Server.Port.Should().Be(mongoUrl.Server.Port);
        }

        [Fact]
        public void GetCollection_Should_Return_Valid_Collection()
        {
            // Arrange
            var context = new MongoContext(_configuration);
            var collectionName = "test-collection";

            // Act
            var collection = context.GetCollection<object>(collectionName);

            // Assert
            collection.Should().NotBeNull();
            collection.CollectionNamespace.CollectionName.Should().Be(collectionName);
        }
        public void Dispose()
        {
            _runner.Dispose();
        }
    }
}
