# StorIA-Lite Architecture

This document provides a high-level overview of the technical architecture of StorIA-Lite. Understanding these concepts is essential for contributing effectively to the project.

## Core Principles

The architecture is designed around several key principles:
- **Separation of Concerns:** Code is organized into logical layers with distinct responsibilities.
- **Decoupling:** Components are loosely coupled, allowing them to be developed, tested, and replaced independently.
- **Domain-Driven Design (DDD):** The business logic and domain concepts are at the heart of the system.
- **Extensibility:** The system is designed to be extended with new features through a modular plugin system.

## 1. Clean Architecture

We follow the principles of **Clean Architecture**, which organizes the software into concentric layers. This ensures that the business logic (Domain) is independent of frameworks, databases, and UI.

The primary layers are:

-   **`Domain`**: Contains the core business logic, including aggregates, entities, value objects, and domain events. It has no dependencies on any other layer.
-   **`Application`**: Orchestrates the use cases of the application. It contains commands, queries, handlers, and interfaces for external services (like repositories or event buses). It depends only on the `Domain` layer.
-   **`Infrastructure`**: Provides concrete implementations for the interfaces defined in the `Application` layer. This includes database access (repositories), event bus implementations, authentication services, and metrics. It depends on the `Application` and `Domain` layers.
-   **`API` / `CLI`**: The outermost layer, responsible for presenting data to the user and accepting input. This layer includes API controllers and the command-line interface. It depends on all other layers.

Dependencies flow inwards. The `Domain` layer knows nothing about the `Application` layer, and the `Application` layer knows nothing about the `Infrastructure` or `API` layers.

## 2. CQRS and Event Sourcing (ES)

StorIA-Lite is built on a **Command Query Responsibility Segregation (CQRS)** and **Event Sourcing (ES)** pattern.

### CQRS

-   **Commands:** Represent an intent to change the state of the system (e.g., `CreateSalesOrderCommand`). They are handled by command handlers which load an aggregate, execute a method on it, and save the resulting events. Commands do not return data.
-   **Queries:** Represent a request for data. They are handled by query handlers that read from a denormalized "read model" and return DTOs. Queries never modify state.

This separation allows us to optimize the write side (commands) for transactional consistency and the read side (queries) for performance.

### Event Sourcing

Instead of storing the current state of an entity, we store a sequence of **domain events** that have occurred. An aggregate's state is rebuilt by replaying these events.

-   **Aggregates:** A cluster of domain objects that can be treated as a single unit. An aggregate has a root entity (the `AggregateRoot`) and a boundary. All changes to the state of the aggregate are initiated via the `AggregateRoot`.
-   **Domain Events:** Immutable records of something that has happened in the past (e.g., `SalesOrderCreatedEvent`).
-   **Projections:** Listen to the stream of domain events and build/update specialized **read models**. These read models are denormalized and optimized for querying. For example, a `UserReadModel` is built by listening to `UserRegisteredEvent`, `UserNameUpdatedEvent`, etc.

## 3. Plugin Architecture

To promote modularity and extensibility, StorIA-Lite uses a plugin system.

-   **`IPlugin` Interface:** The core contract for all plugins. Each plugin is a separate C#/.NET project that implements this interface.
-   **Plugin Loading:** At startup, the main application scans a `/plugins` directory for DLLs, discovers `IPlugin` implementations, and executes their `ConfigureServices` method.
-   **Functionality:** Plugins can register their own services, MediatR handlers, API controllers, and database contexts, effectively extending the core application's functionality in a decoupled manner.

## 4. Database Agnostic Strategy

The project aims to be database-agnostic.

-   **Repository Pattern:** The `Application` layer depends on repository interfaces (`IReadModelRepository<T>`, `IAggregateRepository<T>`), not concrete implementations.
-   **Provider-Specific Projects:** Concrete implementations for different database providers (e.g., SQL Server, PostgreSQL, MongoDB) are located in separate `Infrastructure.Persistence.*` projects.
-   **Dynamic Provider Selection:** The desired database provider is selected at runtime based on the application's configuration, allowing users to switch databases without changing the core application code.

## 5. Go CLI

The Command-Line Interface (CLI) is a separate application written in Go.

-   **`cobra` library:** Used for building the command structure (`storia login`, `storia deploy`, etc.).
-   **API Client:** The CLI interacts with the backend via the public REST API. It does not have direct access to the database.
-   **`pterm` library:** Used for creating rich, interactive terminal outputs.

This architecture allows for a clear separation of concerns, high testability, and the flexibility to evolve and scale over time. Please refer to the source code and other documentation files for more detailed information.