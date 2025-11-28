# Application Layer

The `Application` layer is the core of the API's business logic. It orchestrates the flow of data and commands, acting as a direct consumer of the `Domain` layer's entities and logic. This layer defines the use cases of the system and is completely isolated from any UI or infrastructure-specific concerns.

## Responsibilities

The primary responsibility of this layer is to execute the application's business rules. It is designed to be independent of the presentation layer and the data access layer, making it highly portable and testable.

-   **Implementing Use Cases**: Contains the logic for the application's features, organized by functional area.
-   **CQRS Pattern**: Strictly follows the **Command Query Responsibility Segregation (CQRS)** pattern.
    -   **Commands**: Encapsulate intent to change the state of the system (e.g., `CreateTenantCommand`). They are handled by command handlers that interact with the domain models.
    -   **Queries**: Encapsulate requests for data. They are handled by query handlers that typically bypass domain entities and read directly from a data source to build a response model, optimizing for read performance.
-   **Defining Abstractions**: Defines the interfaces for all external services the application needs to function. These are often called "ports" in hexagonal architecture. Examples include:
    -   `IUnitOfWork` and `IRepository<T>` for data persistence.
    -   `IMessageBroker` for asynchronous messaging.
    -   `ICacheService` for caching.
    -   `IKeyManagementService` for cryptographic operations.
-   **Cross-Cutting Concerns**: Implements cross-cutting logic using **MediatR pipeline behaviors**. This is where concerns like validation, logging, performance monitoring, and authorization are handled in a clean, reusable way before a command or query handler is executed.
-   **Data Transfer Objects (DTOs)**: Defines the DTOs used for requests and responses, providing a clear contract for the API layer.
-   **Custom Exceptions**: Defines custom, application-specific exceptions (e.g., `NotFoundException`, `BadRequestException`) to provide meaningful error information to the presentation layer.

## Design Principles

-   **Dependency Rule**: This layer depends only on the `Domain` layer. It has no dependencies on the `API`, `Infrastructure`, or any other outer layer. This ensures that changes in external technologies (like a database or web framework) do not impact the core application logic.
-   **Technology Agnostic**: The code in this layer is plain C#. It does not depend on any specific database technology, ORM, or web framework. This makes it easy to test in isolation.
-   **Orchestration, Not Implementation**: The `Application` layer orchestrates the domain models and calls interfaces to perform external operations. The concrete implementations of these interfaces reside in the `Infrastructure` layer, respecting the principle of Dependency Inversion.