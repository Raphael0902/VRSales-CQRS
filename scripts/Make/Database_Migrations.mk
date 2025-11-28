# ========================================================================================
# Makefile for Entity Framework Core Migrations (Cross-Platform)
#
# Description:
#   Automates creation and cleanup of EF Core migrations for all supported database providers.
#   Works on Unix-like systems (Linux/macOS) and Windows.
#
# Usage:
#   make create-migration NAME=<migration_name>
#   make clean-migrations
# ========================================================================================

# --- Variable Definitions ---

# SRC_DIR is expected to be passed from the calling Makefile (e.g., SRC_DIR=src)
SRC_DIR ?= src

STARTUP_PROJECT_PATH = $(SRC_DIR)/API/StorIA-Lite.Api.csproj
PERSISTENCE_BASE_PATH = $(SRC_DIR)/Infrastructure.Persistence.
PROVIDERS = PostgreSql SqlServer MySql Db2 Oracle

# --- Platform Detection and Environment Setup ---

DOTNET_CMD := dotnet
READ_CMD := cat
RM_CMD := rm -rf
SEP := /

ifeq ($(OS),Windows_NT)
    READ_CMD := type
    RM_CMD := powershell -Command "if (Test-Path -PathType Container $$arg) { Remove-Item -Recurse -Force $$arg }" --
    SEP := \\
endif

# --- Phony Targets ---
.PHONY: help create-migration clean-migrations

# --- Default Target ---
all: help

help:
	@echo "Usage:"
	@echo "  make create-migration NAME=<migration_name>  - Creates a new migration for all providers."
	@echo "  make clean-migrations                     - Removes all existing migration files."
	@echo ""
	@echo "Example:"
	@echo "  make create-migration NAME=AddUserEmail"

# --- Create Migration ---
create-migration:
	@$(if $(NAME),,$(error Please provide a migration name. Usage: make create-migration NAME=<YourMigrationName>))
	@echo "Starting migration creation for '$(NAME)'..."
	@echo "======================================================================"
ifeq ($(OS),Windows_NT)
	@for %%p in ($(PROVIDERS)) do powershell -Command \
		"Write-Host ''; Write-Host '--> Generating migration for [%%p]...'; \
		 dotnet ef migrations add '$(NAME)' \
		 --startup-project '$(STARTUP_PROJECT_PATH)' \
		 --project '$(PERSISTENCE_BASE_PATH)%%p/StorIA-Lite.Infrastructure.Persistence.%%p.csproj' \
		 --context '%%pDbContext' \
		 --output-dir 'Migrations'; \
		 Write-Host '--> [%%p] migration created successfully.'"
else
	@$(foreach provider,$(PROVIDERS), \
		echo ""; \
		echo "--> Generating migration for [$(provider)]..."; \
		$(DOTNET_CMD) ef migrations add $(NAME) \
			--startup-project "$(STARTUP_PROJECT_PATH)" \
			--project "$(PERSISTENCE_BASE_PATH)$(provider)/StorIA-Lite.Infrastructure.Persistence.$(provider).csproj" \
			--context "$(provider)DbContext" \
			--output-dir "Migrations"; \
		echo "--> [$(provider)] migration created successfully."; \
	)
endif
	@echo "======================================================================"
	@echo "All migrations created successfully."


# --- Clean Migrations ---
clean-migrations:
	@echo "Cleaning up all migration folders..."
	@echo "======================================================================"
ifeq ($(OS),Windows_NT)
	@for %%p in ($(PROVIDERS)) do powershell -Command "if (Test-Path -PathType Container '$(PERSISTENCE_BASE_PATH)%%p/Migrations') { Remove-Item -Recurse -Force '$(PERSISTENCE_BASE_PATH)%%p/Migrations' }; Write-Host '--> Removed migrations for [%%p]'"
else
	@$(foreach provider,$(PROVIDERS), \
		echo "--> Removing migrations for [$(provider)]..."; \
		$(RM_CMD) "$(PERSISTENCE_BASE_PATH)$(provider)/Migrations"; \
	)
endif
	@echo "======================================================================"
	@echo "All migration folders have been removed."
