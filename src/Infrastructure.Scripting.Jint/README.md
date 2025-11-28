# Jint Scripting Engine

This project provides a concrete implementation of the `IScriptingEngine` interface using the **Jint** library. It enables the platform to execute server-side scripts written in JavaScript (ECMAScript 5.1).

## Responsibilities

-   **`JintScriptingEngine`**: Implements the `ExecuteAsync` method from the `IScriptingEngine` interface. This class is responsible for taking a script and its input, executing it using the Jint engine, and returning the result.
-   **Sandboxing**: Jint is a sandboxed interpreter by design, meaning it does not provide access to the .NET CLR or the host's file system by default. This project configures the Jint engine with strict options to ensure this sandboxing is enforced, preventing scripts from performing malicious actions.
-   **Performance Optimization**: The implementation includes performance optimizations such as caching the parsed Abstract Syntax Tree (AST) of a script. This avoids the overhead of parsing the same script repeatedly for frequent executions.
-   **Dependency Injection**: Includes an extension method to register the `JintScriptingEngine` with the application's dependency injection container, making it available to the `DomainHookService`.

## Configuration

This engine is enabled and used when a script's `ScriptLanguage` is set to `JavaScript`. The `DomainHookService` will resolve this implementation from the DI container to handle the execution of any JavaScript-based hooks.