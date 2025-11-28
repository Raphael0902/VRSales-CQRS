# MongoDB Scripts and Configuration for Storia-LITE

This directory contains scripts, index definitions, and sample data for setting up and interacting with MongoDB, which is a core component of the Storia-LITE persistence strategy, particularly for the Event Store.

## Directory Structure

-   `setup/`: Contains scripts for the initial setup of the database.
    -   `01-indexes.js`: A JavaScript file, runnable via `mongosh`, that creates the necessary indexes on collections for optimal query performance. This is crucial for the Event Store's `AggregateId`.
-   `ready-to-use/`: Contains scripts to populate a database with a rich set of sample data, creating a complete development or demonstration environment.
-   `examples/`: Contains sample queries and aggregation pipelines that demonstrate how to interact with the stored data, which can be useful for developers and database administrators.

## How to Use

### Initial Setup

To ensure your MongoDB collections are properly indexed for performance, execute the script in the `setup/` directory using `mongosh`.

```bash
mongosh "mongodb://<host>:<port>/<database>" --file setup/01-indexes.js
```

### Development Environment

To quickly get a fully populated development environment, run the script in the `ready-to-use/` directory.

```bash
mongosh "mongodb://<host>:<port>/<database>" --file ready-to-use/development-database.js
```
