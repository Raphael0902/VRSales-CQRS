# Deployment Guide

This document provides instructions for deploying the StorIA-Lite application to a production environment. The recommended deployment method is using Docker containers, as it provides a consistent and isolated environment.

## Recommended Approach: Docker

Deploying with Docker is the preferred method. We provide a `Dockerfile` for the API and recommend using `docker-compose` to manage the application and its database service.

### Prerequisites

-   [Docker](https://www.docker.com/products/docker-desktop/)
-   [Docker Compose](https://docs.docker.com/compose/install/)

### 1. Building the API Docker Image

The repository includes a `Dockerfile` at the root, which is configured to build the .NET API.

To build the image, run the following command from the root of the project:
```bash
docker build -t storia-lite-api:latest .
```
This will create a Docker image named `storia-lite-api` with the tag `latest`.

### 2. Using Docker Compose

`docker-compose` is the easiest way to run the application along with its database. Create a `docker-compose.yml` file with the following content:

```yaml
version: '3.8'

services:
  # The .NET API Service
  api:
    image: storia-lite-api:latest
    container_name: storia-lite-api
    ports:
      - "8080:8080" # Exposes the container's port 8080 to the host's port 8080
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:8080
      - DatabaseProvider=PostgreSQL # Or SqlServer
      - ConnectionStrings__DefaultConnection=Host=db;Port=5432;Database=storia;Username=postgres;Password=mysecretpassword
      - JwtSettings__Secret=[YOUR_VERY_SECRET_JWT_KEY] # Replace with a strong, random key
      - JwtSettings__Issuer=StorIA-Lite
      - JwtSettings__Audience=StorIA-Lite.Api
    depends_on:
      - db
    restart: unless-stopped

  # The PostgreSQL Database Service
  db:
    image: postgres:15
    container_name: storia-postgres-db
    environment:
      - POSTGRES_DB=storia
      - POSTGRES_USER=postgres
      - POSTGRES_PASSWORD=mysecretpassword
    volumes:
      - postgres_data:/var/lib/postgresql/data
    restart: unless-stopped

volumes:
  postgres_data:
    driver: local
```

### 3. Running the Application

Save the `docker-compose.yml` file and run the following command in the same directory:

```bash
docker-compose up -d
```

This will start the API and the database in detached mode. The API will be accessible at `http://localhost:8080`.

## Manual Deployment (Advanced)

While not recommended for most use cases, you can deploy the application manually without Docker.

### 1. Publish the .NET Application

From the `src` directory, run the `dotnet publish` command:
```bash
cd src
dotnet publish --configuration Release -o ./publish
```
This will compile the application and place the output artifacts in the `src/publish` directory.

### 2. Set Up a Web Server

You need a web server like **Nginx** or **IIS** to act as a reverse proxy. The reverse proxy will forward incoming HTTP requests to the running .NET application.

Example Nginx configuration:
```nginx
server {
    listen 80;
    server_name your-domain.com;

    location / {
        proxy_pass http://localhost:5000; # Assuming the .NET app runs on port 5000
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### 3. Run the Application

You can run the published application using the `dotnet` command:
```bash
cd src/publish
dotnet StorIA-Lite.Api.dll
```
It's highly recommended to run the application as a system service (e.g., using `systemd` on Linux) to ensure it restarts automatically.

### 4. Database

You will need to set up and configure your database (e.g., PostgreSQL, SQL Server) separately and ensure the connection string in your application's configuration is correct.

## Configuration

The application is configured using environment variables, which is ideal for containerized deployments. Key variables include:
-   `ASPNETCORE_ENVIRONMENT`: Set to `Production`.
-   `DatabaseProvider`: `PostgreSQL` or `SqlServer`.
-   `ConnectionStrings__DefaultConnection`: The connection string for the database.
-   `JwtSettings__Secret`: A long, random, and secret key for signing JWTs.

Refer to `src/StorIA-Lite.Api/appsettings.json` for a full list of configuration keys. The double underscore `__` in environment variables maps to nested JSON properties.