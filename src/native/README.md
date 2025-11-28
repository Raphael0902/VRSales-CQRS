# StorIA API - NativeAOT Module

This module provides a starting point for compiling the StorIA API to NativeAOT. NativeAOT (Ahead-of-Time) compilation produces a self-contained, native executable with faster startup times and lower memory usage.

## Prerequisites

- .NET 8 SDK
- A suitable build environment for NativeAOT compilation (e.g., a Linux machine with the necessary dependencies installed).

## Building the NativeAOT Executable

A `Makefile` is provided to simplify the build process. To build the application, run the following command from this directory:

```bash
make build
```

This will produce a native executable in the `./bin/Release/net8.0/linux-x64/publish/` directory.

## Challenges and Limitations

Compiling a large and complex application like the StorIA API to NativeAOT presents several challenges. This module is a starting point, and you may need to address the following issues to achieve a fully functional, production-ready executable:

- **Reflection:** NativeAOT has limited support for reflection. Libraries that rely heavily on reflection, such as `Scrutor` and `Swashbuckle`, have been removed from this project. You will need to replace their functionality with AOT-compatible alternatives. For example, dependency injection registrations must be done explicitly, without assembly scanning.
- **Serialization:** The `System.Text.Json` serializer requires special configuration for AOT. You may need to use the source generator to generate serialization code at compile time.
- **Dynamic Dependencies:** The main API project dynamically loads database providers and scripting engines. This is not compatible with NativeAOT. This module is hardcoded to use the SQL Server database provider. You will need to create separate build configurations for each database provider you wish to support.
- **Build Environment:** NativeAOT compilation is a resource-intensive process. The build may fail or hang on machines with limited memory or CPU resources. It is recommended to use a powerful build machine for this task.

## Next Steps

1. **Explicit Dependency Injection:** Review the `Application` and `Infrastructure` projects and manually register all required services in the `Program.cs` of this project.
2. **JSON Serialization:** Implement the `System.Text.Json` source generator to handle all serialization and deserialization in the application.
3. **Configuration:** You may need to adjust the `appsettings.toml` file to match your environment.
4. **Testing:** Thoroughly test the compiled executable to identify and resolve any runtime issues.

This module is an advanced feature and requires a deep understanding of the .NET ecosystem and the StorIA API. Good luck!
