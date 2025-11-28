# Oracle Database Scripts for Storia-LITE

This directory contains all the Oracle-specific scripts for setting up, seeding, and interacting with the Storia-LITE database using PL/SQL.

## Directory Structure

-   `setup/`: Contains scripts for the initial setup of the database. These are intended to be run in order.
    -   `01-schema.sql`: Creates all the necessary tables, views, sequences, and relationships for the application.
    -   `02-seed.sql`: Populates the database with essential seed data required for the application to start and function correctly (e.g., system roles, default permissions).
-   `ready-to-use/`: Contains a single, comprehensive script that sets up the schema and populates it with a rich set of sample data, creating a complete and ready-to-use development or demonstration environment.
-   `examples/`: Contains various PL/SQL scripts demonstrating common queries, advanced usage patterns, and specific data manipulation tasks that might be useful for developers or database administrators.

## How to Use

### Initial Setup

To set up a new, clean database for the application, execute the scripts in the `setup/` directory in sequential order. You can use a tool like SQL*Plus or SQL Developer to run these scripts.

```bash
sqlplus <user>/<password>@<tns_alias> @setup/01-schema.sql
sqlplus <user>/<password>@<tns_alias> @setup/02-seed.sql
```

### Development Environment

To quickly get a fully populated development environment, run the script in the `ready-to-use/` directory. This is ideal for local development and testing.

```bash
sqlplus <user>/<password>@<tns_alias> @ready-to-use/development-database.sql
```
