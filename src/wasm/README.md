# WebAssembly (WASM) Component - EXPERIMENTAL MODULE, NOT FOR USE!

**Warning: This component is experimental.**

This directory contains the source code for the StorIA WebAssembly (WASM) component. It is a highly experimental and complex module that runs a .NET application, compiled to WebAssembly, within a **Node.js/TypeScript host environment**.

## Architecture

This component features a hybrid architecture that blends .NET and Node.js runtimes:

1.  **.NET Core Application**: A standard .NET project is written in C# and built. However, instead of a traditional host, it is compiled to a WebAssembly (`.wasm`) target. This allows the .NET code to run in environments that support the WASM runtime.
2.  **TypeScript Host**: A Node.js application, written in TypeScript, serves as the host for the .NET WASM module. It is responsible for:
    -   Loading and initializing the .NET WASM runtime.
    -   Providing the necessary environment and configuration, such as database connection details.
    -   Exposing an API to the outside world.
3.  **JavaScript/.NET Interop**: The two runtimes communicate via a JavaScript/.NET interoperability layer. The C# code is designed to delegate certain operations, particularly database persistence, back to the Node.js host. The TypeScript code implements the actual database logic (e.g., using a library like `node-postgres` or `sqlite3`) and returns the results to the C# code.

This architecture allows for the reuse of .NET business logic in a non-.NET, server-side environment like Node.js.

## Build Process

The build process is orchestrated by the `Makefile` in this directory and involves several steps:

1.  The .NET project is built with the `wasm-tools` workload to produce the WebAssembly output.
2.  The TypeScript host application is compiled.
3.  A packaging script (`scripts/package-wasm.ts`) assembles the necessary artifacts, including the .NET runtime (`dotnet.js`) and the compiled application, into a distributable package (e.g., `storia.wasm.tar`).

## Running and Testing

-   To run the application: `make run`
-   To run the tests: `npm test`

The test suite requires a container runtime (like Docker) because it uses the `testcontainers` library to provision a live database for integration testing. During development, it may be adapted to use a file-based SQLite database to simplify the environment.
