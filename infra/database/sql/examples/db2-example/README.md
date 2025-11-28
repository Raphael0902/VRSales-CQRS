# DB2 Example Scripts

This directory contains a set of SQL scripts and procedures specifically written for IBM Db2. They demonstrate how to set up the schema, insert sample data, and define business logic.

## Directory Contents

-   `schema/`: Contains DDL scripts to create the database tables, indexes, and relationships.
-   `data/`: Contains DML scripts (`INSERT` statements) to populate the database with sample data.
-   `procs/`: Contains SQL PL blocks to create stored procedures. Note the `@` terminator.
-   `utils/`: Contains ad-hoc utility scripts.

## How to Run the Scripts

You can run these scripts using the Db2 Command Line Processor (CLP).

### Using the `db2` Command Line Processor

**1. Connect to your Database:**
```sh
db2 connect to <database_name> user <username> using <password>
```

**2. Run Scripts:**
Scripts can be executed using the `-f` flag to specify an input file. For scripts with custom terminators (like the procedures in `procs/`), you need to use the `-t` flag as well.

```sh
# Run a standard schema script
db2 -f schema/01_create_initial_tables.sql

# Run a procedure script with the @ terminator
db2 -td@ -f procs/01_get_users_by_tenant.sql
```

**Execution Order:**
1.  Run all files from `schema/`.
2.  Run all files from `data/`.
3.  Run all files from `procs/`, making sure to use the `-td@` flag.

**Note**: The user you connect with must have the necessary privileges (e.g., `DBADM`) to create tables and procedures.
