# Testing Guide: Elasticsearch Integration

This document provides conceptual guidelines for writing integration tests for the `Infrastructure.Search.Elasticsearch` project. The goal is to verify that the Elasticsearch repositories can correctly connect to, index documents in, and retrieve data from an Elasticsearch cluster.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [What to Test](#what-to-test)
3.  [How to Write Tests (Conceptual)](#how-to-write-tests-conceptual)
    -   [Setting up the Test Cluster](#setting-up-the-test-cluster)
    -   [Testing a Repository](#testing-a-repository)
4.  [Prerequisites](#prerequisites)
5.  [Key Tools](#key-tools)

---

### Testing Philosophy

Tests for the Elasticsearch integration are **database integration tests**. They are designed to confirm that our repository logic works correctly with a real Elasticsearch instance. This ensures our indexing and querying logic is valid.

The key objectives are:
-   **Correctness of Repository Logic:** Ensure `AddOrUpdateAsync` and `SearchAsync` methods work as expected.
-   **Connectivity:** Verify that the application can connect to Elasticsearch.
-   **Indexing and Searching:** Confirm that documents are indexed correctly and can be retrieved.

Each test class runs against its own ephemeral, single-node Elasticsearch cluster managed by a Docker container.

---

### What to Test

-   **Repository Operations:** Verify the core methods for adding, updating, and searching for documents.
-   **Query Correctness:** Ensure that search queries return the expected results for a given term.
-   **Serialization:** Implicitly test that domain objects are correctly serialized into JSON documents for indexing.

---

### How to Write Tests (Conceptual)

#### Setting up the Test Cluster

A test class should manage the lifecycle of an ephemeral Elasticsearch instance using `Testcontainers`.

**Pseudo-code Example: Test Class Setup**

```csharp
public class MyElasticsearchRepositoryTests : IAsyncLifetime
{
    private readonly ElasticsearchContainer _esContainer;
    private ElasticClient _client;
    private ElasticsearchSearchRepository<MyDocument> _repository;

    public MyElasticsearchRepositoryTests()
    {
        _esContainer = new ElasticsearchBuilder().Build();
    }

    public async Task InitializeAsync()
    {
        await _esContainer.StartAsync();

        var settings = new ConnectionSettings(new Uri(_esContainer.GetConnectionString()))
            .DefaultIndex("my-documents");
        _client = new ElasticClient(settings);

        _repository = new ElasticsearchSearchRepository<MyDocument>(_client);
    }

    public async Task DisposeAsync()
    {
        await _esContainer.StopAsync();
    }
}
```

#### Testing a Repository

Test methods should perform a complete workflow of adding a document and then searching for it. Remember that Elasticsearch indexing is "near real-time," so a small delay may be needed in tests to ensure the document is searchable.

**Pseudo-code Example:**

```csharp
[Fact]
public async Task AddAndSearch_Should_IndexAndRetrieveDocument()
{
    // ARRANGE: Create a document to be indexed.
    var document = new MyDocument { Id = "1", Content = "Some test data" };

    // ACT
    // 1. Use the repository to index the document.
    await _repository.AddOrUpdateAsync(document);

    // 2. Wait a moment for indexing to complete.
    await Task.Delay(1000);

    // 3. Use the repository to search for the document.
    var results = await _repository.SearchAsync("test data");

    // ASSERT: Verify that the correct document was returned.
    results.Should().HaveCount(1);
    results.First().Id.Should().Be("1");
}
```

---

### Prerequisites

-   **Docker:** A running Docker environment is required.

### Key Tools

-   **xUnit:** Testing framework.
-   **Testcontainers.Elasticsearch:** For managing the Elasticsearch container.
-   **NEST:** The official .NET client for Elasticsearch.
-   **FluentAssertions:** For readable assertions.
