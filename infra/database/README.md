# Storia-LITE Database Infrastructure

Welcome to the central repository for all database-related resources for the Storia-LITE application. This directory is organized to provide a clean, documented, and easy-to-use collection of scripts and configurations for all supported database providers.

## Guiding Principles

-   **Clarity and Organization**: The structure is designed to be intuitive, separating providers and examples.
-   **Provider-Specific**: All scripts are tailored to the specific SQL dialect or configuration language of the target database.
-   **Idempotent**: Setup and seed scripts are designed to be safely re-runnable without causing errors.
-   **Source-Code Driven**: All schemas are derived directly from the application's domain models in the `src/` directory to ensure accuracy.

## Directory Structure

-   `sql/`: Contains all resources for SQL-based relational databases.
    -   `providers/`: Contains scripts for the database providers that are directly supported by the application's persistence layer (via EF Core). Each provider has a consistent subdirectory structure:
        -   `setup/`: Scripts for initial, clean database setup (e.g., `01-schema.sql`, `02-seed.sql`).
        -   `ready-to-use/`: A single, comprehensive script to create a fully-populated development database.
        -   `examples/`: Provider-specific query examples.
    -   `examples/`: Contains SQL scripts for other integrations or general-purpose examples not tied to a core provider (e.g., ClickHouse).

-   `nosql/`: Contains all resources for NoSQL databases.
    -   Each database (e.g., `mongodb`, `elasticsearch`) has its own directory with a structure tailored to its ecosystem, including setup scripts, examples, and documentation.

## How to Get Started

1.  Navigate to the directory for your chosen database provider (e.g., `sql/providers/postgresql/`).
2.  Read the `README.md` file within that directory for specific instructions.
3.  For a quick development setup, run the single script located in the `ready-to-use/` subdirectory.

This organized approach ensures that any developer can get a functional database environment up and running for Storia-LITE with minimal effort.
