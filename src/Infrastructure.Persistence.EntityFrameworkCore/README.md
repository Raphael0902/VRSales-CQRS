# Entity Framework Core Persistence

This project serves as the central foundation for all Entity Framework Core (EF Core) based persistence implementations. It contains the common components and abstractions that are shared across the different database provider projects.

## Responsibilities

-   **Abstract `AppDbContext`**: Defines the abstract `AppDbContext` class. This class is the primary `DbContext` for the application, containing all the `DbSet` properties for the domain entities and the core model configurations (e.g., query filters for multi-tenancy). All provider-specific `DbContext` classes (like `SqlServerDbContext` or `PostgreSqlDbContext`) must inherit from this class.
-   **Generic Repository Implementation**: Provides the concrete implementation of the generic `Repository<T>` base class, which fulfills the `IRepository<T>` interface contract defined in the `Application` layer. This class contains the baseline CRUD (Create, Read, Update, Delete) functionality.
-   **Unit of Work Implementation**: Contains the EF Core implementation of the `IUnitOfWork` interface. It orchestrates the `AppDbContext` to manage transactions and save changes.
-   **EF Core Interceptors**: Implements and registers EF Core interceptors for handling cross-cutting concerns at the database level. A key example is the `EncryptableEntityInterceptor`, which automatically handles the encryption and decryption of entity properties marked with the `[Encryptable]` attribute.
-   **Entity Configurations**: Contains the EF Core `IEntityTypeConfiguration<T>` classes that define the database schema, relationships, and mappings for the domain entities.

This project provides the core ORM logic, while the provider-specific projects handle the database-level implementation details.