# Makefile for SQL Script Execution
# This Makefile provides a convenient way to run the database setup scripts.
# It is designed to be cross-platform.

# --- Configuration ---
# Users should modify these variables to match their local database setup.

# PostgreSQL
PG_HOST     ?= localhost
PG_USER     ?= postgres
PG_DB       ?= storia_dev

# MySQL
MYSQL_HOST  ?= localhost
MYSQL_USER  ?= root
MYSQL_PASS  ?=
MYSQL_DB    ?= storia_dev

# SQL Server
SQLCMD_SERVER   ?= "(localdb)\\mssqllocaldb"
SQLCMD_USER     ?=
SQLCMD_PASS     ?=
SQLCMD_DB       ?= storia_dev

# Oracle
ORACLE_CONN ?= "sys as sysdba"

# DB2
DB2_DB      ?= "storia"

# --- Platform Detection and Tooling ---
ifeq ($(OS),Windows_NT)
    CAT = type
    # On Windows, paths may need backslashes
    PG_SCHEMA_FILES = $(subst /,\,$(wildcard postgres-example/schema/*.sql))
    PG_DATA_FILES = $(subst /,\,$(wildcard postgres-example/data/*.sql))
    PG_PROCS_FILES = $(subst /,\,$(wildcard postgres-example/procs/*.sql))
    MYSQL_SCHEMA_FILES = $(subst /,\,$(wildcard mysql-example/schema/*.sql))
    MYSQL_DATA_FILES = $(subst /,\,$(wildcard mysql-example/data/*.sql))
    MYSQL_PROCS_FILES = $(subst /,\,$(wildcard mysql-example/procs/*.sql))
    SQLCMD_SCHEMA_FILES = $(subst /,\,$(wildcard sqlserver-example/schema/*.sql))
    SQLCMD_DATA_FILES = $(subst /,\,$(wildcard sqlserver-example/data/*.sql))
    SQLCMD_PROCS_FILES = $(subst /,\,$(wildcard sqlserver-example/procs/*.sql))
else
    CAT = cat
    PG_SCHEMA_FILES = $(wildcard postgres-example/schema/*.sql)
    PG_DATA_FILES = $(wildcard postgres-example/data/*.sql)
    PG_PROCS_FILES = $(wildcard postgres-example/procs/*.sql)
    MYSQL_SCHEMA_FILES = $(wildcard mysql-example/schema/*.sql)
    MYSQL_DATA_FILES = $(wildcard mysql-example/data/*.sql)
    MYSQL_PROCS_FILES = $(wildcard mysql-example/procs/*.sql)
    SQLCMD_SCHEMA_FILES = $(wildcard sqlserver-example/schema/*.sql)
    SQLCMD_DATA_FILES = $(wildcard sqlserver-example/data/*.sql)
    SQLCMD_PROCS_FILES = $(wildcard sqlserver-example/procs/*.sql)
endif

# Tooling Commands
PSQL_CMD = psql -h $(PG_HOST) -U $(PG_USER) -d $(PG_DB)
MYSQL_CMD = mysql -h $(MYSQL_HOST) -u $(MYSQL_USER) --password=$(MYSQL_PASS) -D $(MYSQL_DB)
ORACLE_CMD = sqlplus -S $(ORACLE_CONN)
DB2_CMD = db2 -t -d $(DB2_DB)

SQLCMD_BASE = sqlcmd -S $(SQLCMD_SERVER) -d $(SQLCMD_DB)
ifeq ($(SQLCMD_USER),)
    SQLCMD_CMD = $(SQLCMD_BASE) -E
else
    SQLCMD_CMD = $(SQLCMD_BASE) -U $(SQLCMD_USER) -P $(SQLCMD_PASS)
endif

ORACLE_FILES = $(wildcard oracle-example/schema/*.sql) $(wildcard oracle-example/data/*.sql) $(wildcard oracle-example/procs/*.sql)
DB2_FILES = $(wildcard db2-example/schema/*.sql) $(wildcard db2-example/data/*.sql) $(wildcard db2-example/procs/*.sql)


# --- Targets ---
.PHONY: help pg-all pg-schema pg-data pg-procs mysql-all mysql-schema mysql-data mysql-procs sqlserver-all sqlserver-schema sqlserver-data sqlserver-procs oracle-all db2-all

help:
	@echo "Usage: make [target]"
	@echo ""
	@echo "PostgreSQL: pg-all, pg-schema, pg-data, pg-procs"
	@echo "MySQL:      mysql-all, mysql-schema, mysql-data, mysql-procs"
	@echo "SQL Server: sqlserver-all, sqlserver-schema, sqlserver-data, sqlserver-procs"
	@echo "Oracle:     oracle-all (runs all scripts in order)"
	@echo "DB2:        db2-all (runs all scripts in order)"
	@echo ""

# --- PostgreSQL Targets ---
pg-all: pg-schema pg-data pg-procs
pg-schema:
	@echo "Running PostgreSQL schema..." && $(CAT) $(PG_SCHEMA_FILES) | $(PSQL_CMD)
pg-data:
	@echo "Running PostgreSQL data..." && $(CAT) $(PG_DATA_FILES) | $(PSQL_CMD)
pg-procs:
	@echo "Running PostgreSQL procs..." && $(CAT) $(PG_PROCS_FILES) | $(PSQL_CMD)

# --- MySQL Targets ---
mysql-all: mysql-schema mysql-data mysql-procs
mysql-schema:
	@echo "Running MySQL schema..." && $(CAT) $(MYSQL_SCHEMA_FILES) | $(MYSQL_CMD)
mysql-data:
	@echo "Running MySQL data..." && $(CAT) $(MYSQL_DATA_FILES) | $(MYSQL_CMD)
mysql-procs:
	@echo "Running MySQL procs..." && $(CAT) $(MYSQL_PROCS_FILES) | $(MYSQL_CMD)

# --- SQL Server Targets ---
sqlserver-all: sqlserver-schema sqlserver-data sqlserver-procs
sqlserver-schema:
	@echo "Running SQL Server schema..." && $(CAT) $(SQLCMD_SCHEMA_FILES) | $(SQLCMD_CMD)
sqlserver-data:
	@echo "Running SQL Server data..." && $(CAT) $(SQLCMD_DATA_FILES) | $(SQLCMD_CMD)
sqlserver-procs:
	@echo "Running SQL Server procs..." && $(CAT) $(SQLCMD_PROCS_FILES) | $(SQLCMD_CMD)

# --- Oracle & DB2 Targets (simplified due to script structure) ---
oracle-all:
	@echo "Running all Oracle scripts..."
	@for file in $(ORACLE_FILES); do echo "EXIT" | $(ORACLE_CMD) @"$$file"; done

db2-all:
	@echo "Running all DB2 scripts..."
	@for file in $(DB2_FILES); do $(DB2_CMD) -f $$file; done
