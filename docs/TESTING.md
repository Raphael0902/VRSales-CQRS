# Testing Strategy

This document outlines the testing strategy for StorIA-Lite. We believe that a comprehensive and automated testing suite is crucial for maintaining code quality, preventing regressions, and enabling confident refactoring.

All contributors are expected to write and update tests for their code changes.

## Testing Philosophy

-   **Test Pyramid:** We adhere to the testing pyramid model, emphasizing a large base of fast unit tests, a smaller set of integration tests, and a minimal number of end-to-end tests.
-   **Automation:** All tests are automated and run in our CI pipeline on every push and pull request.
-   **Clarity:** Tests should be easy to read and understand. They serve as living documentation for the system's behavior.

## Types of Tests

### 1. Unit Tests

-   **Purpose:** To test individual components (units) in isolation. This includes domain entity logic, value objects, command handlers, and query handlers.
-   **Scope:** Dependencies like databases, file systems, and external APIs are mocked or stubbed out.
-   **Location:** In `.Tests.Unit` projects (e.g., `Application.Tests.Unit`).
-   **Frameworks:** We use **xUnit** as the testing framework and **Moq** for creating mock objects.

### 2. Integration Tests

-   **Purpose:** To test how different parts of the application work together. This primarily focuses on testing the API endpoints and the full request pipeline, including database interaction.
-   **Scope:** These tests make real HTTP requests to an in-memory version of the application. They use a real database provider (either an in-memory database like EF Core's InMemory provider or a test container) to verify data persistence and query logic.
-   **Location:** In `.Tests.Integration` projects (e.g., `Api.Tests.Integration`).
-   **Frameworks:** We use **xUnit** along with `Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory` to host the application in memory.

### 3. CLI Tests

-   **Purpose:** To test the functionality of the Go-based Command-Line Interface (CLI).
-   **Scope:** These tests execute the CLI commands and assert on their output and exit codes. They may involve mocking the API client to avoid making real network calls.
-   **Location:** In the `cli` directory, alongside the code they are testing (`*_test.go`).
-   **Frameworks:** We use Go's built-in `testing` package.

## How to Run Tests

### Running .NET Tests (API)

You can run all .NET tests (both unit and integration) from the root of the `src` directory.

```bash
cd src
dotnet test
```

To run tests for a specific project:
```bash
dotnet test ./StorIA-Lite.Application.Tests.Unit/
```

### Running Go Tests (CLI)

You can run all Go tests from the root of the `cli` directory.

```bash
cd cli
go test ./...
```

## Contribution Guidelines

-   **New Features:** Any new feature must be accompanied by relevant unit and/or integration tests.
-   **Bug Fixes:** Any bug fix should include a test that reproduces the bug and verifies that the fix is effective. This prevents regressions.
-   **Pull Requests:** All tests must pass in the CI pipeline before a pull request can be merged. Ensure you run the tests locally before pushing your changes.

By following these guidelines, we can ensure that StorIA-Lite remains a stable and reliable platform.