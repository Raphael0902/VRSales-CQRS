# Testing Guide: SQL Server Persistence Layer

This document provides conceptual guidelines for writing and running tests for the `Infrastructure.Persistence.SqlServer` project. The primary goal is to verify that the data access logic works correctly with a real Microsoft SQL Server database.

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

Tests for this project are **database integration tests**. They are meant to confirm that our application can correctly interact with a SQL Server database, validating repository logic, EF Core mappings, and migrations.

Each test class must run in complete isolation against its own dedicated, ephemeral SQL Server instance managed by a Docker container.

---

### What to Test

-   **Repository CRUD Operations:** Verify `SaveAsync` and `LoadAsync` methods.
-   **Provider-Specific Features:** Test any raw SQL or EF Core constructs specific to SQL Server, such as the `PollyExecutionStrategy` for resilience.
-   **Transactions and Migrations:** Ensure the Unit of Work pattern is effective and that migrations can be applied to a clean database.

---

### How to Write Tests (Conceptual)

#### Setting up the Test Database

A test class should manage the lifecycle of an ephemeral SQL Server database using `Testcontainers`.

**Pseudo-code Example: Test Class Setup**

```csharp
public class MyRepositoryTests : IAsyncLifetime
{
    private readonly MsSqlContainer _dbContainer;
    private SqlServerDbContext _dbContext;
    private IAggregateRepository<MyAggregate> _repository;

    public MyRepositoryTests()
    {
        _dbContainer = new MsSqlBuilder()
            .WithPassword("a_strong_password_123!") // MS SQL requires a strong password
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        var options = new DbContextOptionsBuilder<SqlServerDbContext>()
            .UseSqlServer(_dbContainer.GetConnectionString())
            .Options;
        _dbContext = new SqlServerDbContext(options);

        await _dbContext.Database.MigrateAsync();

        _repository = new AggregateRepository<MyAggregate>(_dbContext);
    }

    public async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
    }
}
```

#### Testing a Repository

Test methods should perform a complete unit of work: create, save, load, and assert.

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
-   **Testcontainers.MsSql:** For managing the SQL Server container.
-   **FluentAssertions:** For readable assertions.
-   **Microsoft.EntityFrameworkCore.Design:** To apply migrations.
