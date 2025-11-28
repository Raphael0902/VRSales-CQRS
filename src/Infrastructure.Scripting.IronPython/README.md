# IronPython Scripting Engine

This project provides a concrete implementation of the `IScriptingEngine` interface using the **IronPython** library. It enables the platform to execute server-side scripts written in Python.

## Responsibilities

-   **`IronPythonScriptingEngine`**: Implements the `ExecuteAsync` method from the `IScriptingEngine` interface. This class is responsible for taking a script and its input, executing it using the IronPython engine, and returning the result.
-   **Sandboxing**: A critical responsibility of this project is to ensure that the executed Python scripts are properly sandboxed. This is achieved by creating a new, restricted `ScriptScope` for each execution. Dangerous built-in functions (like `__import__`, `open`, `eval`) are removed or disabled within this scope to prevent the script from performing malicious or unintended actions, such as accessing the file system or making network calls.
-   **Dependency Injection**: Includes an extension method to register the `IronPythonScriptingEngine` with the application's dependency injection container, making it available to the `DomainHookService`.

## Configuration

This engine is enabled and used when a script's `ScriptLanguage` is set to `Python`. The `DomainHookService` will resolve this implementation from the DI container to handle the execution of any Python-based hooks.