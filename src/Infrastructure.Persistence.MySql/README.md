# MySQL Persistence Provider

This project provides the concrete implementation for data persistence using the **MySQL** database. It is part of the modular persistence layer within the `Infrastructure` layer.

## Responsibilities

-   **`MySqlDbContext`**: Contains the `DbContext` implementation (`MySqlDbContext`) that inherits from the abstract `AppDbContext` defined in `Infrastructure.Persistence.EntityFrameworkCore`. This class is configured specifically for connecting to a MySQL database, using the `Pomelo.EntityFrameworkCore.MySql` provider.
-   **EF Core Migrations**: This is the designated location for all Entity Framework Core migration files specific to the MySQL schema. The migration generation process is configured to target this project.
-   **Dependency Injection**: Includes an extension method to register the `MySqlDbContext` with the application's dependency injection container.

## Configuration

This provider is activated at runtime based on the configuration settings in `appsettings.toml`. When the `DatabaseProvider` setting is set to `"MySql"`, the main API project will register and resolve the `MySqlDbContext` as the concrete implementation for the `AppDbContext`.

This modular approach allows the application to support multiple database backends, and the desired provider can be selected purely through configuration without any code changes in the core application.