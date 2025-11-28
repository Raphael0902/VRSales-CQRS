# Testing Guide: Jint (JavaScript) Scripting Engine

This document provides conceptual guidelines for writing tests for the `Infrastructure.Scripting.Jint` project. The goal is to verify the correctness, security, and interoperability of the Jint-based JavaScript scripting engine.

## Table of Contents

1.  [Testing Philosophy](#testing-philosophy)
2.  [What to Test](#what-to-test)
3.  [How to Write Tests (Conceptual)](#how-to-write-tests-conceptual)
    -   [Testing Basic Execution](#testing-basic-execution)
    -   [Testing .NET Interoperability](#testing-net-interoperability)
    -   [Testing Sandboxing Security](#testing-sandboxing-security)
    -   [Testing Error Handling](#testing-error-handling)

---

### Testing Philosophy

Tests for the scripting engine are **unit tests** that focus on the behavior of the `JintScriptingEngine`. Each test should be small, fast, and isolated, validating a specific piece of functionality.

The key objectives are to ensure the engine can:
-   **Execute Scripts Correctly:** Evaluate JavaScript code and return the expected result.
-   **Interoperate with .NET:** Securely call .NET methods and access objects injected into the script's context.
-   **Enforce Security Boundaries:** Prevent scripts from accessing unauthorized parts of the .NET framework (sandboxing).
-   **Handle Errors Gracefully:** Report errors from the script back to the host.

---

### What to Test

-   **Script Execution:** Test basic expressions, loops, functions, and logic.
-   **.NET Interoperability:** Verify that scripts can call injected .NET functions and that data is correctly marshalled between environments.
-   **Sandboxing:** Write tests that explicitly try to perform malicious actions (e.g., accessing the file system) and assert that these attempts are blocked.
-   **Error Handling:** Test for syntax and runtime errors and ensure the engine reports them clearly.
-   **Performance and Resource Constraints:** Test for memory limits and execution timeouts.

---

### How to Write Tests (Conceptual)

#### Testing Basic Execution

Provide a simple script and assert on the return value.

**Pseudo-code Example:**
```csharp
[Fact]
public void Execute_Should_ReturnCorrectValue_ForSimpleExpression()
{
    // Arrange
    var engine = new JintScriptingEngine();
    var script = "return 10 + 5;";

    // Act
    var result = engine.Execute(script, new ExpandoObject());

    // Assert
    result.Should().Be(15);
}
```

#### Testing .NET Interoperability

Inject .NET objects or functions into the script's context and verify that the script can interact with them.

**Pseudo-code Example:**
```csharp
[Fact]
public void Execute_Should_AllowCallingInjectedDotNetFunctions()
{
    // Arrange
    var engine = new JintScriptingEngine();
    var script = "return host.toUpperCase('hello');";
    dynamic context = new ExpandoObject();
    context.host = new { toUpperCase = (Func<string, string>)(s => s.ToUpper()) };

    // Act
    var result = engine.Execute(script, context);

    // Assert
    result.Should().Be("HELLO");
}
```

#### Testing Sandboxing Security

Attempt to perform a dangerous action from within a script and assert that the engine throws an exception.

**Pseudo-code Example:**
```csharp
[Fact]
public void Execute_Should_ThrowException_When_AccessingDisallowedTypes()
{
    // Arrange
    var engine = new JintScriptingEngine();
    var script = "return System.IO.File.ReadAllText('somefile.txt');";

    // Act
    Action act = () => engine.Execute(script, new ExpandoObject());

    // Assert
    act.Should().Throw<Exception>().WithMessage("*System is not defined*");
}
```

#### Testing Error Handling

Verify that exceptions thrown within the script are propagated to the .NET host.

**Pseudo-code Example:**
```csharp
[Fact]
public void Execute_Should_ReportScriptRuntimeError()
{
    // Arrange
    var engine = new JintScriptingEngine();
    var script = "throw new Error('test error');";

    // Act
    Action act = () => engine.Execute(script, new ExpandoObject());

    // Assert
    act.Should().Throw<Exception>().WithMessage("*test error*");
}
```
