# Infrastructure Layer

The `Infrastructure` layer is where the application interacts with the outside world. It provides the concrete, technology-specific implementations for the abstractions (interfaces) defined in the `Application` layer. This is the outermost layer of the Clean Architecture, responsible for all I/O and external service communication.

## Responsibilities

This layer's primary role is to act as the "glue" between the core application and external technologies. It handles the details of how data is stored, how messages are sent, and how other services are invoked.

-   **Data Persistence**: Provides concrete repository implementations. This is where Entity Framework Core `DbContexts` and repository classes that implement the `IRepository<T>` interfaces from the `Application` layer are located. The modular structure allows for separate projects for each database provider (e.g., `Infrastructure.Persistence.SqlServer`, `Infrastructure.Persistence.PostgreSql`).
-   **Message Brokering**: Implements the `IMessageBroker` interface, typically using a library like **MassTransit** to connect to a message queue system like RabbitMQ.
-   **Search Services**: Provides implementations for search abstractions like `ISearchRepository<T>`, often using clients like **NEST** for Elasticsearch.
-   **Scripting Engines**: Contains the concrete implementations for the `IScriptingEngine` interface, integrating languages like JavaScript (via Jint) and Python (via IronPython).
-   **Identity and Security**: Implements user authentication and authorization services, interacting with identity providers or managing user stores.
-   **External Service Integration**: Contains clients and services for interacting with any other third-party APIs (e.g., payment gateways, email services, cloud storage).
-   **Caching**: Implements the `ICacheService` interface, connecting to caching backends like Redis or using in-memory caches.

## Design Principles

-   **Dependency Inversion**: This layer depends on the `Application` layer for its interfaces, adhering to the Dependency Inversion Principle. The flow of control is from the inner layers outwards, but the flow of dependencies is from the outer layers inwards. This decoupling is the key to the architecture's flexibility.
-   **High Modularity**: The `Infrastructure` layer is intentionally broken down into many small, focused projects (e.g., `Infrastructure.Persistence.MySql`, `Infrastructure.Search.Elasticsearch`). This design allows different implementations to be swapped in and out with minimal effort, usually by just changing the service registration in the `API` project's `Program.cs`. This makes it easy to support multiple databases or switch from one cloud provider to another.
-   **Technology-Specific Code**: This is the designated place for all technology-specific code and dependencies. NuGet packages for databases, message queues, and other external services are confined to this layer, preventing them from leaking into the core application logic.