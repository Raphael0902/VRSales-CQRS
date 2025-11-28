# SQL Server Example Scripts

This directory contains a set of SQL scripts specifically written for Microsoft SQL Server. They demonstrate how to set up the database schema, insert sample data for various use cases, and define business logic using stored procedures.

## Directory Contents

-   `schema/`: Contains T-SQL DDL scripts to create the database tables, indexes, and relationships. They are numbered to be run in order.
-   `data/`: Contains T-SQL DML scripts to populate the database with realistic sample data, covering tenants, users, e-commerce products, and CMS content.
-   `procs/`: Contains stored procedures for common operations, such as retrieving data in a structured format or performing business actions.
-   `utils/`: Contains ad-hoc utility scripts for maintenance or reporting, which are not meant to be installed permanently in the database.

## How to Run the Scripts

You can run these scripts using any standard SQL Server client, such as **SQL Server Management Studio (SSMS)** or the `sqlcmd` command-line utility.

### 1. Using SQL Server Management Studio (SSMS)

1.  Connect to your SQL Server instance.
2.  Open a new query window for your target database.
3.  Open (`File > Open > File...`) and execute the scripts in the following order.

### 2. Using `sqlcmd` Utility

The `sqlcmd` utility allows you to run scripts from the command line.

```sh
# Example for connecting
sqlcmd -S <server_name> -U <username> -P <password> -d <database_name>

# Example for running a script
sqlcmd -S <server_name> -U <username> -P <password> -d <database_name> -i schema\01_create_initial_tables.sql
```

### Recommended Execution Order

1.  **Schema Scripts**: Run all files from the `schema/` directory in numerical order.
2.  **Data Seeding Scripts**: Run all files from the `data/` directory.
3.  **Stored Procedures**: Run all files from the `procs/` directory.

### Example: Running a Utility Script

You can execute a utility script directly to get a result without creating a permanent database object.

```sh
sqlcmd -S <server_name> -U <username> -P <password> -d <database_name> -i utils\find_low_stock_items.sql
```

**Note**: Ensure the user has the necessary permissions (e.g., `db_owner`) to create tables, procedures, and insert data in the target database.
