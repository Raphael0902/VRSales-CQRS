# Testing Guide: Infrastructure.Persistence.EntityFrameworkCore Project

This document provides guidelines for writing, running, and maintaining tests for the `Infrastructure.Persistence.EntityFrameworkCore` project. The primary goal of these tests is to ensure the project's logic is correct, robust, and performs as expected.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [How to Write Tests](#how-to-write-tests)
3.  [How to Run Tests](#how-to-run-tests)
4.  [What to Test](#what-to-test)
5.  [Naming Conventions](#naming-conventions)

---

### Testing Philosophy

Tests for the `Infrastructure.Persistence.EntityFrameworkCore` project should be primarily **unit tests**. They should focus on small, isolated units of code to verify their correctness. Dependencies should be mocked or stubbed to ensure that tests are fast, reliable, and independent of external factors.

---

### How to Write Tests

Use a test framework like **xUnit**. Follow the **Arrange-Act-Assert (AAA)** pattern to structure your tests clearly.

-   **Arrange:** Set up the test conditions, including creating the class under test and any necessary mocks.
-   **Act:** Execute the method or function being tested.
--   **Assert:** Verify that the outcome matches the expectation.

---

### How to Run Tests

Navigate to the root of the repository and run:

```bash
dotnet test
```

---

### What to Test

-   **Business Logic:** Verify all business rules and logic, including edge cases.
-   **Method Outcomes:** Ensure methods return the correct values or throw the expected exceptions.
-   **State Changes:** If a method modifies the state of an object, verify that the state is updated correctly.

---

### Naming Conventions

Follow the `MethodName_Should_ExpectedBehavior_When_StateUnderTest` convention.

**Example:**
-   `CalculatePrice_Should_ReturnCorrectPrice_When_DiscountIsApplied`
-   `ProcessOrder_Should_ThrowException_When_OrderIsInvalid`
