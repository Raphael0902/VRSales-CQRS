# Testing Guide: MongoDB Persistence Layer

This document provides conceptual guidelines for writing and running tests for the `Infrastructure.Persistence.MongoDB` project. The goal is to verify that the data access logic, particularly the `AggregateRepository` for MongoDB, works correctly with a real MongoDB instance.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [What to Test](#what-to-test)
3.  [How to Write Tests (Conceptual)](#how-to-write-tests-conceptual)
    -   [Setting up the Test Database](#setting-up-the-test-database)
    -   [Testing a Repository](#testing-a-repository)
4.  [Prerequisites](#prerequisites)
5.  [Key Tools](#key-tools)

---

### Testing Philosophy

Tests for the MongoDB persistence layer are **database integration tests**. They confirm that our application can correctly serialize, persist, and deserialize domain aggregates as BSON documents in a MongoDB collection.

The key objectives are:
-   **Correctness of Repository Logic:** Ensure repository methods correctly persist and retrieve the full state of our aggregates.
-   **Validity of BSON Mapping:** Implicitly verify that the MongoDB driver can correctly map domain entities to BSON and back without data loss.

Each test class runs in complete isolation against its own dedicated, ephemeral MongoDB instance managed by a Docker container. Unlike relational database tests, there is no schema migration step.

---

### What to Test

-   **Repository CRUD Operations:** Verify the `SaveAsync` and `LoadAsync` methods.
-   **Serialization/Deserialization:** Ensure that complex domain objects are correctly stored and retrieved from BSON documents.
-   **Query Logic:** If any custom query logic exists in the repositories, it should be tested here.

---

### How to Write Tests (Conceptual)

#### Setting up the Test Database

A test class should manage the lifecycle of an ephemeral MongoDB database using `Testcontainers`.

**Pseudo-code Example: Test Class Setup**

```csharp
public class MyMongoRepositoryTests : IAsyncLifetime
{
    private readonly MongoDbContainer _dbContainer;
    private IMongoDatabase _database;
    private IAggregateRepository<MyAggregate> _repository;

    public MyMongoRepositoryTests()
    {
        _dbContainer = new MongoDbBuilder().Build();
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        // Connect to the test container and get a database instance
        var client = new MongoClient(_dbContainer.GetConnectionString());
        _database = client.GetDatabase("test_db");

        // Initialize the repository with the test database
        _repository = new MongoDbAggregateRepository<MyAggregate>(_database);
    }

    public async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
    }
}
```

#### Testing a Repository

Test methods should perform a complete unit of work: create an entity, save it, load it back, and assert its state.

**Pseudo-code Example:**

```csharp
[Fact]
public async Task SaveAndLoad_Should_PersistAndRetrieveState()
{
    // ARRANGE: Create a domain aggregate.
    var aggregate = new MyAggregate();
    aggregate.PerformBusinessLogic();

    // ACT: Save and load the aggregate.
    await _repository.SaveAsync(aggregate);
    var loadedAggregate = await _repository.LoadAsync(aggregate.Id);

    // ASSERT: Verify the loaded state.
    loadedAggregate.Should().NotBeNull();
    loadedAggregate.Status.Should().Be(ExpectedStatus);
}
```

---

### Prerequisites

-   **Docker:** A running Docker environment is required.

### Key Tools

-   **xUnit:** Testing framework.
-   **Testcontainers.MongoDb:** For managing the MongoDB container.
-   **FluentAssertions:** For readable assertions.
-   **MongoDB.Driver:** The official driver for connecting to MongoDB.
