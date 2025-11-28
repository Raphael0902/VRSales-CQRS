# Makefile for Storia WASM Module

# Dynamically determine the .NET SDK path
DOTNET_PATH_FILE = ../../.dotnet_path.unix
DOTNET_CMD = $(shell cat $(DOTNET_PATH_FILE))/dotnet
OUTPUT_DIR = bin/Release/net8.0/browser-wasm/AppBundle

# Targets
.PHONY: all build clean run

all: build

# EXTREME ENGINEERING REFINEMENT:
# Build .NET first to create the output directory, then build TypeScript directly into it.
# This is cleaner than a separate copy step.
build: dotnet-build ts-build
	@echo "Copying index.html to output..."
	cp wwwroot/index.html $(OUTPUT_DIR)/

ts-build:
	@echo "Building TypeScript host..."
	cd wwwroot && npm install && npm run build

dotnet-build:
	@echo "Building WASM application..."
	$(DOTNET_CMD) workload restore
	$(DOTNET_CMD) build Storia-WASM.sln -c Release

clean:
	@echo "Cleaning WASM module..."
	$(DOTNET_CMD) clean Storia.Api.Wasm.csproj
	rm -rf bin obj CodeGenerator/bin CodeGenerator/obj wwwroot/dist wwwroot/node_modules

run: build
	@echo "Build complete. Serve the '$(OUTPUT_DIR)' directory to run the test page."

