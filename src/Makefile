DOTNET_CMD ?= dotnet
SOLUTION_FILE = Storia-API.sln
API_PROJECT = API/StorIA-Lite.Api.csproj
.DEFAULT_GOAL := all

# ANSI (Unix)
RED_U=\033[31m
GREEN_U=\033[32m
YELLOW_U=\033[33m
BLUE_U=\033[34m
CYAN_U=\033[36m
RESET_U=\033[0m

# PowerShell colors
RED_W=Red
GREEN_W=Green
YELLOW_W=Yellow
BLUE_W=Blue
CYAN_W=Cyan

WINDOWS := $(filter Windows_NT,$(OS))



.PHONY: all clean restore workload-restore build run debug create-migration clean-migrations

# --- Phony targets for dist arguments ---
.PHONY: wasm native contained noncontained linux-x64 win-x64 osx-x64
wasm native contained noncontained linux-x64 win-x64 osx-x64:

### ALL (pipeline completo)
all: header-all clean restore workload-restore build

header-all:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host '====== ALL ======' -ForegroundColor $(CYAN_W)"
else
	@echo "$(CYAN_U)====== ALL ======$(RESET_U)"
endif


### CLEAN
clean:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host '--- CLEAN ---' -ForegroundColor $(BLUE_W)"
else
	@echo "$(BLUE_U)--- CLEAN ---$(RESET_U)"
endif
	@$(DOTNET_CMD) clean $(SOLUTION_FILE)


### RESTORE
restore:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host '--- RESTORE ---' -ForegroundColor $(BLUE_W)"
else
	@echo "$(BLUE_U)--- RESTORE ---$(RESET_U)"
endif
	@$(DOTNET_CMD) restore $(SOLUTION_FILE)


### WORKLOAD RESTORE
workload-restore:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host '--- WORKLOAD RESTORE ---' -ForegroundColor $(BLUE_W)"
else
	@echo "$(BLUE_U)--- WORKLOAD RESTORE ---$(RESET_U)"
endif
	@$(DOTNET_CMD) workload restore


### BUILD
build:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host '--- BUILD ---' -ForegroundColor $(GREEN_W)"
else
	@echo "$(GREEN_U)--- BUILD ---$(RESET_U)"
endif
	@$(DOTNET_CMD) build $(SOLUTION_FILE)


### RUN (apenas executa)
run:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host '--- RUN ---' -ForegroundColor $(GREEN_W); & '$(DOTNET_CMD)' run --project '$(API_PROJECT)'"
else
	@echo "$(GREEN_U)--- RUN ---$(RESET_U)"
	@$(DOTNET_CMD) run --project $(API_PROJECT)
endif


### DEBUG
debug:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host '--- DEBUG ---' -ForegroundColor $(GREEN_W)"
else
	@echo "$(GREEN_U)--- DEBUG ---$(RESET_U)"
endif
	@$(DOTNET_CMD) run --project $(API_PROJECT) --configuration Debug



# --- DIST (packaging) ---
# Main entry point for all distribution packaging tasks.
# Usage: make dist <target1> <target2>
# target1: wasm, native, contained, noncontained
# target2: linux-x64, win-x64, osx-x64 (required for all except wasm)

# Phony target to capture command line arguments.
dist-args:
	@$(eval TARGET1 := $(word 2,$(MAKECMDGOALS)))
	@$(eval TARGET2 := $(word 3,$(MAKECMDGOALS)))

# The `dist` target itself, which depends on the argument parsing.
dist: dist-args header-dist
	@$(MAKE) dist-dispatch TARGET1=$(TARGET1) TARGET2=$(TARGET2)

# Prints a colored header for the distribution process.
header-dist:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host '====== DIST ======' -ForegroundColor $(CYAN_W)"
else
	@echo "$(CYAN_U)====== DIST ======$(RESET_U)"
endif

# Define valid targets for validation.
VALID_TARGET1 := wasm native contained noncontained
VALID_TARGET2 := linux-x64 win-x64 osx-x64

# Core dispatch logic for the `dist` command.
# It validates TARGET1 and calls the appropriate sub-target or an error handler.
dist-dispatch:
ifeq (,$(filter $(TARGET1),$(VALID_TARGET1)))
	@$(MAKE) error-invalid-target1
else
	@$(MAKE) dist-$(TARGET1)
endif

# Handles WebAssembly packaging. It does not require a secondary target.
dist-wasm:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host \"[INFO] Packaging for `\"$(YELLOW_W)$(TARGET1)`\"...\""
else
	@echo "$(BLUE_U)[INFO] Packaging for $(YELLOW_U)$(TARGET1)$(RESET_U)..."
endif
	@$(MAKE) -C wasm package

# Handles native AOT packaging.
dist-native:
ifeq (,$(filter $(TARGET2),$(VALID_TARGET2)))
	@$(MAKE) error-invalid-target2
else
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host \"[INFO] Packaging for `\"$(YELLOW_W)$(TARGET1) -> $(TARGET2)`\"...\""
else
	@echo "$(BLUE_U)[INFO] Packaging for $(YELLOW_U)$(TARGET1) -> $(TARGET2)$(RESET_U)..."
endif
	@$(MAKE) -C native package TYPE=$(TARGET1) RID=$(TARGET2)
endif

# Handles self-contained API packaging.
dist-contained:
ifeq (,$(filter $(TARGET2),$(VALID_TARGET2)))
	@$(MAKE) error-invalid-target2
else
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host \"[INFO] Packaging API (Self-Contained) for `\"$(YELLOW_W)$(TARGET2)`\"...\""
else
	@echo "$(BLUE_U)[INFO] Packaging API (Self-Contained) for $(YELLOW_U)$(TARGET2)$(RESET_U)..."
endif
	@$(DOTNET_CMD) publish $(API_PROJECT) -c Release --self-contained true -r $(TARGET2) -o ./dist/$(TARGET2)/contained
endif

# Handles framework-dependent API packaging.
dist-noncontained:
ifeq (,$(filter $(TARGET2),$(VALID_TARGET2)))
	@$(MAKE) error-invalid-target2
else
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host \"[INFO] Packaging API (Framework-Dependent) for `\"$(YELLOW_W)$(TARGET2)`\"...\""
else
	@echo "$(BLUE_U)[INFO] Packaging API (Framework-Dependent) for $(YELLOW_U)$(TARGET2)$(RESET_U)..."
endif
	@$(DOTNET_CMD) publish $(API_PROJECT) -c Release --self-contained false -r $(TARGET2) -o ./dist/$(TARGET2)/noncontained
endif

# Reports an error for an invalid `target1`.
error-invalid-target1:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host \"[ERROR] Invalid target1 specified: `\"$(TARGET1)`\".\" -ForegroundColor $(RED_W)"
	@powershell -Command "Write-Host \"Available targets are: $(VALID_TARGET1)\" -ForegroundColor $(YELLOW_W)"
else
	@echo "$(RED_U)[ERROR] Invalid target1 specified: \"$(TARGET1)\".$(RESET_U)"
	@echo "$(YELLOW_U)Available targets are: $(VALID_TARGET1)$(RESET_U)"
endif

# Reports an error for an invalid or missing `target2`.
error-invalid-target2:
ifeq ($(WINDOWS),Windows_NT)
	@powershell -Command "Write-Host \"[ERROR] Invalid or missing target2 for `\"$(TARGET1)`\": `\"$(TARGET2)`\".\" -ForegroundColor $(RED_W)"
	@powershell -Command "Write-Host \"Available targets are: $(VALID_TARGET2)\" -ForegroundColor $(YELLOW_W)"
else
	@echo "$(RED_U)[ERROR] Invalid or missing target2 for \"$(TARGET1)\": \"$(TARGET2)\".$(RESET_U)"
	@echo "$(YELLOW_U)Available targets are: $(VALID_TARGET2)$(RESET_U)"
endif

# --- Migrations ---
create-migration:
	@$(if $(NAME),,$(error Please provide a migration name. Usage: make create-migration NAME=<YourMigrationName>))
	@$(MAKE) -C .. migs NAME=$(NAME)

clean-migrations:
	@$(MAKE) -C .. clean-migs
