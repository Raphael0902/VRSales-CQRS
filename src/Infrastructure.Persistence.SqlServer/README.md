# SQL Server Persistence Provider

This project provides the concrete implementation for data persistence using **Microsoft SQL Server**. It is part of the modular persistence layer within the `Infrastructure` layer.

## Responsibilities

-   **`SqlServerDbContext`**: Contains the `DbContext` implementation (`SqlServerDbContext`) that inherits from the abstract `AppDbContext` defined in `Infrastructure.Persistence.EntityFrameworkCore`. This class is configured specifically for connecting to a SQL Server database, using the `Microsoft.EntityFrameworkCore.SqlServer` provider.
-   **EF Core Migrations**: This is the designated location for all Entity Framework Core migration files specific to the SQL Server schema. The migration generation process is configured to target this project.
-   **Dependency Injection**: Includes an extension method to register the `SqlServerDbContext` with the application's dependency injection container.

## Configuration

This provider is activated at runtime based on the configuration settings in `appsettings.toml`. When the `DatabaseProvider` setting is set to `"SqlServer"`, the main API project will register and resolve the `SqlServerDbContext` as the concrete implementation for the `AppDbContext`.

This modular approach allows the application to support multiple database backends, and the desired provider can be selected purely through configuration without any code changes in the core application.