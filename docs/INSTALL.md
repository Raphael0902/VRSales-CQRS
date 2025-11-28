# Installation Guide

This guide provides instructions for setting up the StorIA-Lite development environment on your local machine.

## Prerequisites

Before you begin, ensure you have the following tools installed:

-   **[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)**: Required for the backend API.
-   **[Go (1.21 or newer)](https://go.dev/dl/)**: Required for the command-line interface (CLI).
-   **[Git](https://git-scm.com/downloads)**: For version control.
-   **[Docker](https://www.docker.com/products/docker-desktop/)**: (Optional) Recommended for running a local database instance (e.g., PostgreSQL or SQL Server).
-   A code editor of your choice, such as **[Visual Studio Code](https://code.visualstudio.com/)** or **[JetBrains Rider](https://www.jetbrains.com/rider/)**.

## Installation Steps

Follow these steps to get the project up and running.

### 1. Clone the Repository

First, clone the project repository from GitHub to your local machine.

```bash
git clone https://github.com/your-repo/storia-lite.git
cd storia-lite
```
*(Replace `your-repo` with the actual repository path)*

### 2. Configure and Run the Environment with Docker Compose

The entire StorIA-LITE environment, including the API and all its dependencies (PostgreSQL, RabbitMQ, Redis, etc.), is managed via Docker Compose for a streamlined setup.

#### a. Create Your Environment Configuration

The project uses a `.env` file to manage all secrets and environment-specific configurations. This file is ignored by Git, so your secrets are never committed.

1.  **Copy the example file:**
    ```bash
    cp .env.example .env
    ```

2.  **Review and Customize `.env`:**
    Open the newly created `.env` file in your editor. The default values are suitable for a local development environment. However, for any production-like setup, you **MUST** change the default passwords and secrets (e.g., `POSTGRES_PASSWORD`, `JWT_SECRET`).

#### b. Build and Run the Application

With Docker running, start the entire application stack with a single command from the root of the repository:

```bash
docker-compose up --build
```

This command will:
-   Build the `storia-api` Docker image.
-   Pull and start all required services (database, message broker, etc.).
-   Apply the necessary network configurations.

The API will be available at `http://localhost`, and the various service UIs (like RabbitMQ management) can be accessed on their respective ports as defined in `docker-compose.yml`.

To stop the environment, press `Ctrl+C`. To run it in the background, use `docker-compose up --build -d`.

### 3. Build the CLI

The Command-Line Interface (CLI) is a Go application.

Navigate to the `cli` directory and build the executable:

```bash
cd ../../cli  # from src/StorIA-Lite.Api
go build .
```
This will create a `cli` (or `cli.exe` on Windows) executable in the current directory.

You can now test the CLI by running:
```bash
./cli --help
```

## Next Steps

With the environment set up, you can now start using and developing StorIA-Lite.
-   For examples of how to use the API and CLI, see [USAGE.md](USAGE.md).
-   For contribution guidelines, see [CONTRIBUTING.md](CONTRIBUTING.md).