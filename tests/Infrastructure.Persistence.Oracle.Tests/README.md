# StorIA-Lite.Infrastructure.Persistence.Oracle.Tests

This project contains extreme integration tests for the `StorIA-Lite.Infrastructure.Persistence.Oracle` project.

## Purpose

The primary goal of these tests is to ensure that the Oracle-specific persistence layer functions correctly and integrates seamlessly with the application's core components. This includes:

-   Verifying that the `OracleDbContext` can connect to and perform CRUD operations against a real Oracle database.
-   Ensuring that Entity Framework Core interceptors (e.g., for encryption) and global query filters (e.g., for multi-tenancy) behave as expected with the Oracle provider.
-   Validating transaction integrity and other provider-specific behaviors.

## Technology Stack

-   **xUnit:** The testing framework used for writing and running tests.
-   **Testcontainers:** To spin up ephemeral Oracle database instances in Docker, ensuring tests run in a clean, isolated environment.
-   **Moq:** For creating mock objects of dependencies like `IUserResolverService`.
-   **FluentAssertions:** To write more readable and expressive assertions.
-   **Bogus:** For generating realistic fake data for testing.
