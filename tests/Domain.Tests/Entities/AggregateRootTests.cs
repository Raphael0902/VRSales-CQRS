using System;
using System.Collections.Generic;
using System.Linq;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;
using Xunit;

namespace StorIA.Core.Domain.Tests.Entities
{
    // Concrete implementations for testing the abstract AggregateRoot
    public record TestEvent(Guid AggregateId, string NewName) : DomainEventBase(AggregateId);

    public record AnotherTestEvent(Guid AggregateId) : DomainEventBase(AggregateId);

    public class TestSnapshot : Snapshot
    {
        public string Name { get; }

        public TestSnapshot(Guid aggregateId, int version, string name) : base(aggregateId, version, System.Text.Json.JsonSerializer.Serialize(new { Name = name }))
        {
            Name = name;
        }
    }

    public class TestAggregate : AggregateRoot
    {
        public string? Name { get; private set; }
        public bool StateEnsured { get; private set; }

        public TestAggregate() { }

        public TestAggregate(Guid id)
        {
            Id = id;
        }

        public void ChangeName(string newName)
        {
            ApplyChange(new TestEvent(Id, newName));
        }

        public void DoSomethingElse()
        {
            ApplyChange(new AnotherTestEvent(Id));
        }

        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case TestEvent e:
                    Name = e.NewName;
                    break;
                case AnotherTestEvent:
                    // No state change, just testing event application
                    break;
            }
        }

        protected override void EnsureValidState()
        {
            StateEnsured = true;
        }

        public override void RestoreFromSnapshot(Snapshot? snapshot)
        {
            if (snapshot is TestSnapshot testSnapshot)
            {
                Id = testSnapshot.AggregateId;
                Version = testSnapshot.Version;
                var state = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(testSnapshot.State);
                Name = state.GetProperty("Name").GetString();
            }
        }

        public override Snapshot? CreateSnapshot()
        {
            return new TestSnapshot(Id, Version, Name ?? string.Empty);
        }
    }

    public class AggregateRootTests
    {
        [Fact]
        public void Constructor_Should_Initialize_With_Zero_Version_And_No_Events()
        {
            // Arrange & Act
            var aggregate = new TestAggregate();

            // Assert
            Assert.Equal(0, aggregate.Version);
            Assert.Empty(aggregate.GetUncommittedEvents());
        }

        [Fact]
        public void ApplyChange_Should_Increment_Version()
        {
            // Arrange
            var aggregate = new TestAggregate();

            // Act
            aggregate.ChangeName("Test Name");

            // Assert
            Assert.Equal(1, aggregate.Version);
        }

        [Fact]
        public void ApplyChange_Should_Add_Event_To_Uncommitted_Events()
        {
            // Arrange
            var aggregate = new TestAggregate();

            // Act
            aggregate.ChangeName("Test Name");

            // Assert
            var uncommittedEvents = aggregate.GetUncommittedEvents();
            Assert.Single(uncommittedEvents);
            var domainEvent = uncommittedEvents.First() as TestEvent;
            Assert.NotNull(domainEvent);
            Assert.Equal("Test Name", domainEvent.NewName);
        }

        [Fact]
        public void ApplyChange_Should_Invoke_When_Method_And_Mutate_State()
        {
            // Arrange
            var aggregate = new TestAggregate();

            // Act
            aggregate.ChangeName("New State");

            // Assert
            Assert.Equal("New State", aggregate.Name);
        }

        [Fact]
        public void ApplyChange_Should_Call_EnsureValidState()
        {
            // Arrange
            var aggregate = new TestAggregate();

            // Act
            aggregate.ChangeName("Test Name");

            // Assert
            Assert.True(aggregate.StateEnsured);
        }

        [Fact]
        public void MarkEventsAsCommitted_Should_Clear_Uncommitted_Events()
        {
            // Arrange
            var aggregate = new TestAggregate();
            aggregate.ChangeName("Test Name");

            // Act
            aggregate.MarkEventsAsCommitted();

            // Assert
            Assert.Empty(aggregate.GetUncommittedEvents());
        }

        [Fact]
        public void GetUncommittedEvents_Should_Return_ReadOnly_Collection()
        {
            // Arrange
            var aggregate = new TestAggregate();
            aggregate.ChangeName("Test Name");

            // Act
            var events = aggregate.GetUncommittedEvents();

            // Assert
            Assert.IsAssignableFrom<IReadOnlyCollection<IDomainEvent>>(events);
            Assert.Throws<NotSupportedException>(() => ((IList<IDomainEvent>)events).Add(new TestEvent(Guid.NewGuid(), "another")));
        }

        [Fact]
        public void LoadFromHistory_Should_Rebuild_State_And_Increment_Version()
        {
            // Arrange
            var aggregate = new TestAggregate();
            var aggregateId = Guid.NewGuid();
            var history = new List<IDomainEvent>
            {
                new TestEvent(aggregateId, "First Name"),
                new AnotherTestEvent(aggregateId),
                new TestEvent(aggregateId, "Final Name")
            };

            // Act
            aggregate.LoadFromHistory(history);

            // Assert
            Assert.Equal("Final Name", aggregate.Name);
            Assert.Equal(3, aggregate.Version);
        }

        [Fact]
        public void LoadFromHistory_Should_Not_Add_Events_To_Uncommitted_List()
        {
            // Arrange
            var aggregate = new TestAggregate();
            var history = new List<IDomainEvent> { new TestEvent(Guid.NewGuid(), "Some Name") };

            // Act
            aggregate.LoadFromHistory(history);

            // Assert
            Assert.Empty(aggregate.GetUncommittedEvents());
        }

        [Fact]
        public void LoadFromHistory_Should_Handle_Empty_History()
        {
            // Arrange
            var aggregate = new TestAggregate();
            var history = new List<IDomainEvent>();

            // Act
            aggregate.LoadFromHistory(history);

            // Assert
            Assert.Equal(0, aggregate.Version);
            Assert.Null(aggregate.Name);
            Assert.Empty(aggregate.GetUncommittedEvents());
        }

        [Fact]
        public void LoadFromHistory_Should_Handle_Null_Events_In_History()
        {
            // Arrange
            var aggregate = new TestAggregate();
            var aggregateId = Guid.NewGuid();
            var history = new List<IDomainEvent?>
            {
                new TestEvent(aggregateId, "First"),
                null,
                new TestEvent(aggregateId, "Second")
            };

            // Act
            aggregate.LoadFromHistory(history!);

            // Assert
            Assert.Equal(2, aggregate.Version);
            Assert.Equal("Second", aggregate.Name);
            Assert.Empty(aggregate.GetUncommittedEvents());
        }

        [Fact]
        public void CreateSnapshot_Should_Return_Correct_Snapshot_Of_Current_State()
        {
            // Arrange
            var aggregateId = Guid.NewGuid();
            var aggregate = new TestAggregate(aggregateId);
            aggregate.ChangeName("Snapshot State"); // Version 1
            aggregate.DoSomethingElse(); // Version 2

            // Act
            var snapshot = aggregate.CreateSnapshot() as TestSnapshot;

            // Assert
            Assert.NotNull(snapshot);
            Assert.Equal(aggregateId, snapshot.AggregateId);
            Assert.Equal(2, snapshot.Version);
            Assert.Equal("Snapshot State", snapshot.Name);
        }

        [Fact]
        public void RestoreFromSnapshot_Should_Correctly_Restore_State()
        {
            // Arrange
            var aggregateId = Guid.NewGuid();
            var aggregate = new TestAggregate();
            var snapshot = new TestSnapshot(aggregateId, 5, "Restored Name");

            // Act
            aggregate.RestoreFromSnapshot(snapshot);

            // Assert
            Assert.Equal(aggregateId, aggregate.Id);
            Assert.Equal(5, aggregate.Version);
            Assert.Equal("Restored Name", aggregate.Name);
        }

        [Fact]
        public void RestoreFromSnapshot_With_Null_Snapshot_Should_Not_Change_State()
        {
            // Arrange
            var aggregate = new TestAggregate(Guid.NewGuid());
            aggregate.ChangeName("Initial State");

            var initialState = aggregate.Name;
            var initialVersion = aggregate.Version;
            var initialId = aggregate.Id;

            // Act
            aggregate.RestoreFromSnapshot(null);

            // Assert
            Assert.Equal(initialId, aggregate.Id);
            Assert.Equal(initialVersion, aggregate.Version);
            Assert.Equal(initialState, aggregate.Name);
        }

        [Fact]
        public void RestoreFromSnapshot_With_Incorrect_Snapshot_Type_Should_Not_Change_State()
        {
            // Arrange
            var aggregate = new TestAggregate(Guid.NewGuid());
            aggregate.ChangeName("Initial State");
            var incorrectSnapshot = new Snapshot(Guid.NewGuid(), 10, "{}"); // Base snapshot, not TestSnapshot

            var initialState = aggregate.Name;
            var initialVersion = aggregate.Version;
            var initialId = aggregate.Id;

            // Act
            aggregate.RestoreFromSnapshot(incorrectSnapshot);

            // Assert
            Assert.Equal(initialId, aggregate.Id);
            Assert.Equal(initialVersion, aggregate.Version);
            Assert.Equal(initialState, aggregate.Name);
        }

        [Fact]
        public void Multiple_ApplyChange_Calls_Should_Correctly_Update_State_And_Version()
        {
            // Arrange
            var aggregate = new TestAggregate();

            // Act
            aggregate.ChangeName("First Change");
            aggregate.DoSomethingElse();
            aggregate.ChangeName("Second Change");

            // Assert
            Assert.Equal(3, aggregate.Version);
            Assert.Equal("Second Change", aggregate.Name);
            Assert.Equal(3, aggregate.GetUncommittedEvents().Count);
        }
    }
}
