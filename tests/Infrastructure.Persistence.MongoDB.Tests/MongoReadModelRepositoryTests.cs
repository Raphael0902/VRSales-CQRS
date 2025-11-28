using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using StorIA.Infrastructure.Persistence.MongoDB;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using EphemeralMongo;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace StorIA.Infrastructure.Persistence.MongoDB.Tests
{
    public class MongoReadModelRepositoryTests : IDisposable
    {
        private readonly IMongoRunner _runner;
        private readonly MongoContext _context;
        private readonly MongoReadModelRepository<TestReadModel> _repository;

        static MongoReadModelRepositoryTests()
        {
            try
            {
                BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));
            }
            catch (BsonSerializationException)
            {
                // Ignore if it's already registered
            }
        }

        public MongoReadModelRepositoryTests()
        {
            _runner = MongoRunner.Run();
            var connectionStringWithDb = $"{_runner.ConnectionString}/TestDatabase";
            var appSettings = new Dictionary<string, string?>
            {
                { "ConnectionStrings:DefaultConnection", connectionStringWithDb }
            };
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(appSettings)
                .Build();
            _context = new MongoContext(configuration);
            _repository = new MongoReadModelRepository<TestReadModel>(_context);
        }

        [Fact]
        public async Task AddAsync_Should_Insert_Entity()
        {
            // Arrange
            var entity = new TestReadModel { Id = Guid.NewGuid(), Name = "Test" };

            // Act
            await _repository.AddAsync(entity);

            // Assert
            var result = await _repository.GetByIdAsync(entity.Id);
            result.Should().NotBeNull();
            result!.Name.Should().Be("Test");
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Correct_Entity()
        {
            // Arrange
            var entity = new TestReadModel { Id = Guid.NewGuid(), Name = "Get Test" };
            await _repository.AddAsync(entity);

            // Act
            var result = await _repository.GetByIdAsync(entity.Id);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(entity.Id);
        }

        [Fact]
        public async Task UpdateAsync_Should_Replace_Entity()
        {
            // Arrange
            var entity = new TestReadModel { Id = Guid.NewGuid(), Name = "Initial Name" };
            await _repository.AddAsync(entity);
            entity.Name = "Updated Name";

            // Act
            await _repository.UpdateAsync(entity);

            // Assert
            var result = await _repository.GetByIdAsync(entity.Id);
            result!.Name.Should().Be("Updated Name");
        }

        [Fact]
        public async Task DeleteAsync_Should_Remove_Entity()
        {
            // Arrange
            var entity = new TestReadModel { Id = Guid.NewGuid(), Name = "Delete Test" };
            await _repository.AddAsync(entity);

            // Act
            await _repository.DeleteAsync(entity.Id);

            // Assert
            var result = await _repository.GetByIdAsync(entity.Id);
            result.Should().BeNull();
        }

        [Fact]
        public async Task FindAsync_Should_Return_Matching_Entities()
        {
            // Arrange
            var entity1 = new TestReadModel { Id = Guid.NewGuid(), Name = "Find 1" };
            var entity2 = new TestReadModel { Id = Guid.NewGuid(), Name = "Find 2" };
            await _repository.AddAsync(entity1);
            await _repository.AddAsync(entity2);

            // Act
            var results = await _repository.FindAsync(e => e.Name.StartsWith("Find"));

            // Assert
            results.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAllPagedAsync_Should_Return_Paginated_Results()
        {
            // Arrange
            var entities = new List<TestReadModel>();
            for (int i = 0; i < 15; i++)
            {
                entities.Add(new TestReadModel { Id = Guid.NewGuid(), Name = $"Page Test {i}" });
            }
            // Insert all at once for efficiency
            await _context.GetCollection<TestReadModel>("TestReadModels").InsertManyAsync(entities);


            // Act
            var pagedResult = await _repository.GetAllPagedAsync(2, 5);

            // Assert
            pagedResult.TotalCount.Should().Be(15);
            pagedResult.PageSize.Should().Be(5);
            pagedResult.PageNumber.Should().Be(2);
            pagedResult.Items.Should().HaveCount(5);
            pagedResult.Items.First().Name.Should().Be("Page Test 5");
        }

        [Fact]
        public async Task UpdateAsync_When_Id_Property_Is_Missing_Should_Throw()
        {
            // Arrange
            var repo = new MongoReadModelRepository<EntityWithoutId>(_context);
            var entity = new EntityWithoutId { Name = "No Id" };

            // Act
            Func<Task> act = async () => await repo.UpdateAsync(entity);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Entity must have an 'Id' property for update operations.");
        }

        [Fact]
        public async Task UpdateAsync_When_Id_Is_Null_Should_Throw()
        {
            // Arrange
            var repo = new MongoReadModelRepository<EntityWithNullableId>(_context);
            var entity = new EntityWithNullableId { Id = null, Name = "Null Id" };

            // Act
            Func<Task> act = async () => await repo.UpdateAsync(entity);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("The 'Id' property of the entity cannot be null for an update operation.");
        }

        public void Dispose()
        {
            _runner.Dispose();
        }

        private class TestReadModel
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        private class EntityWithoutId
        {
            public string Name { get; set; } = string.Empty;
        }

        private class EntityWithNullableId
        {
            public Guid? Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }
    }
}
