# Testing Guide: IronPython (Python) Scripting Engine

This document provides conceptual guidelines for writing tests for the `Infrastructure.Scripting.IronPython` project. The goal is to verify the correctness, security, and interoperability of the IronPython-based Python scripting engine.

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

Tests for the scripting engine are **unit tests** focused on the behavior of the `IronPythonScriptingEngine`. They must be fast, isolated, and validate specific features of the engine.

The key objectives are to ensure the engine can:
-   **Execute Scripts Correctly:** Evaluate Python code and return the expected result.
-   **Interoperate with .NET:** Securely call .NET methods from Python.
-   **Enforce Security Boundaries:** Prevent scripts from accessing unauthorized Python modules or .NET assemblies.
-   **Handle Errors Gracefully:** Report script errors back to the host application.

---

### What to Test

-   **Script Execution:** Test basic Python syntax, logic, and expressions.
-   **.NET Interoperability:** Verify that scripts can call .NET functions injected into the script's scope.
-   **Sandboxing:** Write tests that attempt to import sensitive modules (e.g., `os`, `sys`) and assert that the sandbox blocks them.
-   **Error Handling:** Ensure that Python exceptions are correctly caught and propagated to the .NET host.

---

### How to Write Tests (Conceptual)

#### Testing Basic Execution

Provide a simple script and assert on the `result` variable, which is the convention for returning a value from the script.

**Pseudo-code Example:**
```csharp
[Fact]
public void Execute_Should_ReturnCorrectValue_ForSimpleExpression()
{
    // Arrange
    var engine = new IronPythonScriptingEngine();
    var script = "result = 100 - 58";

    // Act
    var result = engine.Execute(script, new ExpandoObject());

    // Assert
    result.Should().Be(42);
}
```

#### Testing .NET Interoperability

Inject a .NET object into the script's scope and call its methods from Python.

**Pseudo-code Example:**
```csharp
[Fact]
public void Execute_Should_AllowCallingInjectedDotNetFunctions()
{
    // Arrange
    var engine = new IronPythonScriptingEngine();
    var script = "result = host.to_upper('hello from python')";
    dynamic context = new ExpandoObject();
    context.host = new { to_upper = (Func<string, string>)(s => s.ToUpper()) };

    // Act
    var result = engine.Execute(script, context);

    // Assert
    result.Should().Be("HELLO FROM PYTHON");
}
```

#### Testing Sandboxing Security

Attempt to perform a dangerous action, like importing the `os` module, and assert that the engine throws an exception.

**Pseudo-code Example:**
```csharp
[Fact]
public void Execute_Should_ThrowException_When_ImportingDisallowedModule()
{
    // Arrange
    var engine = new IronPythonScriptingEngine();
    var script = "import os";

    // Act
    Action act = () => engine.Execute(script, new ExpandoObject());

    // Assert
    act.Should().Throw<Exception>().WithMessage("*not allowed to import module*");
}
```

#### Testing Error Handling

Raise an exception from within the Python script and verify that it is caught correctly on the .NET side.

**Pseudo-code Example:**
```csharp
[Fact]
public void Execute_Should_ReportScriptRuntimeError()
{
    // Arrange
    var engine = new IronPythonScriptingEngine();
    var script = "raise Exception('python error')";

    // Act
    Action act = () => engine.Execute(script, new ExpandoObject());

    // Assert
    act.Should().Throw<Exception>().WithMessage("*python error*");
}
```
