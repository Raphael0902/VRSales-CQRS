# StorIA API

This directory contains the source code for the StorIA core API, a powerful, enterprise-grade platform built with .NET. The project is designed following the principles of **Clean Architecture**, ensuring a clear separation of concerns, maintainability, and testability. It serves as the backbone for a full Event Sourcing/CQRS platform, intended to be a robust alternative to systems like SAP or Protheus.

## Architecture Overview

The solution is structured into distinct layers, each with a specific responsibility. This modular design promotes loose coupling and allows different parts of the system to evolve independently.

### Core Layers

-   **`Domain`**: The heart of the application. It contains the enterprise business logic, including domain entities, aggregates, value objects, and domain events. This layer is completely independent of any external framework or technology.
-   **`Application`**: This layer orchestrates the domain logic. It contains application-specific business rules, CQRS (Command Query Responsibility Segregation) commands and queries, and interfaces for external services (`IRepository`, `IMessageBroker`, etc.). It acts as a mediator between the `Domain` and the `Infrastructure` layers.
-   **`Infrastructure`**: Provides the concrete implementations for the interfaces defined in the `Application` layer. This is where all external concerns are handled, such as database access (using Entity Framework Core), message brokers (RabbitMQ/MassTransit), search providers (Elasticsearch), scripting engines, and other third-party services. The modular design allows for multiple implementations of a given service, which can be swapped out via configuration.
-   **`API`**: The entry point to the application. This layer exposes the application's functionality via a RESTful API using ASP.NET Core. It is responsible for handling HTTP requests, authentication, authorization, and routing them to the appropriate handlers in the `Application` layer.

### Modularity and Extensibility

The architecture is highly modular, particularly within the `Infrastructure` layer. This is exemplified by:

-   **Multiple Database Providers**: Persistence is abstracted, with dedicated projects for different database backends (e.g., `Infrastructure.Persistence.SqlServer`, `Infrastructure.Persistence.PostgreSql`).
-   **Pluggable Scripting Engines**: The platform supports server-side scripting with a core abstraction (`Infrastructure.Scripting.Core`) and multiple language implementations (e.g., Jint for JavaScript, IronPython for Python).
-   **Connector Marketplace**: The system features a dynamic plugin architecture for a "Marketplace of Connectors," allowing for runtime extension of its capabilities.

This structure ensures that the core business logic in the `Domain` and `Application` layers remains pure and uncontaminated by implementation details, making the system resilient to changes in technology and external services.