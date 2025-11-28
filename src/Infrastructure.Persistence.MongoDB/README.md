# MongoDB Persistence Provider

This project provides the concrete implementation for data persistence using **MongoDB** as the database. Unlike the relational database providers, this project uses the official MongoDB .NET Driver directly and is not based on Entity Framework Core.

## Responsibilities

-   **`MongoContext`**: Implements a context class responsible for managing the connection to the MongoDB server and providing access to the various `IMongoCollection<T>` instances for each document type.
-   **Repository Implementations**: Contains MongoDB-specific implementations of the `IRepository<T>` and `IUnitOfWork` interfaces defined in the `Application` layer. The `MongoUnitOfWork` in this project is a placeholder and throws `NotSupportedException`, indicating that a full implementation is pending.
-   **Document Mappings**: Defines the BSON class maps for the domain entities, controlling how they are serialized and stored as documents in MongoDB.
-   **Dependency Injection**: Includes an extension method to register the `MongoContext` and the repository implementations with the application's dependency injection container.

## Configuration

This provider is activated at runtime based on the configuration settings in `appsettings.toml`. When the `DatabaseProvider` setting is set to `"MongoDb"`, the main API project will register and resolve the MongoDB-specific persistence services.

This project demonstrates the flexibility of the persistence layer, allowing the application to switch from a relational (SQL) to a NoSQL database backend through configuration.