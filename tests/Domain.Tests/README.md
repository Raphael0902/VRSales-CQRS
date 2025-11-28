# Testing Guide: Domain Project

This document provides conceptual guidelines for writing, running, and maintaining tests for the `Domain` project. The primary goal of these tests is to ensure the correctness and robustness of the business logic, protecting the core of the application from regressions.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [What to Test](#what-to-test)
3.  [How to Write Tests (Conceptual)](#how-to-write-tests-conceptual)
    -   [Testing Aggregates](#testing-aggregates)
    -   [Testing Value Objects](#testing-value-objects)
    -   [Testing Event Versioning](#testing-event-versioning)
4.  [Naming Conventions](#naming-conventions)

---

### Testing Philosophy

Tests in the `Domain` project must be **unit tests**. They should be fast, deterministic, and completely isolated from external concerns like databases, APIs, or any other infrastructure. The focus is on validating the behavior of the domain model in memory.

---

### What to Test

-   **Aggregates and Entities:**
    -   **State Changes:** Verify that methods executing business rules change the aggregate's state correctly.
    -   **Validations and Invariants:** Ensure that business rules and invariants are enforced. An aggregate must never be left in an invalid state.
    -   **Domain Event Emission:** Confirm that business operations raise the correct domain events.
-   **Value Objects:**
    -   **Immutability:** Ensure that value objects are immutable after creation.
    -   **Equality Logic:** Test the value-based equality comparison.
-   **Domain Events:**
    -   **Upcasting Logic:** If using event sourcing, it's critical to test the logic that upgrades an event from an old schema to a new one.

---

### How to Write Tests (Conceptual)

#### Testing Aggregates

The pattern for testing an aggregate is to invoke one of its command methods and then assert on the outcome. This involves checking two things:
1.  The internal state of the aggregate has changed as expected.
2.  The correct domain events were generated and are ready to be dispatched.

**Pseudo-code Example:**

```csharp
[Fact]
public void AGGREGATE_METHOD_Should_ChangeStateAndRaiseEvent_When_CONDITION()
{
    // Arrange: Create an instance of the aggregate in a specific state.
    var aggregate = new AggregateRoot(/* initial state */);

    // Act: Call the business method being tested.
    aggregate.PerformBusinessLogic(/* parameters */);

    // Assert:
    // 1. Check that the aggregate's properties reflect the new state.
    // e.g., aggregate.Status.Should().Be(ExpectedStatus);

    // 2. Check that the correct domain event was raised.
    // e.g., var domainEvent = aggregate.GetUncommittedChanges().Last();
    //      domainEvent.Should().BeOfType<MyExpectedEvent>();
    //      domainEvent.Property.Should().Be(expectedValue);
}
```

#### Testing Value Objects

Value object tests should focus on their construction and equality.

**Pseudo-code Example:**

```csharp
[Fact]
public void ValueObject_Equality_Should_BeTrue_ForSameValues()
{
    // Arrange
    var address1 = new Address("123 Main St");
    var address2 = new Address("123 Main St");

    // Act & Assert
    address1.Should().Be(address2);
}
```

#### Testing Event Versioning

If the system uses event sourcing with multiple versions of an event, tests should ensure the upcasting logic correctly transforms the data from an old version to a new one.

**Pseudo-code Example:**

```csharp
[Fact]
public void Upcaster_Should_ConvertV1ToV2_Correctly()
{
    // Arrange
    var v1Event = new Event_V1 { FullName = "Test User" };
    var upcaster = new EventUpcaster();

    // Act
    var v2Event = upcaster.Upcast(v1Event);

    // Assert
    v2Event.Should().BeOfType<Event_V2>();
    v2Event.FirstName.Should().Be("Test");
    v2Event.LastName.Should().Be("User");
}
```

---

### Naming Conventions

Adhere to the `MethodUnderTest_Should_ExpectedBehavior_When_Condition` pattern for clarity.
