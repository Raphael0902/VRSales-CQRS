# Makefile for running all tests

.PHONY: test build restore

# Default target
test: build
	@echo "Running all tests..."
	# Runs tests WITHOUT building, as 'build' target already handled it
	dotnet test ../src/Storia-API.sln --no-build

build: restore
	@echo "Building solution..."
	# Builds solution WITHOUT restoring, as 'restore' target handled it
	dotnet build ../src/Storia-API.sln --no-restore

restore:
	@echo "Restoring solution dependencies..."
	dotnet restore ../src/Storia-API.sln
