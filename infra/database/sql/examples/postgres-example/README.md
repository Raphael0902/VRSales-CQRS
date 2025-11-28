# PostgreSQL Example Scripts

This directory contains a set of SQL scripts specifically written for PostgreSQL. They demonstrate how to set up the database schema, insert sample data for various use cases, and define business logic using stored functions.

## Directory Contents

-   `schema/`: Contains DDL scripts to create the database tables, indexes, and relationships. They are numbered to be run in order.
-   `data/`: Contains DDL scripts to populate the database with realistic sample data, covering tenants, users, e-commerce products, and CMS content.
-   `procs/`: Contains stored functions for common operations, such as retrieving data in a structured format or performing business actions.
-   `utils/`: Contains ad-hoc utility scripts for maintenance or reporting, which are not meant to be installed permanently in the database.

## How to Run the Scripts

You will need the `psql` command-line tool, which is the standard client for PostgreSQL. Execute the scripts in the following order.

### 1. Connect to your Database

```sh
psql -h <hostname> -U <username> -d <database_name>
```

### 2. Run Schema Scripts

```sh
\i schema/01_create_initial_tables.sql
\i schema/02_create_item_and_schema_tables.sql
```

### 3. Run Data Seeding Scripts (Optional)

```sh
\i data/01_insert_tenants_and_users.sql
\i data/02_insert_items_and_schemas.sql
\i data/03_seed_ecommerce_use_case.sql
\i data/04_seed_cms_use_case.sql
```

### 4. Install Stored Functions (Optional)

```sh
\i procs/01_get_users_by_tenant.sql
\i procs/02_deactivate_user.sql
\i procs/03_get_item_with_details.sql
\i procs/04_report_inventory_summary.sql
```

### 5. Run a Utility Script (Example)

You can run a utility script directly to get a result without creating a permanent database object.

```sh
\i utils/find_low_stock_items.sql
```

**Note**: Ensure you have the necessary permissions to create tables, functions, and insert data in the target database.
