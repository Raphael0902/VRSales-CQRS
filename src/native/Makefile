
.PHONY: all build clean build-generator build-sqlserver build-postgres

# --- Build API Configuration ---
# These variables are passed to the 'dotnet publish' command
# Example: make build-sqlserver
USE_SQLSERVER ?= false
USE_POSTGRESQL ?= false

# --- Project Configuration ---
PROJECT_NAME = Storia.Api.NativeAOT

# --- Dynamic .NET SDK Path Discovery ---
# This is the robust, "extreme engineering" approach.
# It reads the .NET SDK installation path from the file created by the root 'make sdk-install' target.
# This makes the build script portable and resilient to different environment setups.
DOTNET_DIR := $(shell cat ../../.dotnet_path.unix)
DOTNET_PATH = $(DOTNET_DIR)/dotnet

GENERATOR_PROJ_DIR = CodeGenerator
GENERATOR_PUBLISH_DIR = $(GENERATOR_PROJ_DIR)/bin/Release/netstandard2.0/publish
GENERATOR_DLL_PATH = $(GENERATOR_PUBLISH_DIR)/CodeGenerator.dll

PUBLISH_DIR = ./bin/Release/net8.0/linux-x64/publish

# --- Build Targets ---

# Default target
all: build-sqlserver

# Core build target
build: build-generator
	@echo "--- Starting NativeAOT Build ---"
	@echo "Using .NET SDK from: $(DOTNET_PATH)"
	@echo "Using flags: UseSqlServer=$(USE_SQLSERVER), UsePostgreSql=$(USE_POSTGRESQL)"
	$(DOTNET_PATH) publish $(PROJECT_NAME).csproj \
		-c Release \
		-r linux-x64 \
		--self-contained true \
		/p:PublishAot=true \
		/p:StripSymbols=true \
		/p:UseSqlServer=$(USE_SQLSERVER) \
		/p:UsePostgreSql=$(USE_POSTGRESQL)
	@echo "--- Build Complete ---"
	@echo "Executable available at: $(PUBLISH_DIR)/$(PROJECT_NAME)"

# Generator build target
build-generator:
	@echo "--- Building Source Generator ---"
	$(DOTNET_PATH) publish $(GENERATOR_PROJ_DIR)/$(GENERATOR_PROJ_DIR).csproj -c Release
	@echo "--- Source Generator built successfully to $(GENERATOR_PUBLISH_DIR) ---"


# --- API-like Build Recipes ---
build-sqlserver:
	@$(MAKE) build USE_SQLSERVER=true USE_POSTGRESQL=false

build-postgres:
	@$(MAKE) build USE_SQLSERVER=false USE_POSTGRESQL=true

# --- Utility Targets ---
clean:
	@echo "Cleaning..."
	$(DOTNET_PATH) clean
	rm -rf bin obj $(GENERATOR_PROJ_DIR)/bin $(GENERATOR_PROJ_DIR)/obj
