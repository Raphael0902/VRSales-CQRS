# Makefile for .NET SDK installation - Cross-platform for Windows and Unix-like systems.
# Don't Edit this file.

# Phony targets
.PHONY: all install remove test-install

# Default target
all: sdk-install

# OS Detection
ifeq ($(OS),Windows_NT)
	# --- Windows (CMD/PowerShell) ---

sdk-install:
	@powershell -NoProfile -ExecutionPolicy Bypass -Command "& { \
		$$globalJsonPath = 'src/global.json'; \
		if (-not (Test-Path $$globalJsonPath)) { \
			Write-Error ('ERROR: ' + $$globalJsonPath + ' not found.'); exit 1; \
		} \
		$$version = (Get-Content $$globalJsonPath | Select-String -Pattern '\""version\"": \""(.*?)\""' | ForEach-Object { $$_.Matches.Groups[1].Value }); \
		if ([string]::IsNullOrWhiteSpace($$version)) { \
			Write-Error ('ERROR: Could not determine .NET SDK version from ' + $$globalJsonPath); exit 1; \
		} \
		$$pathFile = '.dotnet_path.win'; $$versionFile = '.dotnet_version.win'; \
		$$installDir = ''; $$setupEnv = $$false; \
		$$existingDotnet = Get-Command dotnet.exe -ErrorAction SilentlyContinue; \
		if ($$null -ne $$existingDotnet) { \
			$$installDir = Split-Path -Path $$existingDotnet.Source -Parent; \
			echo ('--- Found existing .NET installation. Installing to: ' + $$installDir + ' ---'); \
		} else { \
			$$installDir = \"$$($$env:ProgramFiles)\\dotnet\"; \
			echo ('--- .NET not found. Installing to default system-wide directory: ' + $$installDir + ' ---'); \
			echo 'NOTE: This operation requires Administrator privileges.'; \
			$$setupEnv = $$true; \
		} \
		Set-Content -Path $$pathFile -Value $$installDir; \
		Set-Content -Path $$versionFile -Value $$version; \
		echo ('--- Installing exact .NET SDK version ' + $$version + ' ---'); \
		try { \
			$$script = (New-Object Net.WebClient).DownloadString('https://dot.net/v1/dotnet-install.ps1'); \
			&([scriptblock]::Create($$script)) -Version $$version -InstallDir $$installDir -NoPath; \
		} catch { \
			Write-Error ('FATAL: dotnet-install.ps1 script failed to execute.'); exit 1; \
		} \
		if ($$setupEnv) { \
			echo '--- Setting permanent environment variables (requires Administrator privileges) ---'; \
			cmd.exe /c \"setx DOTNET_ROOT \"\"$$installDir\"\" /M\"; \
			$$varName = 'Path'; $$varScope = 'Machine'; $$valueToAdd = '%%DOTNET_ROOT%%'; \
			$$currentPath = [System.Environment]::GetEnvironmentVariable($$varName, $$varScope); \
			$$pathEntries = $$currentPath.Split(';') | Where-Object { $$_ -ne '' }; \
			if (-not ($$pathEntries -contains $$valueToAdd)) { \
				$$newPath = ($$pathEntries + $$valueToAdd) -join ';'; \
				[System.Environment]::SetEnvironmentVariable($$varName, $$newPath, $$varScope); \
				echo 'SUCCESS: %%DOTNET_ROOT%% added to system PATH.'; \
			} else { echo 'INFO: %%DOTNET_ROOT%% is already in the system PATH.'; } \
		} \
		echo ''; echo ('SUCCESS: .NET SDK ' + $$version + ' installed.'); echo 'Please open a new terminal for the changes to take effect.'; \
	}"

test-install:
	@if not exist ".dotnet_path.win" ( \
		echo "ERROR: Run 'make sdk-install' first to determine the .NET path." && exit /b 1 \
	)
	@set /p DOTNET_PATH_WIN=<.dotnet_path.win
	@set /p DOTNET_VERSION_WIN=<.dotnet_version.win
	@echo --- Verifying installation of SDK %DOTNET_VERSION_WIN% in %DOTNET_PATH_WIN% ---
	@if exist "%DOTNET_PATH_WIN%\dotnet.exe" ( \
		"%DOTNET_PATH_WIN%\dotnet.exe" --list-sdks | findstr /C:"%DOTNET_VERSION_WIN%" > nul && ( \
			echo SUCCESS: .NET SDK version %DOTNET_VERSION_WIN% is correctly installed. \
		) || ( \
			echo FAILURE: .NET SDK version %DOTNET_VERSION_WIN% not found in the list of installed SDKs. && exit /b 1 \
		) \
	) else ( \
		echo FAILURE: dotnet.exe not found in %DOTNET_PATH_WIN%. && exit /b 1 \
	)

# The 'remove' target is intentionally omitted. Modifying a shared system-wide
# .NET installation directory is dangerous and should be done by the user manually.

else
    # --- Unix-like systems (Bash) ---

sdk-install:
	@bash -c '\
		set -e; \
		GLOBAL_JSON_PATH="src/global.json"; \
		if [ ! -f "$$GLOBAL_JSON_PATH" ]; then \
			echo "ERROR: $$GLOBAL_JSON_PATH not found."; exit 1; \
		fi; \
		VERSION=$$(grep '\''"version":'\'' "$$GLOBAL_JSON_PATH" | cut -d'\''"'\'' -f4); \
		if [ -z "$$VERSION" ]; then \
			echo "ERROR: Could not determine .NET SDK version from $$GLOBAL_JSON_PATH"; exit 1; \
		fi; \
		PATH_FILE=".dotnet_path.unix"; VERSION_FILE=".dotnet_version.unix"; \
		INSTALL_DIR=""; \
		SETUP_ENV=false; \
		EXISTING_DOTNET=$$(find / -type f -name dotnet -executable 2>/dev/null | head -n 1); \
		if [ -n "$$EXISTING_DOTNET" ]; then \
			INSTALL_DIR=$$(dirname "$$EXISTING_DOTNET"); \
			echo "--- Found existing .NET installation. Installing to: $$INSTALL_DIR ---"; \
		else \
			INSTALL_DIR="$(HOME)/.dotnet"; \
			echo "--- .NET not found. Installing to default directory: $$INSTALL_DIR ---"; \
			SETUP_ENV=true; \
		fi; \
		echo "$$INSTALL_DIR" > "$$PATH_FILE"; \
		echo "$$VERSION" > "$$VERSION_FILE"; \
		echo "--- Installing exact .NET SDK version $$VERSION ---"; \
		curl -fsSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh; \
		chmod +x dotnet-install.sh; \
		./dotnet-install.sh --version "$$VERSION" --install-dir "$$INSTALL_DIR" --no-path; \
		rm dotnet-install.sh; \
		if $$SETUP_ENV; then \
			echo "--- Setting permanent environment variables ---"; \
			PROFILE_FILE=""; \
			if [ -f "$$HOME/.zshrc" ]; then PROFILE_FILE="$$HOME/.zshrc"; \
			elif [ -f "$$HOME/.bashrc" ]; then PROFILE_FILE="$$HOME/.bashrc"; \
			elif [ -f "$$HOME/.profile" ]; then PROFILE_FILE="$$HOME/.profile"; fi; \
			if [ -n "$$PROFILE_FILE" ]; then \
				if grep -q "export DOTNET_ROOT=\\\"$$INSTALL_DIR\\\"" "$$PROFILE_FILE"; then \
					echo "INFO: Environment variables already set in $$PROFILE_FILE."; \
				else \
					echo "Appending configuration to $$PROFILE_FILE..."; \
					echo "" >> "$$PROFILE_FILE"; \
					echo "# .NET SDK" >> "$$PROFILE_FILE"; \
					echo "export DOTNET_ROOT=\\\"$$INSTALL_DIR\\\"" >> "$$PROFILE_FILE"; \
					echo "export PATH=\\\"$$DOTNET_ROOT:\\$$PATH\\\"" >> "$$PROFILE_FILE"; \
					echo "SUCCESS: Environment variables configured."; \
				fi; \
				echo "Please run '\''source $$PROFILE_FILE'\'' or open a new terminal for changes to take effect."; \
			else \
				echo "WARNING: Could not find .zshrc, .bashrc, or .profile. Please configure manually."; \
			fi; \
		fi; \
		echo ""; echo "SUCCESS: .NET SDK $$VERSION installed.";'

test-install:
	@if [ ! -f ".dotnet_path.unix" ] || [ ! -f ".dotnet_version.unix" ]; then \
		echo "ERROR: Run 'make sdk-install' first to determine the .NET path and version."; \
		exit 1; \
	fi
	@DOTNET_PATH_UNIX=$$(cat .dotnet_path.unix); \
	DOTNET_VERSION_UNIX=$$(cat .dotnet_version.unix); \
	echo "--- Verifying installation of SDK $$DOTNET_VERSION_UNIX in $$DOTNET_PATH_UNIX ---"; \
	if [ -f "$$DOTNET_PATH_UNIX/dotnet" ]; then \
		if "$$DOTNET_PATH_UNIX/dotnet" --list-sdks | grep -q "$$DOTNET_VERSION_UNIX"; then \
			echo "SUCCESS: .NET SDK version $$DOTNET_VERSION_UNIX is correctly installed."; \
		else \
			echo "FAILURE: .NET SDK version $$DOTNET_VERSION_UNIX not found in the list of installed SDKs."; \
			exit 1; \
		fi \
	else \
		echo "FAILURE: dotnet executable not found in $$DOTNET_PATH_UNIX."; \
		exit 1; \
	fi

# The 'remove' target is intentionally omitted for safety.

endif

.PHONY: sdk-install-ef

sdk-install-ef:
ifeq ($(OS),Windows_NT)
	@powershell -NoProfile -Command "& { \
		$dotnet = Get-Command dotnet.exe -ErrorAction SilentlyContinue; \
		if ($null -eq $dotnet) { \
			Write-Host 'ERROR: dotnet not found in PATH. Please run ''make install'' first.'; exit 1; \
		} \
		Write-Host 'Installing Entity Framework tools globally...'; \
		dotnet tool install --global dotnet-ef; \
		if ($LASTEXITCODE -eq 0) { Write-Host 'SUCCESS: dotnet-ef installed.' } else { Write-Host 'FAILURE: dotnet-ef installation failed.'; exit 1 } \
	}"
else
	@bash -c '\
		if ! command -v dotnet >/dev/null 2>&1; then \
			echo "ERROR: dotnet not found in PATH. Please run '\''make install'\'' first."; exit 1; \
		fi; \
		echo "Installing Entity Framework tools globally..."; \
		dotnet tool install --global dotnet-ef; \
		if [ $$? -eq 0 ]; then echo "SUCCESS: dotnet-ef installed."; else echo "FAILURE: dotnet-ef installation failed."; exit 1; fi \
	'
endif
