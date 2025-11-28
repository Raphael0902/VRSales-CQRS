# Testing Guide: Application Project

This document provides conceptual guidelines for writing and maintaining tests for the `Application` project. The goal is to ensure that the application's use cases (CQRS handlers) are correct, well-orchestrated, and isolated from infrastructure concerns.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [What to Test](#what-to-test)
3.  [How to Write Tests (Conceptual)](#how-to-write-tests-conceptual)
    -   [Testing Command Handlers](#testing-command-handlers)
    -   [Testing Query Handlers](#testing-query-handlers)
    -   [Testing Validators](#testing-validators)
4.  [Key Tools](#key-tools)

---

### Testing Philosophy

Tests for the `Application` project should be **behavior-focused unit tests**. The primary goal is to verify the logic within a CQRS handler. These tests must be completely isolated from external dependencies (like databases or APIs) by using **mocks**.

A handler test treats the domain layer as a "black box" (it calls its methods but doesn't test its internal logic) and the infrastructure layer as a set of interfaces to be mocked.

---

### What to Test

-   **Command Handlers:** Verify that the handler correctly loads the required aggregate, calls the appropriate domain logic method, and uses the repository interface to save the result.
-   **Query Handlers:** Ensure the handler calls the correct query method on a repository or read-model interface and maps the result to the specified DTO.
-   **Validators:** Test all business rules defined in the FluentValidation classes for commands and queries, checking both valid and invalid scenarios.
-   **Sagas/Process Managers:** Verify the orchestration logic, ensuring that the correct commands are dispatched in response to incoming events.

---

### How to Write Tests (Conceptual)

#### Testing Command Handlers

The test should verify that the handler correctly orchestrates the interaction between the domain and the infrastructure.

**Pseudo-code Example:**

```csharp
[Fact]
public void CommandHandler_Should_CallDomainAndSaveChanges_When_CommandIsValid()
{
    // Arrange
    // 1. Create mocks for all dependencies (e.g., IUnitOfWork, IAggregateRepository).
    var mockRepository = new Mock<IAggregateRepository<MyAggregate>>();
    var handler = new MyCommandHandler(mockRepository.Object);

    // 2. Set up the repository mock to return a domain aggregate.
    var aggregate = new MyAggregate();
    mockRepository.Setup(r => r.LoadAsync(It.IsAny<Guid>())).ReturnsAsync(aggregate);

    // 3. Create the command.
    var command = new MyCommand(/* ... */);

    // Act
    // 4. Execute the handler.
    var result = await handler.Handle(command, CancellationToken.None);

    // Assert
    // 5. Verify that the repository's SaveAsync method was called. This confirms the unit of work was completed.
    mockRepository.Verify(r => r.SaveAsync(It.Is<MyAggregate>(a => a.Id == aggregate.Id)), Times.Once);

    // 6. Assert the result is as expected.
    result.Should().Be(expectedValue);
}
```

#### Testing Query Handlers

Query handler tests focus on ensuring the correct data retrieval and mapping logic is executed.

**Pseudo-code Example:**

```csharp
[Fact]
public void QueryHandler_Should_ReturnDto_When_DataExists()
{
    // Arrange
    // 1. Mock the read repository or query service.
    var mockQueryRepository = new Mock<IMyQueryRepository>();
    var handler = new MyQueryHandler(mockQueryRepository.Object);

    // 2. Set up the mock to return some data.
    var data = new MyDataModel { Name = "Test" };
    mockQueryRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync(data);

    // 3. Create the query.
    var query = new MyQuery(/* ... */);

    // Act
    var result = await handler.Handle(query, CancellationToken.None);

    // Assert
    // 4. Verify that the result is correctly mapped to a DTO.
    result.Should().BeOfType<MyDto>();
    result.Name.Should().Be("Test");
}
```

#### Testing Validators

Validator tests should have separate cases for valid and invalid data to ensure all rules are checked.

**Pseudo-code Example:**
```csharp
[Fact]
public void MyCommandValidator_Should_HaveError_When_NameIsEmpty()
{
    // Arrange
    var validator = new MyCommandValidator();
    var command = new MyCommand { Name = "" };

    // Act
    var result = validator.TestValidate(command);

    // Assert
    result.ShouldHaveValidationErrorFor(c => c.Name);
}
```

---

### Key Tools

-   **xUnit:** Testing framework.
-   **Moq:** For creating mock objects of dependencies.
-   **FluentAssertions:** For readable and expressive assertions.
-   **FluentValidation.TestHelper:** For easily testing validator rules.
