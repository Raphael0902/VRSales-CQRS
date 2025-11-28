# Elasticsearch Search Provider

This project provides the concrete implementation for the application's search functionality using **Elasticsearch**. It was created as a dedicated project to isolate the dependencies on the Elasticsearch .NET client (NEST), preventing them from leaking into other parts of the infrastructure.

## Responsibilities

-   **`ElasticsearchSearchRepository<T>`**: Implements the generic `ISearchRepository<T>` interface defined in the `Application` layer. This class handles the core operations of indexing, deleting, and searching for documents in Elasticsearch.
-   **Elasticsearch Client Configuration**: Contains the logic for creating and configuring the `IElasticClient` (the NEST client). This includes setting up the connection to the Elasticsearch cluster and defining default conventions, such as index name formatting.
-   **Index Mappings**: A key responsibility is configuring the mappings for specific document types. For example, it maps the `EnrichedAuditEvent` type to a specific index named `storia-audit-log`, ensuring that audit events are stored and indexed correctly for querying via the Audit Trail API.
-   **Dependency Injection**: Logic to register the `IElasticClient` and the `ElasticsearchSearchRepository<T>` with the application's dependency injection container.

## Configuration

This provider is activated at runtime based on the `Modules:SearchProvider` setting in `appsettings.toml`. When this is set to `"Elasticsearch"`, the main API project will register and use this implementation. If the provider is not configured, the application gracefully falls back to a `NoOpSearchRepository` to ensure it can run without a search backend.
