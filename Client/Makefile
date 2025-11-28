# Universal Makefile for Client Build (POSIX & PowerShell)

# Default target
.DEFAULT_GOAL := build

# OS Detection and Command Definitions
ifeq ($(OS),Windows_NT)
    # PowerShell on Windows
    MKDIR      := powershell -Command "New-Item -ItemType Directory -Force -Path"
    RM         := powershell -Command "Remove-Item -Force -Path"
    RM_DIR     := powershell -Command "Remove-Item -Recurse -Force -Path"
    CLI_OUTPUT := storiacli.exe
else
    # POSIX Shell (bash, zsh, etc.)
    MKDIR      := mkdir -p
    RM         := rm -f
    RM_DIR     := rm -rf
    CLI_OUTPUT := storiacli
endif

# Project directories
BUILD_DIR := build
CLI_DIR   := cli
SETUP_DIR := setup

# Output paths
CLI_TARGET := $(BUILD_DIR)/$(CLI_OUTPUT)

# Phony targets to avoid conflicts with file names
.PHONY: all build build-cli build-setup clean

all: build

# Main build target
build: build-cli build-setup
	@echo "Client build completed successfully."

# Build the CLI application
build-cli:
	@echo "--> Building CLI..."
	@$(MKDIR) $(BUILD_DIR)
	cd $(CLI_DIR) && go build -o ../$(CLI_TARGET) main.go
	@echo "CLI built at $(CLI_TARGET)"

# Build the Wails setup application
build-setup:
	@echo "--> Building Setup Application..."
	cd $(SETUP_DIR) && wails build
	@echo "Setup application built in $(SETUP_DIR)/build/bin/"

# Clean up build artifacts
clean:
	@echo "--> Cleaning up build artifacts..."
	@$(RM_DIR) $(BUILD_DIR)
	@$(RM_DIR) $(SETUP_DIR)/build
	@echo "Cleanup complete."
