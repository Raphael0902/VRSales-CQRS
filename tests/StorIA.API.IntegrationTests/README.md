# Testing Guide: Full API Integration Tests

This document provides conceptual guidelines for writing **full, end-to-end integration tests** for the API. Unlike the API-layer tests, these tests verify the entire application stack, from the HTTP request down to a real database, ensuring all layers work together correctly.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [What to Test](#what-to-test)
3.  [How to Write Tests (Conceptual)](#how-to-write-tests-conceptual)
    -   [Setting up the Test Host with a Test Database](#setting-up-the-test-host-with-a-test-database)
    -   [Testing an End-to-End Workflow](#testing-an-end-to-end-workflow)
4.  [Prerequisites](#prerequisites)
5.  [Key Tools](#key-tools)

---

### Testing Philosophy

Full integration tests provide the highest level of confidence in the application's correctness. They treat the entire application as a black box, interacting with it only through its public API endpoints.

The key principles are:
-   **End-to-End Verification:** A single test should cover a complete user story (e.g., create a resource, then retrieve it) to prove that the API, application logic, and database persistence are all working in concert.
-   **Complete Isolation:** Each test run (or test class) must execute against an isolated, ephemeral database instance. This is critical for ensuring tests are repeatable and can be run in parallel without data conflicts.
-   **No Mocks:** In these tests, **nothing is mocked**. All services, including the database, should be the real implementations used in production.

---

### What to Test

-   **CRUD Lifecycles:** Test the full Create, Read, Update, and Delete workflow for key application resources.
-   **Complex Business Workflows:** Test scenarios that involve multiple API calls and result in specific state changes in the database.
-   **Data Integrity:** Verify that database constraints, transactions, and data mappings are all functioning correctly.

---

### How to Write Tests (Conceptual)

#### Setting up the Test Host with a Test Database

This requires a `WebApplicationFactory` that is customized to manage the lifecycle of a test database, typically in a Docker container using a library like `Testcontainers`.

**Pseudo-code Example: Integration Test Factory**

```csharp
public class MyIntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // 1. Define the database container.
    private readonly MyDbContainer _dbContainer = new MyDbBuilder().Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // 2. Remove the production DbContext configuration.
            services.RemoveAll(typeof(DbContextOptions<AppDbContext>));

            // 3. Add a new DbContext that points to the test container's connection string.
            services.AddDbContext<AppDbContext>(options =>
                options.UseMyDb(_dbContainer.GetConnectionString())
            );

            // 4. (Optional) Set up a test authentication scheme.
        });
    }

    // 5. Use IAsyncLifetime to start and stop the container for each test class.
    public async Task InitializeAsync() => await _dbContainer.StartAsync();
    public new async Task DisposeAsync() => await _dbContainer.StopAsync();
}
```

#### Testing an End-to-End Workflow

The test itself sends a series of HTTP requests and asserts on the final outcome, confirming that the initial action was correctly persisted.

**Pseudo-code Example:**

```csharp
public class MyFeatureIntegrationTests : IClassFixture<MyIntegrationTestFactory>
{
    private readonly HttpClient _client;

    public MyFeatureIntegrationTests(MyIntegrationTestFactory factory)
    {
        _client = factory.CreateClient();
        // Here you might need to run migrations against the test DB.
        // var scope = factory.Services.CreateScope();
        // var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        // dbContext.Database.Migrate();
    }

    [Fact]
    public async Task CreateAndGet_Should_PersistAndRetrieveResource()
    {
        // ARRANGE (Part 1): Define the resource to be created.
        var createRequest = new { Name = "Test Resource" };

        // ACT (Part 1): Send a POST request to create the resource.
        var createResponse = await _client.PostAsJsonAsync("/api/v1/my-resource", createRequest);
        createResponse.EnsureSuccessStatusCode();
        var createdDto = await createResponse.Content.ReadFromJsonAsync<MyDto>();

        // ACT (Part 2): Send a GET request to retrieve the same resource by its new ID.
        var getResponse = await _client.GetAsync($"/api/v1/my-resource/{createdDto.Id}");

        // ASSERT: Verify the GET request was successful and the data matches.
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetchedDto = await getResponse.Content.ReadFromJsonAsync<MyDto>();
        fetchedDto.Name.Should().Be("Test Resource");
    }
}
```
---

### Prerequisites

-   **Docker:** A running Docker environment is required on the machine executing the tests to host the ephemeral database.

### Key Tools

-   **xUnit:** Testing framework.
-   **Microsoft.AspNetCore.Mvc.Testing:** For the `WebApplicationFactory`.
-   **Testcontainers:** To manage the lifecycle of the database container.
-   **FluentAssertions:** For readable assertions.
