# =====================================================================
# Storia Main Makefile Wrapper
# Universal build orchestrator for all components (API, CLI, WASM, etc.)
# Works across shells (bash, sh, PowerShell)
# =====================================================================

# --- Global Settings ---
SHELL := /bin/sh
.DEFAULT_GOAL := help

# Paths
API_DIR := src
CLI_DIR := cli
WASM_DIR := $(API_DIR)/wasm
SCRIPTS_DIR := scripts/Make
DOCKER_DIR := docker

# --- Phony Targets ---
.PHONY: help \
	api cli wasm sdk migs \
	test-integrations test-integrations-%


# =====================================================================
# HELP
# =====================================================================

help:
	@echo ""
	@echo "Usage:"
	@echo "  make <component> <action>"
	@echo ""
	@echo "Components and actions:"
	@echo "  api [build|clean|run|debug]         - Manage the .NET API"
	@echo "  cli [build|clean|run|test]          - Manage the Go CLI"
	@echo "  wasm [build|clean|run|debug]        - Manage the WASM module"
	@echo "  sdk [install|test]                  - Manage the .NET SDK"
	@echo "  migs NAME=<migration>               - Create EF migration"
	@echo "  clean-migs                          - Remove all EF migrations"
	@echo "  test-integrations[-<service>]       - Run integration tests"
	@echo ""
	@echo "Examples:"
	@echo "  make api build"
	@echo "  make cli run"
	@echo "  make sdk install"
	@echo "  make test-integrations-rabbitmq"


# =====================================================================
# COMPONENT WRAPPERS
# =====================================================================

## --- API (.NET) ---
api:
	@if [ -z "$(action)" ]; then \
		$(MAKE) -C $(API_DIR) all; \
	else \
		$(MAKE) -C $(API_DIR) $(action); \
	fi

## Convenience aliases
api-build: ; $(MAKE) -C $(API_DIR) build
api-clean: ; $(MAKE) -C $(API_DIR) clean
api-run:   ; $(MAKE) -C $(API_DIR) run
api-debug: ; $(MAKE) -C $(API_DIR) debug
api-all:   ; $(MAKE) -C $(API_DIR) all


## --- CLI (Go) ---
cli:
	@if [ -z "$(action)" ]; then \
		echo "Usage: make cli action=<build|run|test|clean>"; exit 1; fi
	@$(MAKE) -C $(CLI_DIR) $(action)

cli-build: ; $(MAKE) -C $(CLI_DIR) build
cli-run:   ; $(MAKE) -C $(CLI_DIR) run
cli-test:  ; $(MAKE) -C $(CLI_DIR) test
cli-clean: ; $(MAKE) -C $(CLI_DIR) clean


## --- WASM Component ---
wasm:
	@if [ -z "$(action)" ]; then \
		echo "Usage: make wasm action=<build|clean|run|debug>"; exit 1; fi
	@$(MAKE) -C $(WASM_DIR) $(action)

wasm-build: ; $(MAKE) -C $(WASM_DIR) build
wasm-clean: ; $(MAKE) -C $(WASM_DIR) clean
wasm-run:   ; $(MAKE) -C $(WASM_DIR) run
wasm-debug: ; $(MAKE) -C $(WASM_DIR) debug


# =====================================================================
# SDK MANAGEMENT
# =====================================================================

sdk:
	@if [ -z "$(action)" ]; then \
		echo "Usage: make sdk action=<install|test>"; exit 1; fi
	@$(MAKE) -f $(SCRIPTS_DIR)/dotnet-install.mk $(action)

sdk-install: ; $(MAKE) -f $(SCRIPTS_DIR)/dotnet-install.mk sdk-install
sdk-test:    ; $(MAKE) -f $(SCRIPTS_DIR)/dotnet-install.mk test-install
sdk-install-ef: ; $(MAKE) -f $(SCRIPTS_DIR)/dotnet-install.mk sdk-install-ef


# =====================================================================
# DATABASE MIGRATIONS
# =====================================================================
.PHONY: migs clean-migs

migs:
	@if [ -z "$(NAME)" ]; then \
		echo "Error: Migration name not provided. Usage: make migs NAME=<migration>"; \
		exit 1; fi
	@$(MAKE) -f $(SCRIPTS_DIR)/Database_Migrations.mk create-migration NAME=$(NAME) SRC_DIR=$(API_DIR)

clean-migs:
	@$(MAKE) -f $(SCRIPTS_DIR)/Database_Migrations.mk clean-migrations SRC_DIR=$(API_DIR)


# =====================================================================
# INTEGRATION TESTS
# =====================================================================

test-integrations:
	@echo "Running all integration tests..."
	@$(MAKE) -C $(DOCKER_DIR) test

test-integrations-%:
	@echo "Running integration tests for $*..."
	@$(MAKE) -C $(DOCKER_DIR) test-$*

# =====================================================================
# TESTING
# =====================================================================

.PHONY: test-scripting-integration

test-scripting-integration:
	@echo "==> Building and starting Docker environment for integration tests..."
	@sudo docker compose -f docker-compose.integration-test.yml up --build -d
	@echo "==> Waiting for API to be healthy..."
	@timeout 120s bash -c '\
	    until curl -s http://localhost:8080/health | grep -q "Healthy"; \
	    do \
	        echo "API not ready, waiting 5s..."; \
	        sleep 5; \
	    done'
	@echo "==> API is healthy, running tests..."
	@dotnet test tests/StorIA.API.IntegrationTests/StorIA.API.IntegrationTests.csproj || \
	    (echo "Tests failed, tearing down environment..."; sudo docker compose -f docker-compose.integration-test.yml down; exit 1)
	@echo "==> Tests finished, tearing down environment..."
	@sudo docker compose -f docker-compose.integration-test.yml down

