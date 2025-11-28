# API Layer

The `API` project is the presentation layer of the StorIA application. It acts as the primary entry point for all external clients, exposing the system's functionality through a RESTful API built on **ASP.NET Core**.

## Responsibilities

This layer is responsible for all web-related concerns, ensuring that the inner layers (`Application` and `Domain`) remain independent of the web framework. Its key responsibilities include:

-   **Hosting the Application**: Contains the `Program.cs` file, which configures and launches the web host, registers services for dependency injection, and sets up the middleware pipeline.
-   **Handling HTTP Requests**: Implements API endpoints using Controllers. These controllers are lightweight and act as adaptors, translating incoming HTTP requests into CQRS commands or queries.
-   **Request/Response Handling**: Manages model binding, validation of incoming data transfer objects (DTOs), and serialization of responses back to the client.
-   **Authentication and Authorization**: Configures and enforces security policies. It handles token validation and ensures that only authenticated and authorized users can access specific endpoints.
-   **Cross-Cutting Concerns**: Implements middleware for cross-cutting concerns such as logging, error handling, rate limiting, and tenant routing.
-   **Background Workers**: Hosts background services (`IHostedService` implementations) and message consumers (e.g., MassTransit `IConsumer`) that listen for events and perform asynchronous tasks.

## Design Principles

-   **Thin Controllers**: Controllers should be minimal. Their role is to receive a request, immediately delegate the work to the `Application` layer (typically by sending a MediatR request), and return the result. They should not contain any business logic.
-   **Dependency Flow**: This project depends on the `Application` and `Infrastructure` layers to resolve dependencies and execute business logic. It is the composition root of the application.
-   **Configuration**: Manages application settings for different environments (e.g., `appsettings.Development.toml`), providing a centralized place for configuration.

By strictly isolating web-related code here, we ensure that the core application can be hosted in different environments (e.g., web, console, desktop) with minimal changes.