# Core Scripting Infrastructure

This project is the heart of the platform's server-side scripting capabilities. It defines the core abstractions and services for the dynamic execution of scripts, but it does not contain any specific language implementation.

## Responsibilities

-   **`IScriptingEngine` Interface**: Defines the central abstraction for a scripting engine. This interface specifies the contract for executing a script, which all concrete language providers (like Jint or IronPython) must implement.
-   **`DomainHookService`**: This is the primary orchestration service for scripting. It is responsible for executing scripts at various "hook points" within the application's lifecycle (e.g., `before:CreateItem`, `after:UpdateItem`). It retrieves the appropriate script from the database, invokes the configured scripting engine, and handles the propagation of results or exceptions.
-   **Observability**: Integrates with the `IAppMetrics` service to provide observability into script executions. It tracks metrics like total executions and duration, with tags for language, hook point, and status (e.g., success, failure).
-   **Core Models**: Defines the request and response models used for script execution, ensuring a consistent data contract between the application and the scripts.

This project provides the framework for the scripting feature, while the actual language support is provided by the various `Infrastructure.Scripting.*` implementation projects. This design allows new scripting languages to be added to the platform by simply creating a new project that implements the `IScriptingEngine` interface.