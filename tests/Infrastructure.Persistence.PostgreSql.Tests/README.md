# Testing Guide: PostgreSQL Persistence Layer

This document provides conceptual guidelines for writing and running tests for the `Infrastructure.Persistence.PostgreSql` project. The primary goal of these tests is to verify that the data access logic, including Entity Framework Core mappings, repositories, and migrations, works correctly with a real PostgreSQL database.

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

Tests for the persistence layer are **database integration tests**. They are the only tests in the solution that should be coupled to a specific database technology. Their purpose is to provide confidence that our application can correctly interact with a PostgreSQL database.

The key objectives are:
-   **Correctness of Repository Logic:** Ensure repository methods correctly persist and retrieve aggregate states.
-   **Validity of EF Core Mappings:** Confirm that domain entities are correctly mapped to the database schema.
-   **Integrity of Migrations:** Verify that EF Core migrations can be applied successfully to a clean database.

Each test class must run in complete isolation against its own dedicated, ephemeral PostgreSQL instance managed by a Docker container.

---

### What to Test

-   **Repository CRUD Operations:** Verify that `SaveAsync` and `LoadAsync` methods for aggregates work as expected.
-   **Provider-Specific Queries:** If there are any raw SQL queries or EF Core constructs specific to PostgreSQL, they should be tested here.
-   **Transactions:** Ensure that the Unit of Work pattern correctly commits or rolls back transactions.
-   **Migrations:** The test setup itself serves as a test of the migrations, as they are applied to a fresh database on every run.

---

### How to Write Tests (Conceptual)

#### Setting up the Test Database

A test class should manage the lifecycle of an ephemeral PostgreSQL database using `Testcontainers`. The `IAsyncLifetime` interface in xUnit is ideal for this.

**Pseudo-code Example: Test Class Setup**

```csharp
public class MyRepositoryTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer;
    private PostgreSqlDbContext _dbContext;
    private IAggregateRepository<MyAggregate> _repository;

    public MyRepositoryTests()
    {
        // 1. Define the container configuration.
        _dbContainer = new PostgreSqlBuilder().Build();
    }

    public async Task InitializeAsync()
    {
        // 2. Start the container.
        await _dbContainer.StartAsync();

        // 3. Create a DbContext instance connected to the test container.
        var options = new DbContextOptionsBuilder<PostgreSqlDbContext>()
            .UseNpgsql(_dbContainer.GetConnectionString())
            .Options;
        _dbContext = new PostgreSqlDbContext(options);

        // 4. Apply migrations to create the schema.
        await _dbContext.Database.MigrateAsync();

        // 5. Initialize the repository with the test DbContext.
        _repository = new AggregateRepository<MyAggregate>(_dbContext);
    }

    public async Task DisposeAsync()
    {
        // 6. Stop and clean up the container after all tests in the class have run.
        await _dbContainer.StopAsync();
    }
}
```

#### Testing a Repository

Test methods should perform a complete unit of work: create an entity, save it, load it back, and assert its state.

**Pseudo-code Example:**

```csharp
[Fact]
public async Task SaveAndLoad_Should_PersistAndRetrieveAggregateState()
{
    // ARRANGE
    // 1. Create a new domain aggregate.
    var aggregate = new MyAggregate();
    aggregate.PerformBusinessLogic(); // Change its state

    // ACT
    // 2. Save the aggregate through the repository.
    await _repository.SaveAsync(aggregate);

    // 3. Load the aggregate back from the database using its ID.
    var loadedAggregate = await _repository.LoadAsync(aggregate.Id);

    // ASSERT
    // 4. Verify that the loaded aggregate's state is correct.
    loadedAggregate.Should().NotBeNull();
    loadedAggregate.Status.Should().Be(ExpectedStatus);
}
```

---

### Prerequisites

-   **Docker:** A running Docker environment is required to host the test database container.

### Key Tools

-   **xUnit:** Testing framework.
-   **Testcontainers.PostgreSql:** For managing the PostgreSQL container.
-   **FluentAssertions:** For readable assertions.
-   **Microsoft.EntityFrameworkCore.Design:** To apply migrations programmatically.
