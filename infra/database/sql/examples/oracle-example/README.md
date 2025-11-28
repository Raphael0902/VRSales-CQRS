# Oracle Example Scripts

This directory contains a set of SQL scripts and PL/SQL blocks specifically written for Oracle Database. They demonstrate how to set up the schema, insert sample data, and define business logic.

## Directory Contents

-   `schema/`: Contains DDL scripts to create the database tables, indexes, and relationships.
-   `data/`: Contains DML scripts (`MERGE` statements) to populate the database with sample data.
-   `procs/`: Contains PL/SQL blocks to create stored functions and procedures.
-   `utils/`: Contains ad-hoc utility scripts.

## How to Run the Scripts

You can run these scripts using the `sqlplus` command-line utility or any Oracle-compatible IDE like SQL Developer.

### Using `sqlplus`

The scripts are designed to be run individually using the `@` command.

**1. Connect to your Database:**
```sh
sqlplus username/password@connect_string
```
*Example: `sqlplus sys/Oradoc_db1@localhost/ORCLCDB as sysdba`*

**2. Run Scripts:**
Each file contains one or more statements, often separated by a forward slash (`/`) on a new line, which tells `sqlplus` to execute the statement in the buffer.

```sql
-- From within sqlplus
@schema/01_create_initial_tables.sql
@data/01_insert_tenants_and_users.sql
@procs/01_get_users_by_tenant.sql
```

**Note**: The user you connect with must have privileges to create tables, procedures, and insert data. For development, connecting as `SYS` or `SYSTEM` is common, but in a production environment, a dedicated user with appropriate grants should be used.
