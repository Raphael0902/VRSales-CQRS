# StorIA-LITE Command-Line Interface (CLI)

## Overview

This directory contains the source code for the StorIA-LITE CLI, a powerful command-line tool for managing and configuring your StorIA-LITE environment.

## Purpose

The primary purpose of this CLI is to provide a set of tools for developers and administrators to manage the configuration of a StorIA-LITE instance. It is **not** a front-end for the application, but rather a tool for managing the application's environment.

## Features

The CLI provides the following features:

*   **Environment Management (`env` command):**
    *   Initialize a new `.env` file with default values.
    *   View and set configuration values in the `.env` file.
    *   Enable and disable services in the `docker-compose.yml` file.
    *   Configure the Prometheus scrape target for the API.

*   **Database Management (`db` command):**
    *   Set the database provider (e.g., `sqlserver`, `postgresql`).

*   **Application Configuration (`app-config` command):**
    *   Generate a new `appsettings.json` file interactively.
    *   View and set specific values in the `appsettings.json` file.

## Getting Started

To build the CLI, navigate to this directory and run:

```bash
go build
```

This will create a `storia-cli` executable in the current directory. To see a list of available commands, run:

```bash
./storia-cli --help
```