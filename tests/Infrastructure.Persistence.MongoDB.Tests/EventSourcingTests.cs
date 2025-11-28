using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EphemeralMongo;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;
using MongoDB.Driver;
using Xunit;

namespace StorIA.Infrastructure.Persistence.MongoDB.Tests
{
    public class EventSourcingTests : IDisposable
    {
        private readonly IMongoRunner _runner;
        private readonly MongoContext _context;
        private readonly MongoUnitOfWork _unitOfWork;
        private readonly MongoEventStore _eventStore;
        private readonly AggregateRepository<TestAggregate> _repository;

        static EventSourcingTests()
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

        public EventSourcingTests()
        {
            _runner = MongoRunner.Run();

            var builder = new global::MongoDB.Driver.MongoUrlBuilder(_runner.ConnectionString)
            {
                DatabaseName = "TestEventStore"
            };

            var appSettings = new Dictionary<string, string?>
            {
                { "ConnectionStrings:DefaultConnection", builder.ToString() }
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(appSettings).Build();
            _context = new MongoContext(configuration);
            _unitOfWork = new MongoUnitOfWork(_context);
            _eventStore = new MongoEventStore(_context, _unitOfWork);
            _repository = new AggregateRepository<TestAggregate>(_eventStore, _unitOfWork);
        }

        [Fact]
        public async Task SaveAsync_Should_Persist_New_Aggregate_And_Events()
        {
            // Arrange
            var aggregate = new TestAggregate(Guid.NewGuid(), "Initial Name");

            // Act
            await _repository.SaveAsync(aggregate);

            // Assert
            var rehydrated = await _repository.GetByIdAsync(aggregate.Id);
            rehydrated.Should().NotBeNull();
            rehydrated!.Id.Should().Be(aggregate.Id);
            rehydrated.Name.Should().Be("Initial Name");
            rehydrated.Version.Should().Be(1);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Rehydrate_Aggregate_From_Events()
        {
            // Arrange
            var id = Guid.NewGuid();
            var aggregate = new TestAggregate(id, "First");
            aggregate.ChangeName("Second");
            aggregate.ChangeName("Third");
            await _repository.SaveAsync(aggregate);

            // Act
            var rehydrated = await _repository.GetByIdAsync(id);

            // Assert
            rehydrated.Should().NotBeNull();
            rehydrated!.Version.Should().Be(3);
            rehydrated.Name.Should().Be("Third");
        }

        [Fact]
        public async Task SaveAsync_Should_Handle_Concurrency_Conflict()
        {
            // Arrange
            var id = Guid.NewGuid();
            var aggregate1 = new TestAggregate(id, "Initial");
            await _repository.SaveAsync(aggregate1);

            var aggregate2 = await _repository.GetByIdAsync(id);
            aggregate2!.ChangeName("Changed by 2");
            await _repository.SaveAsync(aggregate2);

            // Act
            aggregate1.ChangeName("Changed by 1");
            Func<Task> act = async () => await _repository.SaveAsync(aggregate1);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Concurrency conflict*");
        }

        [Fact]
        public async Task Snapshotting_Should_Be_Triggered_And_Used_For_Rehydration()
        {
            // Arrange
            var id = Guid.NewGuid();
            var aggregate = new TestAggregate(id, "Start");
            for (int i = 0; i < 11; i++) // 1 initial + 11 changes = 12 events
            {
                aggregate.ChangeName($"Update {i}");
            }
            await _repository.SaveAsync(aggregate);

            // Act
            var rehydrated = await _repository.GetByIdAsync(id);
            var snapshot = await _eventStore.GetLatestSnapshotAsync(id);

            // Assert
            snapshot.Should().NotBeNull();
            snapshot!.Version.Should().Be(12);

            rehydrated.Should().NotBeNull();
            rehydrated!.Version.Should().Be(12);
            rehydrated.Name.Should().Be("Update 10");
        }

        public void Dispose()
        {
            _runner.Dispose();
        }
    }

    // Test-specific Aggregate and Events
    public class TestAggregate : AggregateRoot
    {
        public string Name { get; private set; } = string.Empty;

        public TestAggregate() { } // Required for rehydration

        public TestAggregate(Guid id, string name)
        {
            ApplyChange(new TestAggregateCreated(id, name));
        }

        public void ChangeName(string newName)
        {
            ApplyChange(new TestAggregateNameChanged(Id, newName));
        }

        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case TestAggregateCreated e:
                    Id = e.AggregateId;
                    Name = e.Name;
                    break;
                case TestAggregateNameChanged e:
                    Name = e.NewName;
                    break;
            }
        }

        public override Snapshot CreateSnapshot()
        {
            var state = System.Text.Json.JsonSerializer.Serialize(new { Name });
            return new TestSnapshot(Id, Version, state, Name);
        }

        public override void RestoreFromSnapshot(Snapshot? snapshot)
        {
            if (snapshot is TestSnapshot ts)
            {
                Id = ts.AggregateId;
                Version = ts.Version;
                Name = ts.Name;
            }
        }
    }

    public record TestAggregateCreated(Guid AggregateId, string Name) : DomainEventBase(AggregateId);
    public record TestAggregateNameChanged(Guid AggregateId, string NewName) : DomainEventBase(AggregateId);

    public class TestSnapshot : Snapshot
    {
        public string Name { get; }
        public TestSnapshot(Guid aggregateId, int version, string state, string name) : base(aggregateId, version, state)
        {
            Name = name;
        }
    }
}
