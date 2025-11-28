# Oracle Persistence Provider

This project provides the concrete implementation for data persistence using the **Oracle Database**. It is part of the modular persistence layer within the `Infrastructure` layer.

## Responsibilities

-   **`OracleDbContext`**: Contains the `DbContext` implementation (`OracleDbContext`) that inherits from the abstract `AppDbContext` defined in `Infrastructure.Persistence.EntityFrameworkCore`. This class is configured specifically for connecting to an Oracle database, using the `Oracle.EntityFrameworkCore` provider.
-   **EF Core Migrations**: This is the designated location for all Entity Framework Core migration files specific to the Oracle schema. The migration generation process is configured to target this project.
-   **Dependency Injection**: Includes an extension method to register the `OracleDbContext` with the application's dependency injection container.

## Configuration

This provider is activated at runtime based on the configuration settings in `appsettings.toml`. When the `DatabaseProvider` setting is set to `"Oracle"`, the main API project will register and resolve the `OracleDbContext` as the concrete implementation for the `AppDbContext`.

This modular approach allows the application to support multiple database backends, and the desired provider can be selected purely through configuration without any code changes in the core application.