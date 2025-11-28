# MySQL Example Scripts

This directory contains a set of SQL scripts specifically written for MySQL. They demonstrate how to set up the database schema, insert sample data, and define business logic using stored procedures.

## Directory Contents

-   `schema/`: Contains DDL scripts to create the database tables, indexes, and relationships.
-   `data/`: Contains DML scripts to populate the database with sample data.
-   `procs/`: Contains stored procedures for common operations.
-   `utils/`: Contains ad-hoc utility scripts for maintenance or reporting.

## How to Run the Scripts

You can run these scripts using the `mysql` command-line utility or any standard MySQL GUI tool.

### Using the `mysql` Client

**1. Connect to your Database:**
```sh
mysql -h <hostname> -u <username> -p <database_name>
```

**2. Run Scripts:**
You can run scripts by sourcing them from within the client or by piping them.

```sh
# Sourcing a file from within the client
source schema/01_create_initial_tables.sql;

# Piping a file from the command line
mysql -h <hostname> -u <username> -p <database_name> < schema/01_create_initial_tables.sql
```

**Note**: For scripts containing `DELIMITER` changes (like those in `procs/`), it's recommended to use the `mysql` client directly and `source` the file to ensure the delimiters are handled correctly.
