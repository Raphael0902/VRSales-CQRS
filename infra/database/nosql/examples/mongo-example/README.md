# MongoDB Examples

This directory provides examples related to MongoDB as used in the Storia-LITE application, primarily for its Event Sourcing implementation.

## Contents

-   `queries/`: Contains MongoDB Query Language (MQL) scripts. These are structured to demonstrate real-world use cases found in the application's codebase (`src/Infrastructure.Persistence.MongoDB`).
    -   `001_event_store_operations.mql`: Shows how to find, update, and insert event streams with optimistic concurrency.
    -   `002_snapshot_operations.mql`: Demonstrates how snapshots are stored and retrieved to optimize aggregate state reconstitution.

-   `schema/`: This directory can be used for JSON schema validation documents that define the structure of the collections (e.g., `EventStreams`, `Snapshots`).

-   `utils/`: Contains utility scripts, for example, a script to clean up the database for testing or to create necessary indexes.
