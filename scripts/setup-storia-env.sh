#!/usr/bin/env bash
#
# Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
# Original File Author: Pedro Henrique (phkaiser13)
#
# Storia-LITE development environment setup script for Linux.
# - checks basic tooling
# - installs .NET SDK using Microsoft's dotnet-install.sh
# - configures environment for current session and optionally persists to shell profile
# - restores NuGet packages for the solution
#
# SPDX-License-Identifier: Apache-2.0
#

set -euo pipefail

# ------------------------
# Configuration (top-level)
# ------------------------
DOTNET_VERSION="8.0"                       # requested major.minor (match by prefix)
SOLUTION_FILE="src/Storia-API.sln"    # relative path to solution
INSTALL_DIR="${HOME}/.dotnet"             # dotnet install dir
PROFILE_MARKER="## >>> storia-dotnet-setup >>>"  # marker to avoid duplicate profile entries
TMP_DIR=""                                # will be created by the script

# ------------------------
# Helpers / Logging
# ------------------------
log()    { printf '\033[1;34m[INFO]\033[0m %s\n' "$*"; }
ok()     { printf '\033[1;32m[OK]\033[0m %s\n' "$*"; }
warn()   { printf '\033[1;33m[WARN]\033[0m %s\n' "$*"; }
error()  { printf '\033[1;31m[ERR]\033[0m %s\n' "$*" >&2; }
die()    { error "$*"; cleanup || true; exit 1; }

command_exists() { command -v "$1" >/dev/null 2>&1; }

cleanup() {
    # remove temporary directory if created
    if [ -n "${TMP_DIR:-}" ] && [ -d "$TMP_DIR" ]; then
        rm -rf "$TMP_DIR"
    fi
}

trap 'cleanup' EXIT

# ------------------------
# Start
# ------------------------
log "Starting Storia-LITE environment setup..."

# 1) check minimal required commands
log "Checking required commands: curl tar"
missing=()
for cmd in curl tar; do
    if ! command_exists "$cmd"; then
        missing+=("$cmd")
    fi
done
if [ "${#missing[@]}" -ne 0 ]; then
    error "Missing required commands: ${missing[*]}"
    error "Install them (example on Debian/Ubuntu: sudo apt update && sudo apt install -y ${missing[*]}) and re-run this script."
    exit 1
fi
ok "Basic toolchain present."

# 2) existing dotnet check
if command_exists dotnet; then
    INSTALLED_VERSION="$(dotnet --version 2>/dev/null || true)"
    if [ -n "$INSTALLED_VERSION" ]; then
        log "Detected dotnet: $INSTALLED_VERSION"
        if [[ "$INSTALLED_VERSION" == "$DOTNET_VERSION"* ]]; then
            ok "Matching .NET SDK ($DOTNET_VERSION) already installed system-wide."
            SKIP_INSTALL=1
        else
            warn "Different .NET version installed ($INSTALLED_VERSION). Will ensure $DOTNET_VERSION is available for this project."
            SKIP_INSTALL=0
        fi
    else
        warn "dotnet command exists but version could not be read. Proceeding to ensure $DOTNET_VERSION is available."
        SKIP_INSTALL=0
    fi
else
    log "No system dotnet found. Will install $DOTNET_VERSION into $INSTALL_DIR."
    SKIP_INSTALL=0
fi

# 3) install dotnet via official script if needed
if [ "${SKIP_INSTALL:-0}" -eq 0 ]; then
    TMP_DIR="$(mktemp -d)"
    INSTALL_SCRIPT="$TMP_DIR/dotnet-install.sh"
    log "Downloading Microsoft 'dotnet-install.sh'..."
    if ! curl -fsSL "https://dot.net/v1/dotnet-install.sh" -o "$INSTALL_SCRIPT"; then
        die "Failed to download dotnet-install.sh"
    fi
    chmod +x "$INSTALL_SCRIPT"
    log "Installing .NET SDK $DOTNET_VERSION into $INSTALL_DIR (user scope)..."
    # --install-dir sets directory; --channel fetches the latest stable in that channel
    if ! "$INSTALL_SCRIPT" --channel "$DOTNET_VERSION" --install-dir "$INSTALL_DIR" --no-path; then
        die "dotnet installation failed"
    fi
    ok ".NET SDK $DOTNET_VERSION installed to $INSTALL_DIR"
fi

# 4) export env for current session
export DOTNET_ROOT="$INSTALL_DIR"
export PATH="$INSTALL_DIR:$INSTALL_DIR/tools:$PATH"
log "DOTNET_ROOT set to $DOTNET_ROOT"
ok "PATH updated for current session"

# verify dotnet accessible and version
if ! command_exists dotnet; then
    die "dotnet command not found after installation. Ensure $INSTALL_DIR contains dotnet and re-open shell."
fi
NEW_VER="$(dotnet --version 2>/dev/null || true)"
log "dotnet version available: ${NEW_VER:-unknown}"

# 5) persist environment to user profile (idempotent)
detect_profile() {
    # Prefer interactive shell rc files
    if [ -n "${BASH_VERSION:-}" ] && [ -f "${HOME}/.bashrc" ]; then
        echo "${HOME}/.bashrc"
    elif [ -n "${ZSH_VERSION:-}" ] && [ -f "${HOME}/.zshrc" ]; then
        echo "${HOME}/.zshrc"
    elif [ -f "${HOME}/.profile" ]; then
        echo "${HOME}/.profile"
    else
        # fallback to .profile path even if it doesn't exist
        echo "${HOME}/.profile"
    fi
}

PROFILE_FILE="$(detect_profile)"
if [ -n "$PROFILE_FILE" ]; then
    if ! grep -Fq "$PROFILE_MARKER" "$PROFILE_FILE" 2>/dev/null; then
        log "Appending DOTNET env to profile: $PROFILE_FILE"
        {
            printf "\n%s\n" "$PROFILE_MARKER"
            printf "# .NET SDK installed by storia setup\n"
            printf "export DOTNET_ROOT=\"%s\"\n" "$INSTALL_DIR"
            printf "export PATH=\"%s:%s/tools:\\$PATH\"\n" "$INSTALL_DIR" "$INSTALL_DIR"
            printf "%s\n\n" "## <<< storia-dotnet-setup <<<"
        } >> "$PROFILE_FILE"
        warn "Profile updated. Run 'source $PROFILE_FILE' or open a new terminal to load changes."
    else
        log "Profile already contains dotnet configuration. Skipping profile modification."
    fi
else
    warn "Could not detect a user profile file to persist DOTNET variables. Manually add DOTNET_ROOT and update PATH."
fi

# 6) restore nuget packages
if [ -f "$SOLUTION_FILE" ]; then
    log "Restoring NuGet packages for $SOLUTION_FILE"
    if ! dotnet restore "$SOLUTION_FILE"; then
        die "dotnet restore failed"
    fi
    ok "NuGet packages restored."
else
    error "Solution file not found at: $SOLUTION_FILE"
    error "Verify the path and run the script from the repository root."
    exit 1
fi

# Final
ok "Storia-LITE environment configured."
log "To run the API: cd src/API && dotnet run"
