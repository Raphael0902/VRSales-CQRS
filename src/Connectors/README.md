# Connectors

This directory contains the source code for individual connectors that are part of the platform's dynamic plugin architecture, often referred to as the "Marketplace of Connectors."

## Purpose

The StorIA platform is designed to be highly extensible. Instead of building all integrations directly into the core application, functionality can be added at runtime through **Connectors**. Each subdirectory within this project represents the source code for a single, self-contained plugin.

These connector projects implement the `IConnector` interface defined in the `Application` layer. They are not directly referenced by the main `API` project.

## Build and Deployment

The connectors are built and managed by a dedicated process, typically orchestrated by the root `Makefile`. The build process compiles each connector project and places the resulting assemblies into a specific `dist/connectors` directory at the root of the repository.

At runtime, the main API's `IPluginManager` (a singleton `IHostedService`) discovers and loads these connector assemblies from the `dist/connectors` directory. It uses isolated `AssemblyLoadContext`s to prevent dependency conflicts between different plugins or the main application.

This dynamic loading mechanism allows new connectors to be developed, built, and "dropped in" for deployment without requiring a re-compilation or re-deployment of the core API.